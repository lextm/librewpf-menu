#!/usr/bin/env bash
set -euo pipefail

repo_dir="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
dotnet_root="/Users/lextm/uno-tools/librewpf/.dotnet"

export DOTNET_ROOT="$dotnet_root"
export PATH="$DOTNET_ROOT:$PATH"

cd "$repo_dir"
exec "$DOTNET_ROOT/dotnet" run --project "$repo_dir/librewpf-menu.csproj" "$@"
