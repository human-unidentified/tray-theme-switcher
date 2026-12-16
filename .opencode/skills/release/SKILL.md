---
name: Release
description: Prepare and verify a tray-theme-switcher release (version bump, changelog, tag, GitHub workflow)
---

# Release checklist

The user creates releases; the agent only prepares and checks. Follow `docs/release.md` for details.

1. Read `docs/release.md` and confirm the working tree is clean (`git status`).
2. Check that the `CI` workflow is green on `main`.
3. Propose the next version before changing anything: the git tag is the source of truth, the workflow stamps it into the exe and rejects versions that do not increase.
4. Update `CHANGELOG.md`: rename the top `## [Unreleased]` section to the new version with the date, add a fresh `## [Unreleased]` above it.
5. Commit the version bump and changelog separately from other work. Do not push, tag, or publish without the user's explicit instruction.
6. After the user pushes the tag, verify with `gh`: the `Build and Release` workflow run is green, both RID assets and their `.sha256` files are attached, and the release notes equal the top changelog section.
