# RSS Project

<p align="center"><img src="src/Filee.App/Assets/Icons/rss-project.svg" alt="RSS Project logo" width="144"></p>

**RSS Project** is a desktop file-conversion application rebranded and maintained by **Razeen Smart Solution**.

The application is designed to make file conversion fast and accessible through a desktop workflow. Select or drag files, choose an available output format, and let the application process the conversion with local engines where supported.

## Product

- **Product name:** RSS Project
- **Publisher:** Razeen Smart Solution
- **Website:** https://www.rsscctvsolution.eu.cc
- **Support:** rsscctvsolution@gmail.com
- **Repository:** https://github.com/riyazamra1/RSS-Filee

## Capabilities

The current codebase includes a broad conversion engine and desktop integrations, including:

- Image, vector, document, spreadsheet and presentation conversion.
- PDF operations such as merge, split, compression and signing.
- Audio, video, subtitle, archive, e-book, CAD, font and data-format workflows.
- Batch conversion, conversion presets, watch folders and multi-step conversion routing.
- Desktop drag-and-drop workflows, a radial format selector, context-menu integration and a command-line interface.
- Light and dark themes, localization and configurable conversion settings.

Some formats depend on optional conversion engines. Actual availability depends on the installed engines and the operating system.

## Release security

Official RSS Project builds keep in-app updates disabled until the RSS ECDSA update-verification public key is configured. Download releases manually from the official GitHub Releases page and verify the accompanying SHA-256 checksums. Windows releases must be signed with an RSS-owned Authenticode certificate before public distribution.

## License and attribution

This repository is based on the upstream Filee project and retains its MIT license and required upstream copyright/permission notice. RSS Project is the rebranded distribution; inherited code is not claimed as originally authored by Razeen Smart Solution.

## Technology

- C# and .NET 10
- Avalonia UI
- Cross-platform desktop architecture for Windows, Linux and macOS

## Build

Install the .NET 10 SDK, then run:

```bash
dotnet restore
dotnet build Filee.slnx
dotnet test Filee.slnx
```

The solution and project files may retain internal technical identifiers during the branding transition. Those identifiers do not change the product's displayed name.

## Privacy

Conversions are processed on the user's device where supported. Some formats depend on optional third-party engines, and network-dependent features may contact external services. Review the application settings and third-party notices before deployment in managed environments.

## License

This project includes software distributed under the MIT License. See [LICENSE](LICENSE) and [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for the applicable license and third-party notices.
