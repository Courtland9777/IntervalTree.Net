# IntervalTree.Net

## Overview

**IntervalTree.Net** is a small, focused library for .NET 8 that implements an interval tree data structure.  It is designed for back‑end services that need to efficiently answer questions such as “which items overlap this range?” or “what is active right now?”  The library exposes a minimal, predictable API, has no framework dependencies and is geared toward high performance and clarity.  Typical use cases include scheduling conflict detection, evaluating active feature flags or promotions, and applying rules over numeric or temporal ranges.

## Why Interval Trees Matter in Back‑End Systems

Naïve range queries require scanning every interval, which is \(O(n)\) time per query.  An interval tree organizes intervals so that overlap and point‑in‑interval queries can be answered in logarithmic time with output‑sensitive cost.  According to widely cited descriptions of interval trees, a properly implemented augmented tree can answer queries in \(O(\log n + m)\) time and can be built in \(O(n\log n)\) time while using \(O(n)\) space【400942478708238†L146-L161】.  Insertions and deletions each take \(O(\log n)\) time【400942478708238†L418-L425】.  This makes interval trees suitable for workloads where thousands or millions of intervals must be queried frequently.

## Installation

IntervalTree.Net is published as a NuGet package.  To install it in your project, run:

```shell
dotnet add package IntervalTree.Net --version 0.1.0
```

The library targets **net8.0** and uses modern C# features.  No additional dependencies are required.

## Quick Start

Here’s a small example that demonstrates constructing a tree, adding intervals and performing both point and overlap queries:

```csharp
using IntervalTree;

// Create a tree with DateTime as the point type and string as the value type
var tree = new IntervalTree<DateTime, string>();

// Add some half‑open intervals [start, end) associated with values
tree.Add(new Interval<DateTime>(
    new DateTime(2026, 1, 1, 9, 0, 0),
    new DateTime(2026, 1, 1, 10, 0, 0)),
    "Morning meeting");

tree.Add(new Interval<DateTime>(
    new DateTime(2026, 1, 1, 9, 30, 0),
    new DateTime(2026, 1, 1, 11, 0, 0)),
    "Stand‑up call");

tree.Add(new Interval<DateTime>(
    new DateTime(2026, 1, 1, 11, 0, 0),
    new DateTime(2026, 1, 1, 12, 0, 0)),
    "Code review");

// Query what is active at 9:45
var activeAt945 = tree.QueryPoint(new DateTime(2026, 1, 1, 9, 45, 0));
// activeAt945 contains "Morning meeting" and "Stand‑up call"

// Check which meetings overlap a proposed slot [10:00, 11:00)
var overlaps = tree.QueryOverlap(new Interval<DateTime>(
    new DateTime(2026, 1, 1, 10, 0, 0),
    new DateTime(2026, 1, 1, 11, 0, 0)));
// overlaps contains "Stand‑up call"
```

For more examples, see **docs/Examples.md**.

## Interval Semantics

Intervals in this library are **half‑open**, written as \([\text{Start},\;\text{End})\).  A half‑open interval includes the start but excludes the end.  Empty intervals where `Start == End` are permitted and represent no coverage; invalid intervals where `End < Start` throw.  This convention is widely used in computer science because it represents empty ranges naturally and the length of a sub‑range equals the difference between its bounds【645703857175218†L168-L179】.  Half‑open ranges also avoid off‑by‑one errors and compose cleanly—adjacent intervals share a boundary without overlapping.

When querying a point `p`, a value is returned when `Start <= p` and `p < End`.  When querying an overlap, two intervals `a` and `b` overlap when `a.Start < b.End` and `b.Start < a.End`【400942478708238†L428-L437】.

## Complexity Overview

IntervalTree.Net uses an augmented self‑balancing binary search tree internally.  Nodes are ordered by their interval’s start and store the maximum end value of all intervals in their subtree.  This extra annotation allows the tree to prune branches when searching for overlaps【400942478708238†L418-L437】.  Query operations run in \(O(\log n + m)\) time, where `m` is the number of reported intervals【400942478708238†L146-L161】.  Insertions and deletions both take \(O(\log n)\) time because the tree remains balanced【400942478708238†L418-L425】.  Memory usage is linear in the number of stored interval–value pairs.

## Thread Safety

This library is **not thread‑safe**.  Concurrent modifications or queries from multiple threads can corrupt the internal tree.  If you need to access an interval tree from multiple threads, wrap access in appropriate synchronization primitives such as locks.

## Further Documentation

- **docs/Design.md** – Detailed design rationale, data structure choices, node layout and complexity analysis.
- **docs/API.md** – Full reference documentation for all public types and methods.
- **docs/Examples.md** – End‑to‑end examples illustrating typical use cases.
- **docs/Status.md** – Status tracking for planning, implementation and release.
- **CONTRIBUTING.md** – Contribution guidelines and local development instructions.

