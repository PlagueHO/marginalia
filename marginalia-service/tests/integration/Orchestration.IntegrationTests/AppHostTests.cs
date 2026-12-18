using Aspire.Hosting.Azure;

namespace Marginalia.Orchestration.IntegrationTests;

[TestClass]
[TestCategory("Integration")]
public class AppHostTests
{
    [TestMethod]
    [TestCategory("Unit")]
    public async Task FoundryResource_ShouldPreserveExistingSubdomainNaming()
    {
        var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Marginalia_AppHost>();

        await using var app = await builder.BuildAsync();

        var model = app.Services.GetRequiredService<DistributedApplicationModel>();
        var foundry = model.Resources.OfType<AzureProvisioningResource>()
            .Single(resource => resource.Name == "foundry");

        foundry.GetBicepTemplateString().Should().Contain(
            "customSubDomainName: toLower(take(concat('foundry', uniqueString(resourceGroup().id)), 24))",
            "the existing Foundry account's immutable subdomain must not change during an upgrade");
    }

    [TestMethod]
    public async Task ApiResource_ShouldExist()
    {
        var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Marginalia_AppHost>();

        await using var app = await builder.BuildAsync();

        var model = app.Services.GetRequiredService<DistributedApplicationModel>();

        model.Resources
            .Any(r => r.Name == "api")
            .Should()
            .BeTrue("the AppHost should define an 'api' resource");
    }

    [TestMethod]
    public async Task FrontendResource_ShouldExist()
    {
        var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Marginalia_AppHost>();

        await using var app = await builder.BuildAsync();

        var model = app.Services.GetRequiredService<DistributedApplicationModel>();

        model.Resources
            .Any(r => r.Name == "frontend")
            .Should()
            .BeTrue("the AppHost should define a 'frontend' resource");
    }

    [TestMethod]
    [TestCategory("Unit")]
    public async Task ExistingFoundryProject_ShouldNotAddFoundryProvisioningResources()
    {
        var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Marginalia_AppHost>(
                ["--ConnectionStrings:foundryProject=Endpoint=https://test.services.ai.azure.com/api/projects/test-project"]);

        await using var app = await builder.BuildAsync();
        var model = app.Services.GetRequiredService<DistributedApplicationModel>();
        var api = model.Resources.Single(resource => resource.Name == "api");

        model.Resources.OfType<ParameterResource>()
            .Should().ContainSingle(resource => resource.Name == "foundryProject" && resource.IsConnectionString);
        model.Resources.Should().NotContain(resource => resource.Name == "foundry" || resource.Name == "reviewer");
        api.Annotations.OfType<ResourceRelationshipAnnotation>()
            .Where(relationship => relationship.Type == "Reference")
            .Select(relationship => relationship.Resource.Name)
            .Should().Contain("foundryProject");
        api.Annotations.OfType<WaitAnnotation>()
            .Select(wait => wait.Resource.Name)
            .Should().Contain("cosmos").And.NotContain("reviewer");
    }

    [TestMethod]
    [TestCategory("Unit")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public async Task ResourceDependencies_ShouldPreserveFoundryAccessAndStartupOrder(string? connectionString)
    {
        string[] args = connectionString is null ? [] : [$"--ConnectionStrings:foundryProject={connectionString}"];
        var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.Marginalia_AppHost>(args);

        await using var app = await builder.BuildAsync();
        var model = app.Services.GetRequiredService<DistributedApplicationModel>();
        var api = model.Resources.Single(resource => resource.Name == "api");
        var frontend = model.Resources.Single(resource => resource.Name == "frontend");

        model.Resources.Should().Contain(resource => resource.Name == "foundryProject");
        model.Resources.Should().Contain(resource => resource.Name == "reviewer");
        model.Resources.OfType<ParameterResource>().Should().NotContain(resource => resource.Name == "foundryProject");
        api.Annotations.OfType<ResourceRelationshipAnnotation>()
            .Where(relationship => relationship.Type == "Reference")
            .Select(relationship => relationship.Resource.Name)
            .Should().Contain(["foundry", "foundryProject", "reviewer", "cosmos", "documents", "sessions"]);
        api.Annotations.OfType<WaitAnnotation>()
            .Select(wait => wait.Resource.Name)
            .Should().Contain(["reviewer", "cosmos"]);
        frontend.Annotations.OfType<WaitAnnotation>()
            .Select(wait => wait.Resource.Name)
            .Should().Contain("api");
    }
}
