using Azure.Core;
using Azure.Identity;
using Marginalia.Api.Authentication;
using Marginalia.Domain.Interfaces;
using Marginalia.Infrastructure.Services;

namespace Marginalia.Api.Extensions;

public static class FoundryServiceExtensions
{
    public static void AddFoundrySuggestionService(this IHostApplicationBuilder builder)
    {
        if (string.IsNullOrWhiteSpace(builder.Configuration.GetConnectionString("foundryProject")))
        {
            builder.Services.AddSingleton<ISuggestionService, NoOpSuggestionService>();
            return;
        }

        // Use managed identity directly in ACA to avoid caching cold-start credential failures.
        var credential = new AiFoundryTokenCredential(
            builder.Environment.IsDevelopment()
                ? new DefaultAzureCredential()
                : new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned));

        builder.Services.AddSingleton<TokenCredential>(credential);
        var deploymentName = builder.Environment.IsDevelopment()
            ? builder.Configuration["FOUNDRY_MODEL_NAME"] ?? "reviewer"
            : "reviewer";
        builder.AddAzureProjectOpenAIClient("foundryProject",
            configureSettings: settings =>
            {
                settings.Credential = credential;
                settings.EnableSensitiveTelemetryData = false;
            })
            .AddChatClient(deploymentName);
        builder.Services.AddSingleton<ISuggestionService, FoundrySuggestionService>();
    }
}
