# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- Added a local-only Foundry connection-string option that skips Azure
  provisioning and supports an existing model deployment through `FOUNDRY_MODEL_NAME`.
  Empty or whitespace-only values retain the default provisioning workflow.
- Updated Azure Verified Modules: Virtual Network 0.11.0, Log Analytics Workspace
  0.16.2, Private Endpoint 0.12.2, Cosmos DB Account 0.21.2, Container Apps
  Environment 0.17.1, and Container App 0.23.1. Existing deployment parameters
  remain unchanged.
- Updated Aspire to 17.0.2, including the matching Foundry preview integrations.
- Replaced the deprecated AppHost SDK and discontinued AI Inference client with
  the standard .NET SDK and Foundry project OpenAI integration.
- Updated Aspire CLI setup and isolated-start instructions. CI and the dev
  container now install the SDK selected by `global.json` alongside .NET 10.
- Aligned Dependabot version updates with the shared monthly maintenance policy
  while keeping security updates event-driven.

### Fixed

- Prevented Foundry editorial rewrites from adding unsupported events, timing,
  frequency, causes, quotations, sensory details, or historical claims.
- Aligned the API container, SDK, development environment, and package versions
  with .NET 10 to allow the application to start with the Microsoft.NETCore.App
  10.0.0 runtime.
- Fixed the Continuous Delivery workflow so GitVersion setup uses the
  compatible 7.0.x release.
- Updated vulnerable npm dependency graphs and removed stale subproject entries
  from the root lockfile. Kept the npm and pnpm tooling lockfiles in sync.
- Pinned pnpm 10.34.10 in the package manifests so local installs honor the
  security overrides and use the same pnpm major version as CI.
- Pinned affected third-party GitHub Actions to commit SHAs and set explicit,
  limited workflow permissions without changing the production release gate.
- Added an explicit document-deletion authorization filter that shares the
  access-code check with the middleware and preserves anonymous mode.
- Overrode VitePress 1.6.4's Vite dependency with patched Vite 6.4.6. Remove this
  docs-only override when a stable VitePress release supports a patched Vite
  version directly.
- Installed the pinned Aspire CLI in C# CodeQL autobuild so Aspire 17.0.2 can
  resolve its required orchestration bundle.
- Removed mirror-specific tarball URLs from the documentation lockfile so
  dependency restoration works with the default package registry.

## [1.3.1] - 2026-06-06

### Changed

- Renamed AI Foundry project references from `ai-foundry` to `foundryProject` across
  AppHost, API startup, evaluation environment setup, and related docs/configuration.
- Updated AppHost project SDK version and added a dedicated `nuget.config` for service
  package source configuration.

### Dependencies

- Bump `@shadcn/ui` from 4.8.2 to 4.8.3.
- Bump `react-router-dom` from 7.15.1 to 7.16.0.
- Bump ESLint group in `marginalia-app` with 2 updates.

## [1.3.0] - 2026-05-29

### Added

- AI evaluation suite for `FoundrySuggestionService`, including compressed-history and
  full-document scenarios with quality metric assertions.
- Segmented pill-shaped theme toggle replacing the previous single-button header control,
  with the full pill area clickable to cycle modes.
- CodeQL analysis workflow with a custom logging-safety query.

### Changed

- Reorganized documentation pages into `docs/design/` subtree with updated VitePress routes.
- Refactored logging and improved sanitization in the OpenTelemetry pipeline.
- Added optional access-code guard for test environments.
- Normalized VS Code frontend lint tasks to explicit `pnpm run` invocations.
- Updated Dependabot configuration: daily schedules and grouped ecosystems for devcontainer,
  NuGet, npm, and GitHub Actions.
- Updated `.editorconfig` line-ending rules.
- Refreshed pull request template for clarity.
- Updated CI/CD workflows for backend and frontend, including reformatted GitHub App commands.
- Added best-practice instruction files for C#, PowerShell, TypeScript, and React.

### Fixed

- Removed `aspire.cli` from the tool manifest to resolve AI Evaluation CI failures.
- Fixed dotnet tool restore failures caused by tool ordering in `dotnet-tools.json`.
- Hardened AI evaluation: relaxed flaky scenario bounds, fixed quality metric lookup, fixed
  judge model provisioning, accepted `output_text` chat parts, and handled nested
  `text.value` payloads and `temperature=0`-rejecting judge models.
- Fixed race condition in `CliRunnerResolveTests` by disabling parallel execution on that class.
- Fixed AI evaluation test failures caused by VSTest incompatibility with the .NET 10 SDK.

### Dependencies

- Bump `dotnet-sdk` from 10.0.201 to 10.0.300.
- Bump `DocumentFormat.OpenXml` from 3.3.0 to 3.5.1.
- Bump `Microsoft.AspNetCore.OpenApi` from 10.0.0 to 10.0.8.
- Bump Microsoft packages group (5 updates) including `Azure.Identity` and
  `Azure.Monitor.OpenTelemetry.AspNetCore`.
- Bump `coverlet.collector` and 2 other NuGet packages.
- Bump `aspire.cli` and 4 other NuGet packages.
- Bump `linkify-it` from 5.0.0 to 5.0.1.
- Bump `katex` from 0.16.40 to 0.16.47.
- Bump `get-east-asian-width` from 1.5.0 to 1.6.0.
- Bump `lucide-react` (ui-utilities group).
- Bump `picomatch` (npm_and_yarn group).
- Bump `markdownlint-cli2` from 0.21.0 to 0.22.1.
- Bump React group with 3 updates.
- Bump Vite from 8.0.1 to 8.0.5, plus Vite group with 2 updates.
- Bump ESLint group with 4 updates.
- Bump Tailwind group with 2 updates.
- Bump testing group with 3 updates.
- Bump GitHub Actions group with 4 updates.
- Bump devcontainer-dependencies group with 3 updates.

