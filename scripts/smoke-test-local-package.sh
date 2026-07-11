#!/usr/bin/env bash
set -euo pipefail

script_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
repo_root="$(cd "$script_dir/.." && pwd)"

if [ "$(pwd)" != "$repo_root" ]; then
  echo "ERROR: run this script from the repository root: $repo_root" >&2
  exit 1
fi

project_file="src/IntervalTree.Net/IntervalTree.Net.csproj"
solution_file="IntervalTree.Net.sln"

if [ ! -f "$solution_file" ] || [ ! -f "$project_file" ]; then
  echo "ERROR: expected solution and project files were not found in $repo_root" >&2
  exit 1
fi

package_version="$(sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$project_file" | head -n 1)"
if [ -z "$package_version" ]; then
  echo "ERROR: could not read package version from $project_file" >&2
  exit 1
fi

: "${NUGET_PACKAGES:=/tmp/intervaltree-net-nuget-packages}"
: "${NUGET_HTTP_CACHE_PATH:=/tmp/intervaltree-net-nuget-http-cache}"
: "${DOTNET_CLI_HOME:=/tmp/intervaltree-net-dotnet-home}"
export NUGET_PACKAGES
export NUGET_HTTP_CACHE_PATH
export DOTNET_CLI_HOME

mkdir -p "$DOTNET_CLI_HOME"

package_source="$(mktemp -d /tmp/intervaltree-net-package-source.XXXXXX)"
consumer_dir="$(mktemp -d /tmp/intervaltree-net-consumer.XXXXXX)"
success=0

cleanup() {
  if [ "$success" -eq 1 ]; then
    rm -rf "$package_source" "$consumer_dir"
  else
    echo "Smoke test failed. Retained package source: $package_source" >&2
    echo "Smoke test failed. Retained consumer project: $consumer_dir" >&2
  fi
}
trap cleanup EXIT

echo "Packing IntervalTree.Net $package_version to $package_source"
dotnet pack "$project_file" --configuration Release --output "$package_source"

package_path="$package_source/IntervalTree.Net.$package_version.nupkg"
if [ ! -f "$package_path" ]; then
  echo "ERROR: expected package was not created: $package_path" >&2
  exit 1
fi

echo "Creating external consumer project in $consumer_dir"
dotnet new console --framework net8.0 --output "$consumer_dir" >/dev/null

dotnet add "$consumer_dir" package IntervalTree.Net \
  --version "$package_version" \
  --source "$package_source"

cat > "$consumer_dir/Program.cs" <<'CS'
using IntervalTree;

var tree = new IntervalTree<int, string>();

tree.Add(new Interval<int>(0, 10), "A");
tree.Add(new Interval<int>(5, 15), "B");
tree.Add(new Interval<int>(20, 30), "C");

var pointResults = tree.QueryPoint(7).OrderBy(value => value).ToArray();
var overlapResults = tree.QueryOverlap(new Interval<int>(8, 22)).OrderBy(value => value).ToArray();

if (tree.Count != 3)
{
    throw new InvalidOperationException($"Expected Count 3, got {tree.Count}.");
}

if (!pointResults.SequenceEqual(["A", "B"]))
{
    throw new InvalidOperationException($"Unexpected point query results: {string.Join(", ", pointResults)}");
}

if (!overlapResults.SequenceEqual(["A", "B", "C"]))
{
    throw new InvalidOperationException($"Unexpected overlap query results: {string.Join(", ", overlapResults)}");
}

Console.WriteLine("IntervalTree.Net local package consumer smoke test passed.");
CS

dotnet run --project "$consumer_dir" --configuration Release

success=1
