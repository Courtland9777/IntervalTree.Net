# Release Candidate Review

This review records historical final local release-candidate evidence for the `0.1.0-alpha.1` prerelease package candidate before publication. It did not approve or perform NuGet publication by itself; publication was later completed through the approved Trusted Publishing workflow.

## Candidate

- Package ID: `IntervalTree.Net`
- Candidate version: `0.1.0-alpha.1`
- Target framework: `net8.0`
- Review date: 2026-07-11
- Package ID check timestamp: 2026-07-11T18:26:03Z

## Exact Package ID Check

Command:

```shell
curl -fsS https://api.nuget.org/v3-flatcontainer/intervaltree.net/index.json
```

Result: HTTP 404. With this flat-container endpoint, that can indicate no exact package ID exists there at the time of the check. This is not a reservation, and a final immediate recheck is required immediately before any later separately approved publish action.

## Validation Commands

The release-candidate dry run used temporary NuGet and .NET CLI cache paths:

```shell
NUGET_PACKAGES=/tmp/intervaltree-net-nuget-packages \
NUGET_HTTP_CACHE_PATH=/tmp/intervaltree-net-nuget-http-cache \
DOTNET_CLI_HOME=/tmp/intervaltree-net-dotnet-home \
dotnet restore IntervalTree.Net.sln
```

Result: passed.

```shell
NUGET_PACKAGES=/tmp/intervaltree-net-nuget-packages \
NUGET_HTTP_CACHE_PATH=/tmp/intervaltree-net-nuget-http-cache \
DOTNET_CLI_HOME=/tmp/intervaltree-net-dotnet-home \
dotnet build IntervalTree.Net.sln --configuration Release --no-restore
```

Result: passed with 0 warnings and 0 errors.

```shell
NUGET_PACKAGES=/tmp/intervaltree-net-nuget-packages \
NUGET_HTTP_CACHE_PATH=/tmp/intervaltree-net-nuget-http-cache \
DOTNET_CLI_HOME=/tmp/intervaltree-net-dotnet-home \
dotnet test IntervalTree.Net.sln --configuration Release --no-build
```

Result: passed, 23 tests passed.

```shell
NUGET_PACKAGES=/tmp/intervaltree-net-nuget-packages \
NUGET_HTTP_CACHE_PATH=/tmp/intervaltree-net-nuget-http-cache \
DOTNET_CLI_HOME=/tmp/intervaltree-net-dotnet-home \
dotnet pack src/IntervalTree.Net/IntervalTree.Net.csproj --configuration Release --no-build --output artifacts/package-pr3
```

Result: passed. Generated:

- `artifacts/package-pr3/IntervalTree.Net.0.1.0-alpha.1.nupkg`
- `artifacts/package-pr3/IntervalTree.Net.0.1.0-alpha.1.snupkg`

```shell
NUGET_PACKAGES=/tmp/intervaltree-net-nuget-packages \
NUGET_HTTP_CACHE_PATH=/tmp/intervaltree-net-nuget-http-cache \
DOTNET_CLI_HOME=/tmp/intervaltree-net-dotnet-home \
bash scripts/smoke-test-local-package.sh
```

Result: passed. A temporary external `net8.0` console consumer installed `IntervalTree.Net` version `0.1.0-alpha.1` from a local package source and exercised construction, adds, point query, overlap query, and count behavior.

## Package Artifact Inspection

Inspected package artifacts from `artifacts/package-pr3`.

`.nupkg` contents:

- `IntervalTree.Net.nuspec`
- `lib/net8.0/IntervalTree.Net.dll`
- `lib/net8.0/IntervalTree.Net.xml`
- `README.md`
- package metadata files

`.nupkg` metadata:

- Package ID: `IntervalTree.Net`
- Version: `0.1.0-alpha.1`
- Authors: `Courtland Hacker`
- License expression: `MIT`
- README: `README.md`
- Project URL: `https://github.com/Courtland9777/IntervalTree.Net`
- Repository metadata: `type="git"`, `url="https://github.com/Courtland9777/IntervalTree.Net"`, with a generated commit value
- Target framework dependency group: `net8.0`
- Dependencies: no package dependencies in the `net8.0` group

`.snupkg` contents:

- `IntervalTree.Net.nuspec`
- `lib/net8.0/IntervalTree.Net.pdb`
- package metadata files

SourceLink status: present. The PDB contains a SourceLink document map from the local source path to the matching GitHub raw-content commit URL pattern:

```text
https://raw.githubusercontent.com/Courtland9777/IntervalTree.Net/<commit>/*
```

Symbol package status: `.snupkg` generation passed and the symbol package contains `lib/net8.0/IntervalTree.Net.pdb`.

Local consumer smoke-test status: passed.

## Known Limitations

- The candidate is a prerelease package.
- The library is not production-proven.
- The library is not thread-safe.
- The repository does not make performance benchmark claims.
- The candidate does not claim a stable `1.0.0` API.
- This review did not create a GitHub release or git tag.
- This review did not approve additional NuGet versions, broad release automation, or API-key secret publication paths.

## Publication Follow-Up

After this review, source-of-truth approved a narrow GitHub Actions Trusted Publishing path using OIDC, and `IntervalTree.Net` `0.1.0-alpha.1` was published to NuGet. Post-publication verification confirmed NuGet flat-container/package availability and external `net8.0` consumer install validation.

This follow-up does not change the limits above: no stable version, GitHub release, git tag, additional NuGet version, production-proven claim, thread-safe claim, benchmarked high-performance claim, broad adoption/download claim, or enterprise/commercial-use claim is implied.
