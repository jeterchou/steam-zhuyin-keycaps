# SignPath onboarding

## Build-only run

Run **Prepare Windows signing** from Actions on `main`. Enter the executable's product version, such as `0.2.2-beta`, and leave `sign` unchecked. The workflow builds and tests the checked-out commit, checks Windows product metadata, and uploads the unsigned executable and a separate provenance manifest. The manifest identifies the source commit, run and attempt, executable SHA-256, and the GitHub artifact ID and ZIP SHA-256. Compare the executable hash after extracting the ZIP. The ZIP digest and executable hash cover different files.

## After approval and account setup

1. Enable MFA on GitHub and SignPath. Install or authorize the SignPath integration for this repository and configure GitHub Actions as a trusted build system. Restrict the trusted source to this repository, the reviewed workflow, and protected `main` under the available SignPath controls.
2. Create a SignPath project and an artifact configuration with a ZIP root containing `SteamZhuyinKeycaps.exe`. Configure PE signing and enforce the product name Steam Zhuyin Keycaps and version rules in SignPath. The workflow independently compares the executable's ProductVersion and FileVersion with the dispatch input before and after signing.
3. Create a release signing policy requiring manual approval for each request. Assign `jeterchou` as approver. Use a submitter token scoped to that project and policy. Confirm that a test request reaches pending approval and that the selected policy does not automatically sign. Inspect the source commit, workflow test result, version, and unsigned artifact before approving.
4. Set the following GitHub Actions variables using the values from the approved configuration.

| Variable | Value |
| --- | --- |
| `SIGNPATH_ORGANIZATION_ID` | SignPath organization ID |
| `SIGNPATH_PROJECT_SLUG` | Project slug |
| `SIGNPATH_SIGNING_POLICY_SLUG` | Release policy slug with required manual approval |
| `SIGNPATH_ARTIFACT_CONFIGURATION_SLUG` | ZIP artifact configuration slug |
| `SIGNPATH_SIGNER_SUBJECT` | Exact Windows certificate subject from the approved signing configuration |
| `SIGNPATH_RELEASE_ENABLED` | Keep unset until the trusted build, token and manual approval policy have been configured and reviewed |

Store the submitter token as the GitHub Actions secret `SIGNPATH_API_TOKEN`. When onboarding is complete, set the enable variable to `true` and explicitly select `sign` for the desired revision on `main`. The workflow waits for the SignPath result for up to 55 minutes. If that times out, inspect the original request in SignPath before rerunning to avoid a duplicate approval request.

The signed executable is accepted only after the workflow verifies its metadata, Authenticode status, certificate subject, and timestamp. It is then uploaded as a workflow artifact with its SHA-256. Release packaging is a separate step using the verified signed executable. Regenerate the ZIP and all release checksums from the final files.

- [SignPath GitHub Actions integration](https://docs.signpath.io/trusted-build-systems/github)
- [SignPath Foundation signing conditions](https://signpath.org/terms)
