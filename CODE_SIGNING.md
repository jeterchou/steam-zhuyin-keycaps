# Code signing policy

Public releases are currently unsigned. This policy defines maintainer responsibilities and the process planned for any future signed Windows release. SignPath signing is not active.

## Scope and publisher

Future signing will cover SteamZhuyinKeycaps.exe built from the project's public GitHub repository. The source archive and optional CSS theme are outside the signing scope. Once the Foundation approves the project and signing is active, include the following acknowledgment on the project home page and download or release pages.

> Free code signing provided by [SignPath.io](https://signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).

## Maintainer roles

| Role | Maintainer |
| --- | --- |
| Committer | [jeterchou](https://github.com/jeterchou) |
| Reviewer | [jeterchou](https://github.com/jeterchou) |
| Signing approver | [jeterchou](https://github.com/jeterchou) |

These are the project roles. SignPath account roles will be configured during onboarding. Maintainers must use multi-factor authentication for GitHub and SignPath. A reviewer checks changes from contributors without commit access before merge.

## Build and approval

GitHub Actions builds the executable from a specific revision in the public repository and runs the Windows test suite. Only artifacts from the approved release workflow are eligible for signing. The approver checks the source revision, test result, artifact identity, and release version before manually approving each release signing request. SignPath must enforce the product name Steam Zhuyin Keycaps and the expected product version in each build.

For future signed releases, the release process will verify the Authenticode signature, package the signed executable in the Windows ZIP, and regenerate SHA256SUMS.txt from the final files. The published release notes identify the source revision and signing status.

## Privacy

The application samples the Steam virtual keyboard region locally, including pixels from windows that overlap it. It does not save screenshots, send telemetry, or transfer data over a network. Appearance preferences are stored locally. Windows login startup is optional and uses a shortcut that can be removed from the application's settings. Windows, Steam, and Steam Link handle their own data under their respective policies. See the project's [security and data handling notes](https://github.com/jeterchou/steam-zhuyin-keycaps/blob/main/SECURITY.md).

## Reporting

Report suspected tampering or signing issues through the repository's private vulnerability reporting channel where available. See the [project security instructions](https://github.com/jeterchou/steam-zhuyin-keycaps/security/policy).