## [1.2.2] - 2026-05-18

### Changed

- Removed the `AZURE_STATIC_WEB_APP_CUSTOM_DOMAIN` secret from the production deployment workflow.

## [1.2.1] - 2026-05-18

### Fixed

- Restored `AZURE_STATIC_WEB_APP_CUSTOM_DOMAIN` secret to the validate and provision
  CI/CD jobs, which was inadvertently removed in the previous release.

## [1.2.0] - 2026-05-18

### Added

- `Marginalia.Tools.Cli` — a new command-line tool for importing and exporting documents
  via the Marginalia API, with job status polling and unit test coverage.
- Mode-aware user scoping for bulk import/export: single-user mode exports/imports all
  manuscripts while multi-user mode is restricted to the current user's data. Includes
  import normalization to prevent cross-user data leakage.
- GitHub App scripts for automation support.

### Changed

- Removed custom domain secret from deployment configuration.
- Normalized markdown documentation filename casing.
- Updated package versions across project files.

## [1.1.10] - 2026-05-10

### Changed

- Refined custom domain handling in deployment templates.

## [1.1.9] - 2026-05-10

### Added

- Dynamic page titles that reflect the active page and selected item context.
- User-facing handling for AI content filter blocks with structured API errors and categorized trigger details.

### Changed

- Added support for custom domains in Azure Static Web App deployment.
- Refreshed documentation and visuals, including architecture and how-it-works diagrams, deployment guidance, and configuration notes.
- Updated workflow actions, container image references, and template hashes used by deployment automation.

### Fixed

- Improved content filter log formatting and expanded related test and type export coverage.

### Dependencies

- Aligned Aspire package versions in `marginalia-service` to 13.2.4.

### Removed

- Outdated GitHub workflow files.
- Accidentally committed `package-lock.json`; added ignore rules to prevent reintroduction.

## [1.1.8] - 2026-04-13

### Added

- `ContentFilterException` domain exception to represent Azure OpenAI content filter rejections with per-category filter results.
- Content filter detection in `FoundrySuggestionService` via `TryParseContentFilterResults()` method.
- HTTP 422 Unprocessable Entity response in `DocumentsController` when content filter is triggered, with structured error payload including triggered categories.
- Content filter error handling in `EditorPage` with user-friendly toast messaging distinguishing content safety blocks from other failures.
- Support for `error` field in API error response parsing (`api.ts`).
- `ContentFilterCategory` interface and unit tests for content filter error handling.
- GitHub issue templates for bug reports, chores, and feature requests.
- Unit tests for document summary handling with legacy null collections.
- Serialization tests for `Suggestion` model deserialization behavior.

### Changed

- Use `vars.AZURE_LOCATION` with fallback to `inputs.AZURE_LOCATION` in provision and validate workflows.

### Fixed

- Handle null collections for suggestions and paragraphs when creating document summaries.
- Allow empty `ParagraphId` in `Suggestion` model for backward compatibility with legacy data.

## [1.1.7] - 2026-04-13

### Added

- Document deletion feature with API endpoint, `DeleteConfirmationDialog` component, and unit tests.
- Unit tests for `DocumentsController` suggestion status updates.
- `rejectedCount` to suggestion state management and props.
- `buildSummaryMessage` function for alert summaries, extracted to a separate file.
- Merge accepted suggestions into paragraphs during analysis.
- Summary display in `ReplaceAnalysisConfirmationDialog`.
- Unit tests for `SuggestionMergeService` and `WordDocumentService`.

### Changed

- Refactor `Document` model to use `Paragraphs` instead of `Content`.
- Refactor `Suggestion` model to reference `ParagraphId` instead of `TextRange`.
- Refactor `SuggestionUpdateRequest` to use `userSteeringInput` instead of `modifiedText`.
- Update `useSuggestions` hook to reflect changes in suggestion status handling.
- Update `WordDocumentService` to apply suggestions based on new status logic.
- Add `DocumentFormat.OpenXml` project dependency.

### Removed

- `TextRangeTests` (no longer needed after model refactor).

## [1.1.6] - 2026-04-12

### Added

- Document title renaming feature with API endpoint and `UpdateDocumentTitleRequest` model.
- Theme toggle functionality in the app header.
- Tooltip for accepted suggestions in the document editor.
- Resizable panels in the main layout.
- Telemetry for API error tracking.

### Changed

- Replace `Loader2` icons with a new `Spinner` component for consistency across the app.
- Introduce `gradientText` and `mutedText` utility classes for text styling.
- Enhance `FoundrySuggestionService` to support structured outputs with a JSON schema.
- Refactor role assignment logic to ignore empty principal IDs in Cosmos DB and Foundry resources.
- Update Bicep and JSON templates to support nullable principal IDs.
- Update badge styles for suggestion statuses.
- Update package versions in `marginalia-service`.

### Fixed

- New favicon design.

## [1.1.5] - 2026-04-11

### Added

- .NET 10 backend with ASP.NET Core API and .NET Aspire orchestration
- React 19 frontend with TypeScript, Vite, and shadcn/ui
- Document upload, analysis, and annotation workflow
- AI-powered editorial suggestions via Azure AI Foundry
- Cosmos DB document and session repositories
- Azure Bicep infrastructure as code
- OpenTelemetry instrumentation for frontend and backend
- Smoke tests and CI/CD workflows
