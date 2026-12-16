# Releasing

Releases are cut by hand: you push a tag, the `Build and Release` workflow does the rest.

## Steps

1. Make sure `main` is green in the `CI` workflow and your working tree is clean.
2. Bump `<Version>` in `src/ThemeSwitcher.csproj` to the version you are about to release.
3. In `CHANGELOG.md`, rename the top `## [Unreleased]` section to `## [X.Y.Z] - YYYY-MM-DD` and adjust it if needed. Add a fresh `## [Unreleased]` section above it for further changes.
4. Commit the version bump and the changelog, push `main`.
5. Tag the commit with the same version: `git tag vX.Y.Z`, then `git push origin vX.Y.Z`.
6. The workflow builds both RIDs, attaches `ThemeSwitcher-X.Y.Z-<rid>.exe` and `.sha256` files to the release, and uses the top changelog section as the release notes. Check the run in Actions and the resulting release page.

`workflow_dispatch` runs the same build without creating a release; assets are then named with `dev` instead of a version.

## Versioning

- Semantic versioning: `vMAJOR.MINOR.PATCH`. While the app is young, stay on 0.x: bump MINOR for features, PATCH for fixes.
- The tag must equal `<Version>` from `src/ThemeSwitcher.csproj` with a `v` prefix.
- Never move or delete a published tag or release; cut a new patch release instead.

## Code signing (optional)

Without a signature Windows SmartScreen warns about the executable. The workflow signs the assets only when both secrets are configured:

- `SIGNING_CERTIFICATE_BASE64` — the PFX/P12 certificate file, Base64-encoded (`[Convert]::ToBase64String([IO.File]::ReadAllBytes('cert.pfx'))` locally, stored as a repository secret).
- `SIGNING_CERTIFICATE_PASSWORD` — the PFX password.

The step uses `signtool` with SHA-256 and a DigiCert timestamp server, and is skipped entirely while the secrets are empty. A signing certificate (for example via Azure Trusted Signing or an OV certificate) has to be obtained separately; it is not part of this repository.

## Later

- Publishing to winget or Scoop means submitting manifests to their repositories; do it deliberately after a release is out, not as part of the build workflow.
