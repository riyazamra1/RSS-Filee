# RSS Project

**RSS Project** is a desktop file-conversion application developed and maintained by **Razeen Secure Solution**.

The application is designed to make file conversion fast and accessible through a desktop workflow. Select or drag files, choose an available output format, and let the application process the conversion locally.

## Product

- **Product name:** RSS Project
- **Publisher:** Razeen Secure Solution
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

## Technology

- C# and .NET 10
- Avalonia UI
- Cross-platform desktop architecture for Windows, Linux and macOS

## Build

Install the .NET 10 SDK, then run:

```bash
dotnet restore
dotnet build RSS-Filee.slnx
dotnet test RSS-Filee.slnx
```

The solution and project files may retain internal technical identifiers during the branding transition. Those identifiers do not change the product's displayed name.

## Privacy

Conversion is designed to run locally on the user's computer. Review the application's network and optional-engine settings before deployment in managed environments.

## License

This project includes software distributed under the MIT License. See [LICENSE](LICENSE) and [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) for the applicable license and third-party notices.
