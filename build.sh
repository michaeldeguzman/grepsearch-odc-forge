#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet test -c Release --filter "Category!=Perf"
rm -rf publish AgentFileNavigator.zip
dotnet publish src/OdcAgentFileNavigator/OdcAgentFileNavigator.csproj -c Release --no-self-contained -o publish
(cd publish && zip -r ../AgentFileNavigator.zip . -x "*.DS_Store")
echo "Built $(pwd)/AgentFileNavigator.zip ($(wc -c < AgentFileNavigator.zip | tr -d ' ') bytes)"
unzip -l AgentFileNavigator.zip
