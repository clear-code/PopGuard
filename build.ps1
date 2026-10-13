# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. If a copy of the MPL was not distributed with this
# file, You can obtain one at https://mozilla.org/MPL/2.0/.
#
# Copyright (c) 2026 ClearCode Inc.

# Publishes PopGuard as a self-contained Release (win-x64). The target PC needs no .NET runtime.
# Installer packaging (Inno Setup) lives in the private popguard-enterprise repository, which
# consumes this project as a submodule; this script only produces the publish output.
#
#   pwsh -File build.ps1

[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root 'PopGuard\PopGuard.csproj'

Write-Host '== 発行 (self-contained Release win-x64) =='
dotnet publish $project -p:PublishProfile=win-x64-selfcontained
if ($LASTEXITCODE -ne 0) { throw "dotnet publish に失敗しました ($LASTEXITCODE)" }

$publishDir = Join-Path $root 'PopGuard\bin\Release\net9.0-windows10.0.22621.0\win-x64\publish'
Write-Host "発行先: $publishDir"
