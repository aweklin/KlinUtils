#!/usr/bin/env bash
# Packs the template, creates projects from it, then builds and tests them.
# It uses the KlinUtils packages from this repository, so it also works before they are published.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
# The real path, because Razor does not find _Imports.razor through the symbolic link macOS uses for temporary folders.
work="$(cd "$(mktemp -d)" && pwd -P)"
trap 'rm -rf "$work"' EXIT

feed="$work/feed"
hive="$work/hive"

for project in src/KlinUtils.Common/KlinUtils.Common src/KlinUtils.Blazor/KlinUtils.Blazor templates/KlinBlazor.Templates; do
  dotnet pack "$root/$project.csproj" --configuration Release -p:GeneratePackageOnBuild=false --output "$feed" --nologo
done

# A separate package cache makes sure the packages come from the feed above, not from an earlier build.
export NUGET_PACKAGES="$work/packages"
cat > "$work/nuget.config" <<XML
<configuration>
  <packageSources>
    <clear />
    <add key="local" value="$feed" />
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="local"><package pattern="KlinUtils.*" /></packageSource>
    <packageSource key="nuget.org"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
XML

dotnet new install "$feed"/KlinBlazor.Templates.*.nupkg --debug:custom-hive "$hive"

create() {
  local name="$1"
  shift
  echo "== $name $*"
  dotnet new klinblazor --name "$name" --output "$work/$name" --no-restore --debug:custom-hive "$hive" "$@"
  if grep -rIlE 'KlinBlazor[-_]App|#if|#else|#endif|IncludeSamples' "$work/$name"; then
    echo "The files above still contain template markers." >&2
    exit 1
  fi
  dotnet test "$work/$name/$name.slnx" --nologo
}

create Contoso.Sales
create my-app --include-showcase false
create Blank.App --empty
