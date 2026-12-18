# Quickstart: Local Development with Aspire

Get Marginalia running locally using .NET Aspire. Aspire orchestrates all services (API, frontend, Azure AI Foundry) with a single command — including dependency installation, builds, and service startup.

> **Looking to deploy to Azure?** See [Deploy to Azure with Azure Developer CLI](quickstart-azure.md).

## Prerequisites

### .NET SDKs

Install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
selected by `marginalia-service/global.json`. Also install the
[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), which supplies
the .NET 10 and ASP.NET Core runtimes used by the application.

```bash
dotnet --list-sdks
dotnet --list-runtimes
# Expected: SDK 11.0.100 or a compatible feature release, plus .NET 10 runtimes.
```

### Aspire CLI

Install [Aspire CLI 17.0.2](https://aspire.dev/get-started/install-cli/) with its
orchestration bundle. The legacy Aspire workload is not required.

On Windows, use PowerShell:

```powershell
Invoke-WebRequest https://aspire.dev/install.ps1 -OutFile aspire-install.ps1
.\aspire-install.ps1 -Version 17.0.2
```

On Linux or macOS:

```bash
curl -fsSL https://aspire.dev/install.sh | bash -s -- --version 17.0.2
```

Verify the installation:

```bash
aspire --version
```

The repository pins Aspire 17.0.2 in `aspire.config.json`.
Foundry hosting and the Foundry project OpenAI client use the matching preview
packages because these integrations do not have a stable release.
The API uses `AddAzureProjectOpenAIClient("foundryProject")` with the `reviewer`
deployment. Local credentials and deployed managed identity remain supported.
Message-content telemetry is disabled.

### Docker

Start [Docker Desktop](https://www.docker.com/products/docker-desktop/) with
Linux containers before you start Aspire. The local Cosmos DB emulator needs it.

### Node.js and pnpm

Install [Node.js 22 LTS](https://nodejs.org/) or later, then enable the repository's pinned pnpm version:

```bash
corepack enable
corepack prepare pnpm@10.34.10 --activate
pnpm --version
```

The package manifests pin pnpm 10.34.10 to match CI and preserve the security
overrides. Later pnpm versions moved override settings out of `package.json`.
Do not regenerate the lockfiles with a version that ignores those settings.

### Azure CLI

Install the [Azure CLI](https://learn.microsoft.com/cli/azure/install-azure-cli) and sign in:

```bash
az login
```

### Azure subscription

You need an active Azure subscription with access to deploy Azure AI Foundry resources. The default region is **swedencentral** — ensure your subscription has quota for `gpt-6-luna` (GlobalStandard SKU) in that region.

## 1. Clone the repository

```bash
git clone https://github.com/PlagueHO/marginalia.git
cd marginalia
```

## 2. Set required Azure user secrets for local provisioning

Aspire provisions Azure AI Foundry resources automatically on first run. Authenticate and provide subscription settings via [dotnet user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) so values stay out of source control.

Provisioning and model use can incur Azure charges. Confirm the subscription,
resource limits, model capacity, and budget before startup.

```bash
# Sign in to Azure CLI for the target tenant
az login --tenant <tenant-id>

# Verify the correct subscription
az account show --query "{name:name, id:id, tenantId:tenantId}" -o table
```

Set required AppHost user secrets:

```bash
cd marginalia-service/src/Orchestration/AppHost
dotnet user-secrets set "Azure:SubscriptionId" "<subscription-id>"
dotnet user-secrets set "Azure:TenantId" "<tenant-id>"
dotnet user-secrets set "Azure:Location" "<azure-region>"
```

> **Tip:** Get your subscription and tenant IDs with `az account show`. Use `swedencentral` to match the default local configuration, or set another supported Azure region if you update the AppHost settings accordingly.

Ensure all three keys are set:

- `Azure:SubscriptionId`
- `Azure:TenantId`
- `Azure:Location`

## 3. Run the app

### Use an existing Foundry project without provisioning

To skip Foundry account, project, and model provisioning during local runs,
set the project's connection string before startup. The existing model deployment
defaults to `reviewer`. Set `FOUNDRY_MODEL_NAME` to use another existing deployment.

```powershell
$env:ConnectionStrings__foundryProject = "Endpoint=https://<account>.services.ai.azure.com/api/projects/<project>"
$env:FOUNDRY_MODEL_NAME = "<existing-deployment-name>"
aspire run --isolated
```

This mode still uses the local Cosmos DB emulator and requires Docker.
It makes no Foundry provisioning or role-assignment changes.
Your signed-in Azure identity must already have model access.
Analysis uses the existing model and can incur usage charges.
Publishing and production model selection remain unchanged.

Remove `ConnectionStrings__foundryProject` from the shell environment, or set it
to an empty or whitespace-only value, to return to the provisioning workflow
below. These values can also be set in AppHost user secrets. Do not put
credentials in the connection string.

### Provision Foundry resources

From the repository root, start Aspire with isolated ports:

```bash
aspire run --isolated
```

Aspire will:

1. Install frontend dependencies (`pnpm install`)
1. Build the .NET API project
1. Provision Azure Microsoft Foundry resource with Foundry Project.
1. Deploy the `reviewer` (`gpt-6-luna`) model to the provisioned Foundry Project.
1. Start the API and frontend dev server.
1. Open the Aspire Dashboard

First run takes several minutes while Azure AI Foundry resources are provisioned. Subsequent runs are much faster.

### Resource URLs

Isolated runs use dynamic ports. Read the dashboard URL from the terminal.
Use the current `api` and `frontend` resource URLs from that dashboard.
Do not reuse URLs from an earlier run or another worktree.

## 4. First usage walkthrough

1. **Open the Aspire Dashboard**. Use the URL from the current terminal output.
1. **Find the frontend URL**. Locate the `frontend` resource and open its current endpoint link.
1. **Upload a document** — upload a `.docx` file or paste text directly into the editor.
1. **Check AI model settings**. Confirm that the Foundry project and `reviewer` deployment are configured. Authentication uses Microsoft Entra ID, not an API key.
1. **Click "Analyze"** — Marginalia sends your text to the AI model and returns suggestions for improving your narrative flow.

## Model configuration

Aspire provisions this AI model deployment by default:

| Deployment | Model | Version | SKU | Capacity |
| --- | --- | --- | --- | --- |
| `reviewer` | `gpt-6-luna` | `2026-09-22` | GlobalStandard | 50 |

The dedicated `judge` deployment used by the AI evaluation pipeline is provisioned by the shared Azure infrastructure described in [quickstart-azure.md](quickstart-azure.md), not by the local Aspire AppHost.

### Override model settings

You can change the model name and version via environment variables:

| Setting | Environment variable | Default |
| --- | --- | --- |
| Model name | `MicrosoftFoundry__modelName` | `gpt-6-luna` |
| Model version | `MicrosoftFoundry__modelVersion` | `2026-09-22` |

Set overrides with environment variables:

```bash
export MicrosoftFoundry__modelName="gpt-6-luna"
export MicrosoftFoundry__modelVersion="2026-09-22"
```

## Access code protection

When running in single-user mode (without Entra ID authentication), you can optionally protect the application with an access code. When configured, the frontend displays an access code dialog on first load and the backend API rejects requests without a valid `X-Access-Code` header.

When the access code is not set or empty, the application is fully open with no access gate — this is the default behavior.

### Configure via appsettings

In `marginalia-service/src/Api/appsettings.json` (or `appsettings.Development.json`):

```json
{
  "AccessControl": {
    "AccessCode": "your-access-code-here"
  }
}
```

### Configure via environment variable

```bash
export ACCESS_CODE="your-access-code-here"
```

Or on Windows:

```powershell
$env:ACCESS_CODE = "your-access-code-here"
```

### Configure for production deployment

When deploying to Azure via GitHub Actions, add an `ACCESS_CODE` secret to your GitHub repository (or the `prod` environment). If the secret is set, the CD pipeline passes it through to the Azure Container App as an environment variable. If the secret is not set, the application runs without access code protection.

1. Go to your GitHub repository **Settings** > **Secrets and variables** > **Actions**.
1. Click **New repository secret** (or add to the `prod` environment).
1. Set **Name** to `ACCESS_CODE` and **Value** to your desired access code.

The secret flows through the workflow chain: `continuous-delivery.yml` → `deploy-production.yml` → `provision-infrastructure.yml` → Bicep `accessCode` parameter → Container App `ACCESS_CODE` environment variable.

### How it works

1. The frontend checks `GET /api/config/access-status` on startup to determine if an access code is required.
1. If required, a modal dialog prompts for the access code before allowing access.
1. The access code is stored in the browser's session storage (cleared when the tab closes).
1. All API requests include the access code in the `X-Access-Code` header.
1. Health endpoints (`/health`, `/alive`) and the access status endpoint are not protected.

> **Note:** This is a lightweight access gate for single-user deployments, not a high-security authentication mechanism. For production multi-user deployments, use Entra ID authentication.

## Run tests

### Backend

```bash
cd marginalia-service
dotnet test --solution Marginalia.slnx --filter TestCategory=Unit --ignore-exit-code 8
```

### Frontend

```bash
cd marginalia-app
pnpm test
```

## Troubleshooting

| Symptom | Fix |
| --- | --- |
| `aspire` command not found | Install Aspire CLI 17.0.2 with the official installation script. Restart the terminal to reload `PATH`. |
| Selected .NET SDK cannot start | Install the SDK selected by `marginalia-service/global.json`, including its runtime. Keep the .NET 10 application runtimes installed. |
| Cosmos DB emulator cannot start | Start Docker Desktop with Linux containers and confirm that `docker info` succeeds. |
| Azure provisioning fails with quota error | Ensure your subscription has `gpt-6-luna` GlobalStandard quota in `swedencentral`. Try a different region by setting `Azure__Location` in launchSettings. |
| `pnpm: command not found` | Run `corepack enable && corepack prepare pnpm@10.34.10 --activate` |
| Frontend shows connection errors | Ensure the API is running — check the Aspire Dashboard for service health. The frontend waits for the API via `WaitFor`. |
| Port conflicts | Use `aspire run --isolated` and open the current resource URLs. Do not stop another worktree's processes. |
| `Azure:SubscriptionId` not set | Set user secrets as described in step 2. Aspire needs these to provision AI Foundry resources. |

## Next steps

- **Deploy to Azure** — see [Deploy to Azure with Azure Developer CLI](quickstart-azure.md) (coming soon).
- **Architecture** — read the [PRD](./design/prd.md) for product requirements and design context.
