# Publication Runbook

This runbook documents a possible future manual publication path. It does not approve publication, publish a package, publish symbols, create a GitHub release, create a tag, create a publish workflow, create secrets, or create/use a NuGet API key.

Publication requires later explicit source-of-truth approval. Do not run publish commands during this PR.

## Preconditions

- Source-of-truth separately approves publication.
- The repository default branch is clean and up to date.
- The package is rebuilt from clean `main` or `master` state, matching the repository default branch at that time.
- The exact package ID availability check is repeated immediately before publishing.
- The `.nupkg` and `.snupkg` artifacts are inspected before publishing.
- API keys and secrets are handled outside the repository and are never committed.
- No GitHub release or git tag is created unless separately approved.
- No publish workflow is created for this manual release path.

## Manual Release-Candidate Rebuild

From a clean checkout on the repository default branch:

```shell
dotnet restore IntervalTree.Net.sln
dotnet build IntervalTree.Net.sln --configuration Release --no-restore
dotnet test IntervalTree.Net.sln --configuration Release --no-build
dotnet pack src/IntervalTree.Net/IntervalTree.Net.csproj --configuration Release --no-build --output artifacts/package-publish
bash scripts/smoke-test-local-package.sh
```

If any command fails, stop. Do not publish.

## Immediate Package ID Recheck

Immediately before any separately approved publish action, run:

```shell
curl -fsS https://api.nuget.org/v3-flatcontainer/intervaltree.net/index.json
```

Interpretation:

- HTTP 404 can indicate no exact package ID exists at that flat-container endpoint at the time of the check.
- HTTP 200 means the exact package ID already exists and blocks publishing with `PackageId` `IntervalTree.Net`.
- Network or tool failure is inconclusive. Stop and do not guess.

This check is not a reservation.

## Artifact Inspection

Before publishing, inspect the generated artifacts:

```shell
unzip -l artifacts/package-publish/IntervalTree.Net.0.1.0-alpha.1.nupkg
unzip -p artifacts/package-publish/IntervalTree.Net.0.1.0-alpha.1.nupkg IntervalTree.Net.nuspec
unzip -l artifacts/package-publish/IntervalTree.Net.0.1.0-alpha.1.snupkg
```

Confirm:

- `.nupkg` package ID is `IntervalTree.Net`.
- Version is the intended approved version.
- Target framework is `net8.0`.
- README is included.
- MIT license expression is present.
- XML documentation is included.
- Repository metadata and SourceLink information are present.
- The `net8.0` dependency group has no unexpected dependencies.
- `.snupkg` is generated and contains `lib/net8.0/IntervalTree.Net.pdb`.

If the artifacts do not match expectations, stop. Do not publish.

## Guarded Manual Publish Example

Do not run this during this PR. This is only a guarded example for a later separately approved manual publication.

```shell
dotnet nuget push artifacts/package-publish/IntervalTree.Net.0.1.0-alpha.1.nupkg \
  --api-key "<NUGET_API_KEY_FROM_SECURE_LOCAL_SOURCE>" \
  --source "https://api.nuget.org/v3/index.json"

dotnet nuget push artifacts/package-publish/IntervalTree.Net.0.1.0-alpha.1.snupkg \
  --api-key "<NUGET_API_KEY_FROM_SECURE_LOCAL_SOURCE>" \
  --source "https://api.nuget.org/v3/index.json"
```

Use only a secure local secret source or manual secret entry. Do not commit API keys, `.env` files, shell history captures, logs containing secrets, or GitHub secrets as part of this repository.

## Post-Publish Verification

If publication is later separately approved and completed manually:

1. Verify the package page appears on NuGet.org for `IntervalTree.Net`.
2. Verify version `0.1.0-alpha.1` appears with the expected metadata, README, license, repository link, and target framework.
3. Verify symbol package acceptance/status through NuGet.org.
4. Create a new temporary external `net8.0` consumer project and install from NuGet.org, not from a local package source.
5. Run the same basic consumer behavior covered by `scripts/smoke-test-local-package.sh`.
6. Record the publication and verification result in source-of-truth before making any public or career-material claim.

## Recovery Expectations

Published NuGet package versions cannot be overwritten. A bad published version generally requires one or more of:

- Publishing a corrected new version.
- Unlisting the bad version.
- Deprecating the bad version with clear guidance.
- Updating documentation to point consumers to the corrected version.

Do not try to solve a bad publication by reusing the same version number.
