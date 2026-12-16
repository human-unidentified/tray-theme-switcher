# Releasing

Releases are cut by hand: you push a tag, the `Build and Release` workflow does the rest.

## Steps

1. Make sure `main` is green in the `CI` workflow and your working tree is clean.
2. In `CHANGELOG.md`, rename the top `## [Unreleased]` section to `## [X.Y.Z] - YYYY-MM-DD` and adjust it if needed. Add a fresh `## [Unreleased]` section above it for further changes.
3. Commit the changelog and push `main`.
4. Tag the commit: `git tag vX.Y.Z`, then `git push origin vX.Y.Z`. **The tag is the only place you type the version** — no need to edit the csproj. The workflow stamps it into the exe and the asset names.
5. The workflow first checks that the tag is newer than every previous tag (older or equal versions fail the build), then builds both RIDs, attaches `ThemeSwitcher-X.Y.Z-<rid>.exe` and `.sha256` files to the release, and uses the top changelog section as the release notes. Check the run in Actions and the resulting release page.

`workflow_dispatch` runs the same build without creating a release; those assets are named with `0.0.0-dev`, like local builds.

## Versioning

- Semantic versioning: `vMAJOR.MINOR.PATCH`. While the app is young, stay on 0.x: bump MINOR for features, PATCH for fixes.
- The tag defines the version. It is passed to `dotnet publish -p:Version=...`, so the exe and the asset names always match the tag; versions that do not increase are rejected.
- Local and `workflow_dispatch` builds are marked `0.0.0-dev`.
- Never move or delete a published tag or release; cut a new patch release instead.

## Code signing (optional)

Without a signature Windows SmartScreen warns about the executable. The workflow signs the assets only when both secrets are configured:

- `SIGNING_CERTIFICATE_BASE64` — the PFX/P12 certificate file, Base64-encoded (`[Convert]::ToBase64String([IO.File]::ReadAllBytes('cert.pfx'))` locally, stored as a repository secret).
- `SIGNING_CERTIFICATE_PASSWORD` — the PFX password.

The step uses `signtool` with SHA-256 and a DigiCert timestamp server, and is skipped entirely while the secrets are empty. A signing certificate (for example via Azure Trusted Signing or an OV certificate) has to be obtained separately; it is not part of this repository.

## Later

- Publishing to winget or Scoop means submitting manifests to their repositories; do it deliberately after a release is out, not as part of the build workflow.
