#!/usr/bin/env bash
# Run after dotnet build Broiler.Native.slnx using the same configuration.
set -euo pipefail
configuration="${1:-Release}"
failed=0
for suite in Broiler.Native.Tests Broiler.Native.OpenGLES.Tests; do
  echo "=== $suite"
  dotnet run --project "src/tests/$suite/$suite.csproj" -c "$configuration" --no-build || failed=1
done
exit "$failed"
