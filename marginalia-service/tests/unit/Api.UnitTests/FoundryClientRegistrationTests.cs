using Azure.Core;
using FluentAssertions;
using Marginalia.Api.Authentication;
using Marginalia.Api.Extensions;
using Marginalia.Api.HealthChecks;
using Marginalia.Domain.Configuration;
using Marginalia.Domain.Interfaces;
using Marginalia.Infrastructure.Services;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;

namespace Marginalia.Api.UnitTests;

[TestClass]
[TestCategory("Unit")]
public sealed class FoundryClientRegistrationTests
{
    [TestMethod]
    [DataRow("Development")]
    [DataRow("Production")]
    public async Task ConfiguredProject_ShouldRegisterHealthyChatClientAndSuggestionService(string environment)
    {
        using var host = CreateHost(environment,
            "Endpoint=https://test.services.ai.azure.com/api/projects/test-project?api-version=2025-11-15-preview");

        var services = host.Services;
        var chatClient = services.GetRequiredService<IChatClient>();
        var metadata = chatClient.GetService<ChatClientMetadata>();

        metadata.Should().NotBeNull();
        metadata.DefaultModelId.Should().Be("reviewer");
        metadata.ProviderUri.Should().NotBeNull();
        metadata.ProviderUri.AbsolutePath.Should().Contain("/projects/test-project");
        services.GetRequiredService<TokenCredential>().Should().BeOfType<AiFoundryTokenCredential>();
        services.GetRequiredService<ISuggestionService>().Should().BeOfType<FoundrySuggestionService>();

        var health = await new AiFoundryHealthCheck(chatClient)
            .CheckHealthAsync(new HealthCheckContext());
        health.Status.Should().Be(HealthStatus.Healthy);
    }

    [TestMethod]
    public void MissingProject_ShouldPreserveNoOpSuggestionService()
    {
        using var host = CreateHost("Development", "");

        host.Services.GetService<IChatClient>().Should().BeNull();
        host.Services.GetRequiredService<ISuggestionService>()
            .Should().BeOfType<NoOpSuggestionService>();
    }

    private static IHost CreateHost(string environment, string projectConnectionString)
    {
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            EnvironmentName = environment,
        });
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:foundryProject"] = projectConnectionString,
        });
        builder.Services.AddOptions<LlmEndpointOptions>();
        builder.Services.AddHttpClient();
        builder.AddFoundrySuggestionService();
        return builder.Build();
    }
}