## Manual Setup and Release Steps

The following steps describe how to prepare and publish this library as an open‑source project.  They assume you have a GitHub account and the .NET 8 SDK installed.

### 1. Create a GitHub Repository

1. Sign in to GitHub and click the **New** repository button (\+/New or from your profile).  Give the repository the name **IntervalTree.Net** and choose *public* or *private* visibility as desired.
2. Initialize the repository without a README (this project already includes one) and without any license files.  Commit the files from this project into the repository.

### 2. Enable GitHub Actions

GitHub Actions is enabled by default on new repositories【724280511512196†L178-L190】.  You do not need to enable it explicitly.  To customize permissions, navigate to **Settings** → **Actions** → **General** in your repository and choose the appropriate permissions level【724280511512196†L206-L217】.

### 3. Configure Branch Protection (Recommended)

Branch protection rules ensure that changes pass tests before being merged.  To create a rule:

1. In your repository on GitHub, click **Settings**.
2. In the **Code and automation** section of the sidebar, click **Branches**.
3. Under **Branch protection rules**, click **Add rule**.
4. In **Branch name pattern**, enter `main` (or whichever branch you want to protect)【321709420308130†L237-L249】.
5. Select **Require pull request before merging** and **Require status checks to pass before merging**.  Optionally set the number of required approving reviews【321709420308130†L268-L299】.
6. Click **Create** to save the rule.

### 4. Install and Run a Coding Agent

This project is intended to be implemented by an automated coding agent.  You said you will be using **Codex from the UI**, so the workflow below is written for that.

1. **Open the repository in GitHub (recommended).**
   - Create the repo (Step 1 above) and push this documentation.
   - Keeping the docs in the repo makes it easy for Codex to reference them consistently.

2. **Start Codex in the UI and point it at the repo.**
   - In the ChatGPT/Codex UI, open the project’s repository context (for example, by selecting the repo from your connected projects/integrations if available).
   - If you cannot connect the repo directly from the UI, upload the project zip (see below) into the Codex session so it can read the Markdown files.

3. **Give Codex the authoritative instructions.**
   - Paste the contents of **AGENTS.md** into the Codex prompt (or attach AGENTS.md) and instruct it to follow the multi‑agent workflow exactly.
   - Emphasize that **docs/API.md** is authoritative for the public API, and **docs/Design.md** is authoritative for internal design constraints.

4. **Run Codex in stages (Planner → Implementer → Reviewer → Docs/Release).**
   - Start with the Planner agent outputs (task plan + file structure).
   - Then run the Implementer, then Reviewer, then Docs/Release, as defined in AGENTS.md.

5. **Keep the session anchored to this repo revision.**
   - If you re‑run Codex later, re‑attach or re‑link the repo so it uses the same documentation as its source of truth.

### 5. Create a NuGet API Key

To publish packages to nuget.org you need an API key.  The official NuGet documentation provides the following steps【252906046698311†L324-L339】:

1. Sign into your [nuget.org](https://www.nuget.org) account or create one.
2. In the upper‑right corner, select your user name and choose **API Keys**.
3. Click **Create**, give the key a name, select the **Push** scope and enter `*` for the glob pattern【252906046698311†L324-L337】.
4. Click **Create** and then **Copy** the generated key【252906046698311†L337-L339】.  **Keep this key secret**, as it allows anyone to publish packages on your behalf【252906046698311†L343-L349】.

### 6. Add Secrets to GitHub

Store the NuGet API key in your repository’s secrets so GitHub Actions can use it during publishing.  To add a repository secret【555881647260019†L300-L328】:

1. In your repository, click **Settings**.
2. In the **Security** section of the sidebar, select **Secrets and variables**, then click **Actions**【555881647260019†L300-L315】.
3. Click the **Secrets** tab【555881647260019†L316-L319】 and then **New repository secret**【555881647260019†L321-L322】.
4. In **Name**, enter `NUGET_API_KEY` and paste your API key into **Secret**【555881647260019†L323-L327】.
5. Click **Add secret**.

### 7. Publish a Release

After the implementer and reviewer agents have produced source code and tests and all checks pass, create a tagged release on GitHub:

1. Navigate to the **Releases** tab and click **Draft a new release**.
2. Set the tag version (e.g. `v0.1.0`) and choose the target branch (`main`).  Provide release notes summarizing changes.
3. Create the release.  A GitHub Actions workflow (to be added by a future agent) should build the library, pack it as a `.nupkg` and publish it to NuGet using the `NUGET_API_KEY` secret.

### 8. Rotating the NuGet API Key

If your API key is ever exposed, revoke it from your nuget.org account and generate a new one【252906046698311†L343-L349】.  Update the `NUGET_API_KEY` secret with the new value.
