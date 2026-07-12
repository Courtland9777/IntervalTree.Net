# Publication Runbook

This runbook records the narrow NuGet Trusted Publishing path used to publish `IntervalTree.Net` `0.1.0-alpha.1`. It does not approve another package version, publish symbols again, create a GitHub release, create a tag, create secrets, create a NuGet API key, or approve broader release automation.

The completed publication used `.github/workflows/nuget-publish.yml`, run manually with `workflow_dispatch`, after the matching NuGet.org Trusted Publishing policy was configured. Do not create or use a NuGet API key for future publication work unless Trusted Publishing is unavailable or blocked and source-of-truth is updated again.

## Current Publication Status

- Published package: `IntervalTree.Net`
- Published version: `0.1.0-alpha.1`
- Publication mechanism: GitHub Actions Trusted Publishing with OIDC
- Workflow: `.github/workflows/nuget-publish.yml`
- Environment: `nuget-release`
- GitHub release: none
- Git tag: none
- Stored NuGet API key: none
- GitHub secret containing a NuGet API key: none
- Additional NuGet versions approved: none

## Preconditions

These preconditions governed the completed `0.1.0-alpha.1` publication and remain the minimum baseline for any separately approved future version:

- Source-of-truth approval still matches the exact repository, package ID, version, workflow, and release boundaries.
- The NuGet.org Trusted Publishing policy is configured before the workflow is run.
- The workflow is run from the repository default branch.
- The `.nupkg` and `.snupkg` artifacts are inspected before publishing.
- No NuGet API key is created.
- No GitHub secret contains a NuGet API key.
- No GitHub release or git tag is created unless separately approved.

## NuGet.org Trusted Publishing Policy

The completed publication used this NuGet.org policy shape:

- Repository owner: `Courtland9777`
- Repository: `IntervalTree.Net`
- Workflow file: `nuget-publish.yml`
- Environment: `nuget-release`

NuGet's Trusted Publishing documentation says the workflow file value should be the file name only, not the `.github/workflows/` path.

The policy owner must own or be allowed to publish `IntervalTree.Net`. The workflow requires a manual `nuget_user` input containing the nuget.org username/profile name, not an email address. This input is not an API key.

## Release-Candidate Rebuild Baseline

The workflow performs a release-candidate rebuild from the repository default branch:

```shell
dotnet restore IntervalTree.Net.sln
dotnet build IntervalTree.Net.sln --configuration Release --no-restore
dotnet test IntervalTree.Net.sln --configuration Release --no-build
dotnet pack src/IntervalTree.Net/IntervalTree.Net.csproj --configuration Release --no-build --output artifacts/package-publish
bash scripts/smoke-test-local-package.sh
bash scripts/inspect-package-artifacts.sh artifacts/package-publish
```

If any command fails in a future approved publication, stop. Do not publish.

## Package ID Recheck History

Before `0.1.0-alpha.1` was published, the workflow checked:

```shell
curl -sS -o /tmp/intervaltree-net-index.json -w "%{http_code}" https://api.nuget.org/v3-flatcontainer/intervaltree.net/index.json
```

Historical interpretation for the first publication:

- HTTP 404 can indicate no exact package ID exists at that flat-container endpoint at the time of the check.
- HTTP 200 means the exact package ID already exists and blocks publishing with `PackageId` `IntervalTree.Net`.
- Any other HTTP status, network failure, or tool failure is inconclusive. Stop and do not guess.

This check was not a reservation. Now that `0.1.0-alpha.1` is published, the flat-container index is expected to return HTTP 200 for `intervaltree.net`.

## Artifact Inspection

Before any separately approved future publication, inspect the generated artifacts with:

```shell
bash scripts/inspect-package-artifacts.sh artifacts/package-publish
```

Confirm:

- `.nupkg` package ID is `IntervalTree.Net`.
- Version is `0.1.0-alpha.1`.
- README is included.
- MIT license expression is present.
- XML documentation is included.
- Repository metadata is present.
- The `net8.0` dependency group has no unexpected dependencies.
- `.snupkg` is generated and contains `lib/net8.0/IntervalTree.Net.pdb`.

If the artifacts do not match expectations, stop. Do not publish.

## Trusted Publishing Workflow

For the completed `0.1.0-alpha.1` publication, `.github/workflows/nuget-publish.yml` was run manually from GitHub Actions. The workflow:

- Requires `contents: read` and `id-token: write`.
- Uses the `nuget-release` GitHub environment.
- Confirms the workflow is running from the default branch.
- Confirms `PackageId` is `IntervalTree.Net` and `Version` is `0.1.0-alpha.1`.
- Rechecks `https://api.nuget.org/v3-flatcontainer/intervaltree.net/index.json` immediately before publishing.
- Restores, builds, tests, packs, smoke-tests, and inspects package artifacts.
- Uses `NuGet/login@v1` with GitHub OIDC to request a short-lived temporary key from NuGet.org.
- Uses `dotnet nuget push` against `https://api.nuget.org/v3/index.json` without `--skip-duplicate` and without disabling symbols.

Do not rerun the workflow for another version until source-of-truth separately approves that version and the NuGet.org Trusted Publishing policy remains correctly configured. Do not add API-key secrets as a fallback inside this workflow.

## Completed Post-Publish Verification

Post-publication verification for `0.1.0-alpha.1` confirmed:

- The NuGet flat-container index for `intervaltree.net` returned HTTP 200 and listed `0.1.0-alpha.1`.
- The exact package download endpoint returned HTTP 200.
- The Trusted Publishing workflow completed the package and symbol publication steps successfully.
- A new temporary external `net8.0` consumer project installed `IntervalTree.Net` `0.1.0-alpha.1` from NuGet.org.
- External consumer verification passed for construction, interval adds, point query, and overlap query behavior.
- Source-of-truth recorded the publication result and verification boundaries.

## Recovery Expectations

Published NuGet package versions cannot be overwritten. A bad published version generally requires one or more of:

- Publishing a corrected new version.
- Unlisting the bad version.
- Deprecating the bad version with clear guidance.
- Updating documentation to point consumers to the corrected version.

Do not try to solve a bad publication by reusing the same version number.
