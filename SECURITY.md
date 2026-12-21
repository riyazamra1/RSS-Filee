# Security policy

## Supported versions

Security fixes are made against the latest RSS Project release on the [official repository](https://github.com/riyazamra1/RSS-Filee/releases). Keep the app updated and include the exact version in every report.

## Reporting a vulnerability

Please do not open a public issue for a security problem.

Report it privately through [GitHub Security Advisories](https://github.com/riyazamra1/RSS-Filee/security/advisories/new).

Include the RSS Project version, operating system, impact, reproduction steps, and a sample file when the issue is triggered by a crafted document. Do not include private data that is not needed to reproduce the issue.

## Scope

In scope:

- RSS Project desktop app, CLI, Setup installer, Explorer/context-menu integration and watch folders.
- Crafted files that cause unexpected file access, code execution, writes outside the output directory, or other security boundary violations.
- Update and optional-engine download verification.
- Handling of user settings, conversion history and local files.

Out of scope:

- Vulnerabilities in third-party engines such as FFmpeg, LibreOffice, Ghostscript, Pandoc, rhwp and 7-Zip. Report those to their maintainers as well; RSS Project can update pinned versions when fixes are available.
- Attacks that require an attacker to already run code as the same user on the affected computer.

## Download and update verification

- **Release packages:** RSS Project publishes release packages through GitHub Releases. SHA-256 checksums are provided with each release.
- **In-app updates:** official release builds must carry the RSS Project ECDSA P-256 update-verification public key. A release build without that key deliberately disables in-app updates rather than accepting checksum-only updates. Until the RSS public key is configured, install updates manually from the official GitHub Releases page.
- **Upstream mirror:** the inherited Filee Cloudflare mirror is disabled. RSS Project does not use the previous owner's download infrastructure.
- **Windows signing:** RSS Project release packages must be signed with an RSS-owned Authenticode certificate. The publisher and issuer pin values still need to be configured before public Windows distribution; do not treat an unsigned or unverified package as an official release.
- **Engine downloads:** engine URLs and SHA-256 values are pinned in [engines.json](src/Filee.Engines/Infrastructure/engines.json). A file whose checksum does not match is discarded. The optional upstream engine mirror is disabled.
- **ARM64 native engines:** the Windows ARM64 build downloads native rhwp and Unhwp artifacts from the same-commit GitHub Actions workflow and verifies the artifact's SHA256SUMS.txt.

File conversion is performed on the user's device where supported. Optional network-connected features, engine downloads, and user-configured services may make network requests; review those settings before processing sensitive documents.
