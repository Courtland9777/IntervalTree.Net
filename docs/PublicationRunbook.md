# Publication Runbook

This runbook documents the approved narrow NuGet Trusted Publishing path for `IntervalTree.Net` `0.1.0-alpha.1`. It does not publish a package, publish symbols, create a GitHub release, create a tag, create secrets, create a NuGet API key, or approve broader release automation.

Publication is approved only through `.github/workflows/nuget-publish.yml`, run manually with `workflow_dispatch`, after the matching NuGet.org Trusted Publishing policy is configured. Do not create or use a NuGet API key for this publication unless Trusted Publishing is unavailable or blocked and source-of-truth is updated again.

## Preconditions

- Source-of-truth approval still matches the exact repository, package ID, version, workflow, and release boundaries.
- The NuGet.org Trusted Publishing policy is configured before the workflow is run.
- The workflow is run from the repository default branch.
- The exact package ID availability check is repeated immediately before publishing.
- The `.nupkg` and `.snupkg` artifacts are inspected before publishing.
- No NuGet API key is created.
- No GitHub secret contains a NuGet API key.
- No GitHub release or git tag is created unless separately approved.

## NuGet.org Trusted Publishing Policy

Configure the NuGet.org policy before running the workflow:

- Repository owner: `Courtland9777`
- Repository: `IntervalTree.Net`
- Workflow file: `nuget-publish.yml`
- Environment: `nuget-release`

NuGet's Trusted Publishing documentation says the workflow file value should be the file name only, not the `.github/workflows/` path.

The policy owner must own or be allowed to publish `IntervalTree.Net`. The workflow requires a manual `nuget_user` input containing the nuget.org username/profile name, not an email address. This input is not an API key.

## Release-Candidate Rebuild

The workflow performs the release-candidate rebuild from the repository default branch:

```shell
dotnet restore IntervalTree.Net.sln
dotnet build IntervalTree.Net.sln --configuration Release --no-restore
dotnet test IntervalTree.Net.sln --configuration Release --no-build
dotnet pack src/IntervalTree.Net/IntervalTree.Net.csproj --configuration Release --no-build --output artifacts/package-publish
bash scripts/smoke-test-local-package.sh
bash scripts/inspect-package-artifacts.sh artifacts/package-publish
```

If any command fails, stop. Do not publish.

## Immediate Package ID Recheck

Immediately before publishing, the workflow checks:

```shell
curl -sS -o /tmp/intervaltree-net-index.json -w "%{http_code}" https://api.nuget.org/v3-flatcontainer/intervaltree.net/index.json
```

Interpretation:

- HTTP 404 can indicate no exact package ID exists at that flat-container endpoint at the time of the check.
- HTTP 200 means the exact package ID already exists and blocks publishing with `PackageId` `IntervalTree.Net`.
- Any other HTTP status, network failure, or tool failure is inconclusive. Stop and do not guess.

This check is not a reservation.

## Artifact Inspection

Before publishing, inspect the generated artifacts with:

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

Run `.github/workflows/nuget-publish.yml` manually from GitHub Actions. The workflow:

- Requires `contents: read` and `id-token: write`.
- Uses the `nuget-release` GitHub environment.
- Confirms the workflow is running from the default branch.
- Confirms `PackageId` is `IntervalTree.Net` and `Version` is `0.1.0-alpha.1`.
- Rechecks `https://api.nuget.org/v3-flatcontainer/intervaltree.net/index.json` immediately before publishing.
- Restores, builds, tests, packs, smoke-tests, and inspects package artifacts.
- Uses `NuGet/login@v1` with GitHub OIDC to request a short-lived temporary key from NuGet.org.
- Uses `dotnet nuget push` against `https://api.nuget.org/v3/index.json` without `--skip-duplicate` and without disabling symbols.

Do not run the workflow until the NuGet.org Trusted Publishing policy is configured. Do not add API-key secrets as a fallback inside this workflow.

## Post-Publish Verification

After any publication attempt:

1. Verify the package page appears on NuGet.org for `IntervalTree.Net` if publication succeeded.
2. Verify version `0.1.0-alpha.1` appears with the expected metadata, README, license, repository link, and target framework.
3. Verify symbol package acceptance/status through NuGet.org.
4. Create a new temporary external `net8.0` consumer project and install from NuGet.org, not from a local package source.
5. Run the same basic consumer behavior covered by `scripts/smoke-test-local-package.sh`.
6. Record the publication attempt and verification result in source-of-truth before making any public or career-material claim.

## Recovery Expectations

Published NuGet package versions cannot be overwritten. A bad published version generally requires one or more of:

- Publishing a corrected new version.
- Unlisting the bad version.
- Deprecating the bad version with clear guidance.
- Updating documentation to point consumers to the corrected version.

Do not try to solve a bad publication by reusing the same version number.
