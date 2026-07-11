#!/usr/bin/env bash
set -euo pipefail

if [ "$#" -ne 1 ]; then
  echo "ERROR: usage: $0 <package-artifact-directory>" >&2
  exit 1
fi

package_dir="$1"
package_id="IntervalTree.Net"
package_version="0.1.0-alpha.1"
nupkg="$package_dir/$package_id.$package_version.nupkg"
snupkg="$package_dir/$package_id.$package_version.snupkg"

require_file() {
  local path="$1"

  if [ ! -f "$path" ]; then
    echo "ERROR: expected file not found: $path" >&2
    exit 1
  fi
}

require_zip_entry() {
  local archive="$1"
  local entry="$2"

  if ! unzip -l "$archive" "$entry" >/dev/null; then
    echo "ERROR: expected $entry in $archive" >&2
    exit 1
  fi
}

require_nuspec_text() {
  local pattern="$1"
  local description="$2"

  if ! grep -Eq "$pattern" "$nuspec_file"; then
    echo "ERROR: nuspec is missing $description" >&2
    exit 1
  fi
}

require_file "$nupkg"
require_file "$snupkg"

tmp_dir="$(mktemp -d /tmp/intervaltree-net-package-inspect.XXXXXX)"
cleanup() {
  rm -rf "$tmp_dir"
}
trap cleanup EXIT

nuspec_file="$tmp_dir/$package_id.nuspec"
unzip -p "$nupkg" "$package_id.nuspec" > "$nuspec_file"

require_nuspec_text "<id>$package_id</id>" "package ID $package_id"
require_nuspec_text "<version>$package_version</version>" "package version $package_version"
require_nuspec_text "<license type=\"expression\">MIT</license>" "MIT license expression"
require_nuspec_text "<repository type=\"git\" url=\"https://github.com/Courtland9777/IntervalTree.Net\"" "repository metadata"

if grep -Eq '<group targetFramework="net8\.0">[[:space:]]*<dependency ' "$nuspec_file"; then
  echo "ERROR: net8.0 dependency group has unexpected dependencies" >&2
  exit 1
fi

require_zip_entry "$nupkg" "README.md"
require_zip_entry "$nupkg" "lib/net8.0/IntervalTree.Net.xml"
require_zip_entry "$snupkg" "lib/net8.0/IntervalTree.Net.pdb"

echo "Package artifact inspection passed for $package_id $package_version."
