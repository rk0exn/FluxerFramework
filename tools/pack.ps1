param(
    [string] $OutputDirectory = "artifacts/packages/FluxerSharp",
    # Produce the stable version (for example 1.0.0) instead of the "-dev" prerelease.
    [switch] $Release
)

$ErrorActionPreference = 'Stop'
$repository = Split-Path -Parent $PSScriptRoot
$output = [System.IO.Path]::GetFullPath($OutputDirectory, $repository)
$solution = Join-Path $repository 'FluxerSharp.slnx'

$versionArguments = @(if ($Release) { '-p:IsTagBuild=true' })

dotnet build $solution --configuration Release --nologo @versionArguments
if ($LASTEXITCODE -ne 0) { throw 'Release build failed.' }

# Remove packages from earlier runs so the output holds a single version.
if (Test-Path -LiteralPath $output) {
    Get-ChildItem -LiteralPath $output -File -Include '*.nupkg', '*.snupkg', 'SHA256SUMS.txt' -Recurse | Remove-Item
}

$projects = @(
    'src/FluxerSharp.Core/FluxerSharp.Core.csproj'
    'src/FluxerSharp.Rest/FluxerSharp.Rest.csproj'
    'tools/FluxerSharp.Dave/FluxerSharp.Dave.csproj'
    'src/FluxerSharp.WebSocket/FluxerSharp.WebSocket.csproj'
    'src/FluxerSharp.Commands/FluxerSharp.Commands.csproj'
    'src/FluxerSharp.Webhook/FluxerSharp.Webhook.csproj'
    'src/FluxerSharp.Interactions/FluxerSharp.Interactions.csproj'
    'src/FluxerSharp.Providers.WS4Net/FluxerSharp.Providers.WS4Net.csproj'
    'src/FluxerSharp.Interop/FluxerSharp.Interop.csproj'
    'src/FluxerSharp/FluxerSharp.csproj'
)
foreach ($project in $projects) {
    dotnet pack (Join-Path $repository $project) --configuration Release --no-build --nologo --output $output @versionArguments
    if ($LASTEXITCODE -ne 0) { throw "Packaging failed: $project" }
}

# Checksums in the sha256sum format, for publishing alongside the packages.
$checksums = Get-ChildItem -LiteralPath $output -File | Where-Object Extension -in '.nupkg', '.snupkg' | Sort-Object Name | ForEach-Object {
    '{0}  {1}' -f (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant(), $_.Name
}
[System.IO.File]::WriteAllLines((Join-Path $output 'SHA256SUMS.txt'), [string[]] $checksums)
