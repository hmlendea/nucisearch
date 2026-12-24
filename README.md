[![Donate](https://img.shields.io/badge/-%E2%99%A5%20Donate-%23ff69b4)](https://hmlendea.go.ro/funding)
[![Latest Release](https://img.shields.io/github/v/release/hmlendea/nucisearch)](https://github.com/hmlendea/nucisearch/releases/latest)
[![Build Status](https://github.com/hmlendea/nucisearch/actions/workflows/dotnet.yml/badge.svg)](https://github.com/hmlendea/nucisearch/actions/workflows/dotnet.yml)
[![Security Scan](https://github.com/hmlendea/nucisearch/actions/workflows/security.yml/badge.svg)](https://github.com/hmlendea/nucisearch/actions/workflows/security.yml)
[![License: GPL v3](https://img.shields.io/badge/License-GPLv3-blue.svg)](https://gnu.org/licenses/gpl-3.0)

# NuciSearch

NuciSearch is a lightweight self-hosted search wrapper that routes a query to an appropriate specialised engine based on the selected mode and query pattern.

## 📑 Table of Contents

- [Capabilities](#capabilities)
- [Usage](#usage)
- [System Requirements](#system-requirements)
- [Installation](#installation)
- [Configuration](#configuration)
- [Localisation](#localisation)
- [Development](#development)
  - [Requirements](#requirements)
  - [Setup](#setup)
  - [Build](#build)
  - [Run](#run)
  - [Test](#test)
  - [Release](#release)
  - [Dependencies](#dependencies)
- [GitHub Actions](#github-actions)
- [Project Structure](#project-structure)
- [Architecture](#architecture)
- [Security](#security)
- [Privacy](#privacy)
- [Roadmap](#roadmap)
- [Contributing](#contributing)
- [Code of Conduct](#code-of-conduct)
- [Supporting the Project](#supporting-the-project)
- [License](#license)

## ✨ Capabilities

- Provides `auto`, `text`, `images`, `torrents`, `videos`, and `maps` search modes
- Performs pattern-based routing for common query formats (for example issue keys, Wikidata IDs, and currency conversion requests)
- Integrates with browsers through OpenSearch

## 🚀 Usage

Run the web application, open it in your browser, choose a search mode, and submit your query.

The application can also consume `q` from the query string and redirect automatically:

```text
https://search.nucilandia.ro/?q=minecraft%20wiki%20creeper
```

OpenSearch descriptor:

```text
https://search.nucilandia.ro/opensearch.xml
```

## 🖥️ System Requirements

- **OS:** Linux, MacOS, Windows
- **RAM:** 512 MB minimum
- **Runtime:** ASP.NET Core runtime compatible with .NET 10

## 📦 Installation

[![Obtain it from GitHub](https://raw.githubusercontent.com/hmlendea/readme-assets/master/badges/stores/github.png)](https://github.com/hmlendea/nucisearch/releases)

You can deploy from the published GitHub release artefacts or execute from source using the development commands below.

## ⚙️ Configuration

All settings are loaded from the configuration file. The subsequent keys are recognised:

| Section | Key | Description |
|---------|-----|-------------|
| `Logging:LogLevel` | `Default` | Default application log level |
| `Logging:LogLevel` | `Microsoft.AspNetCore` | ASP.NET Core log level |
| `AllowedHosts` | `*` | Host filtering configuration |
| `NuciLoggerSettings` | `logFilePath` | Path to the log output file |
| `NuciLoggerSettings` | `isFileOutputEnabled` | Whether file logging is enabled |

## 🌍 Localisation

Translations are located in the project's localisation resources. The subsequent languages are currently supported:

| Language | Code | Status |
|----------|------|--------|
| English | `en` | Complete |
| Romanian | `ro-RO` | Complete |

## 🛠️ Development

### Requirements

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Setup

All NuGet dependencies are restored automatically by `dotnet restore`.

### Build

```bash
dotnet build NuciSearch
```

### Run

```bash
dotnet run --project NuciSearch
```

### Test

```bash
dotnet test NuciSearch.slnx
```

### Release

Publishing a GitHub release runs the GitHub Actions workflow (`.github/workflows/github-release.yml`), which builds the release artefacts for every runtime identifier and attaches them to the release:

- **Triggers:** Published GitHub releases
- **Checks:**
  - Determines the .NET version from `NuciSearch/NuciSearch.csproj`
  - Builds the release artefacts through the shared release script
  - Publishes `NuciSearch/bin/Release/nucisearch_*` as release assets
- **Permissions:** Requires `contents: write` to publish the release assets

### Dependencies

| Package | Purpose |
|---------|---------|
| `NuciLog` | Structured application logging |
| `NuciLog.Core` | Core logging abstractions |
| `NuciText.Obfuscation` | Query deobfuscation |

## ⚙️ GitHub Actions

| Workflow | Purpose | What it does |
|----------|---------|--------------|
| [Dependabot](https://github.com/hmlendea/nucisearch/blob/master/.github/dependabot.yml) | NuGet dependency updates | Opens weekly pull requests for dependency updates and groups test dependencies. |
| [.NET](https://github.com/hmlendea/nucisearch/blob/master/.github/workflows/dotnet.yml) | Build and test | Restores dependencies, builds the solution, and runs tests on Linux and Windows. |
| [GitHub Release](https://github.com/hmlendea/nucisearch/blob/master/.github/workflows/github-release.yml) | Release publishing | Builds and attaches release artefacts to published GitHub releases. |
| [Security](https://github.com/hmlendea/nucisearch/blob/master/.github/workflows/security.yml) | Security scanning | Checks vulnerable NuGet packages and analyses C# code with CodeQL. |

## 🗂️ Project Structure

The solution contains the subsequent projects:

- `NuciSearch`: The primary ASP.NET Core Blazor Server application
- `NuciSearch.UnitTests`: Unit tests for the application services
- `NuciSearch.IntegrationTests`: End-to-end integration tests for the HTTP pipeline, localisation, geolocation and search routing

The key directories inside `NuciSearch/` are:

| Directory | Purpose |
|-----------|---------|
| `Components/` | Blazor components, routes, layout, and pages |
| `Localisation/` | IP-based culture provider |
| `Logging/` | Logging operation names and log keys |
| `Resources/` | Localised resource files |
| `Services/` | Search routing and geolocation logic |
| `wwwroot/` | Static assets, styles, and OpenSearch descriptor |

## 🏗️ Architecture

See [ARCHITECTURE.md](./ARCHITECTURE.md) for the system architecture documentation, including component diagrams, data flows, and design decisions.

## 🛡️ Security

See [SECURITY.md](./SECURITY.md) for the security policy, including supported versions, vulnerability reporting, and disclosure policy.

### Security Scan Workflow

The repository includes a GitHub Actions workflow (`.github/workflows/security.yml`) that runs automated security scans:

- **Triggers:** Push to `master`, pull requests to `master`, and weekly on Sundays
- **Checks:**
  - Vulnerable NuGet package detection (`dotnet list package --vulnerable --include-transitive`)
  - CodeQL static analysis for C# code
- **Permissions:** Requires `security-events: write` for CodeQL SARIF upload

## 🔒 Privacy

See [PRIVACY.md](./PRIVACY.md) for the data-handling documentation, including data categories, processing, storage, and external integrations.

## 🗺️ Roadmap

See [ROADMAP.md](./ROADMAP.md) for planned work, including keyword expansion and interface refinement priorities.

## 🤝 Contributing

You are welcome to submit any suggestion, feedback, or modification to this project.

When doing so, please:
- Maintain cross-platform compatibility
- Submit focused pull requests that conform to the existing code style
- Maintain your branch synchronised with `master`
- Revise the documentation when functionality changes
- Properly test all modifications, including edge cases and error conditions
- Include tests for additional or modified functionality
- Raise a new [issue](https://github.com/hmlendea/nucisearch/issues) for problems or suggestions

See the [contributing guidelines](./CONTRIBUTING.md) for details on how to report issues, suggest enhancements, and submit changes.

## 📜 Code of Conduct

See [CODE_OF_CONDUCT.md](./CODE_OF_CONDUCT.md) for the standards of conduct expected in all project spaces.

## 💝 Supporting the Project

Discovered a problem or have a suggestion? [Open an issue](https://github.com/hmlendea/nucisearch/issues)!

If you find this project useful, consider [funding it](https://hmlendea.go.ro/funding) or starring ⭐️ it on GitHub!

[![Donate](https://raw.githubusercontent.com/hmlendea/readme-assets/master/donate_generic.png)](https://hmlendea.go.ro/funding)

## 📄 License

This project is being distributed under the `GNU General Public License v3.0` or later.
See [LICENSE](./LICENSE) for further information.