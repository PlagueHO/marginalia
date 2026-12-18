using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Marginalia.Api.Controllers;
using Marginalia.Api.Middleware;
using Marginalia.Domain.Configuration;
using Marginalia.Domain.Interfaces;
using Marginalia.Domain.Models;
using Marginalia.Infrastructure.Repositories;
using Marginalia.Infrastructure.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace Marginalia.Api.UnitTests.Controllers;

[TestClass]
[TestCategory("Unit")]
public sealed class DocumentsControllerDeleteTests
{
    private IDocumentRepository _documentRepository = null!;
    private ISessionRepository _sessionRepository = null!;
    private ISuggestionService _suggestionService = null!;
    private IWordDocumentService _wordDocumentService = null!;
    private ILogger<DocumentsController> _logger = null!;
    private SuggestionMergeService _suggestionMergeService = null!;
    private DocumentsController _controller = null!;

    private static Document CreateDocument(string id = "doc-1", string userId = "user-1") => new()
    {
        Id = id,
        UserId = userId,
        Filename = "test.docx",
        Source = DocumentSource.Local,
        Paragraphs = [new Paragraph { Id = "p1", Text = "Test content for deletion." }]
    };

    [TestInitialize]
    public void Setup()
    {
        _documentRepository = Substitute.For<IDocumentRepository>();
        _sessionRepository = Substitute.For<ISessionRepository>();
        _suggestionService = Substitute.For<ISuggestionService>();
        _wordDocumentService = Substitute.For<IWordDocumentService>();
        _logger = Substitute.For<ILogger<DocumentsController>>();
        _suggestionMergeService = new SuggestionMergeService();

        _controller = new DocumentsController(
            _documentRepository,
            _sessionRepository,
            _suggestionService,
            _wordDocumentService,
            _suggestionMergeService,
            _logger);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Headers["X-User-Id"] = "user-1";
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [TestMethod]
    public async Task Delete_ReturnsNoContent_WhenDocumentExists()
    {
        var document = CreateDocument();
        _documentRepository
            .GetByIdAsync("user-1", "doc-1", Arg.Any<CancellationToken>())
            .Returns(document);

        var result = await _controller.Delete("doc-1", CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
        await _documentRepository.Received(1)
            .DeleteAsync("user-1", "doc-1", Arg.Any<CancellationToken>());
    }

    [TestMethod]
    public async Task Delete_ReturnsNotFound_WhenDocumentDoesNotExist()
    {
        _documentRepository
            .GetByIdAsync("user-1", "doc-missing", Arg.Any<CancellationToken>())
            .Returns((Document?)null);

        var result = await _controller.Delete("doc-missing", CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
        await _documentRepository.DidNotReceive()
            .DeleteAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [TestMethod]
    public async Task Delete_UsesAnonymousUserId_WhenHeaderMissing()
    {
        _controller.ControllerContext.HttpContext.Request.Headers.Remove("X-User-Id");

        var document = CreateDocument(userId: "_anonymous");
        _documentRepository
            .GetByIdAsync("_anonymous", "doc-1", Arg.Any<CancellationToken>())
            .Returns(document);

        var result = await _controller.Delete("doc-1", CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
        await _documentRepository.Received(1)
            .DeleteAsync("_anonymous", "doc-1", Arg.Any<CancellationToken>());
    }

    [TestMethod]
    [DataRow(null, null, HttpStatusCode.NoContent)]
    [DataRow("", null, HttpStatusCode.NoContent)]
    [DataRow("secret123", "secret123", HttpStatusCode.NoContent)]
    [DataRow("secret123", null, HttpStatusCode.Unauthorized)]
    [DataRow("secret123", "wrong-code", HttpStatusCode.Unauthorized)]
    public async Task Delete_EnforcesConfiguredAccessCode_ThroughPipeline(
        string? configuredCode, string? providedCode, HttpStatusCode expectedStatus)
    {
        // Check the action filter independently and with the production middleware.
        bool[] middlewareModes = [false, true];
        foreach (var useMiddleware in middlewareModes)
        {
            var repository = new InMemoryDocumentRepository();
            await repository.SaveAsync(CreateDocument(userId: "_anonymous"));
            await using var app = await CreateApplicationAsync(repository, configuredCode, useMiddleware);
            using var client = app.GetTestClient();
            if (providedCode is not null)
            {
                client.DefaultRequestHeaders.Add("X-Access-Code", providedCode);
            }

            using var response = await client.DeleteAsync("/api/documents/doc-1");

            response.StatusCode.Should().Be(expectedStatus);
            var document = await repository.GetByIdAsync("_anonymous", "doc-1");
            if (expectedStatus == HttpStatusCode.Unauthorized)
            {
                var error = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();
                error.Should().ContainKey("error").WhoseValue.Should().Be("Access code required");
                document.Should().NotBeNull();
            }
            else
            {
                document.Should().BeNull();
            }
        }
    }
    [TestMethod]
    public async Task Delete_ReturnsNotFound_ForAnotherUserPartition()
    {
        var repository = new InMemoryDocumentRepository();
        await repository.SaveAsync(CreateDocument());
        await using var app = await CreateApplicationAsync(repository, "secret123", useMiddleware: true);
        using var client = app.GetTestClient();
        client.DefaultRequestHeaders.Add("X-Access-Code", "secret123");
        client.DefaultRequestHeaders.Add("X-User-Id", "user-2");

        using var response = await client.DeleteAsync("/api/documents/doc-1");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await repository.GetByIdAsync("user-1", "doc-1")).Should().NotBeNull();
    }

    private async Task<WebApplication> CreateApplicationAsync(
        IDocumentRepository repository, string? accessCode, bool useMiddleware)
    {
        var options = Substitute.For<IOptionsMonitor<AccessControlOptions>>();
        options.CurrentValue.Returns(new AccessControlOptions { AccessCode = accessCode });

        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Services.AddSingleton(options);
        builder.Services.AddSingleton(repository);
        builder.Services.AddSingleton(_sessionRepository);
        builder.Services.AddSingleton(_suggestionService);
        builder.Services.AddSingleton(_wordDocumentService);
        builder.Services.AddSingleton(_suggestionMergeService);
        builder.Services.AddControllers().AddApplicationPart(typeof(DocumentsController).Assembly);

        var app = builder.Build();
        if (useMiddleware)
        {
            app.UseMiddleware<AccessCodeMiddleware>();
        }
        app.MapControllers();
        await app.StartAsync();
        return app;
    }
}

