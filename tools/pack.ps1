param(
    [string] $OutputDirectory = "artifacts/packages/FluxerFramework",
    # Produce the stable version (for example 1.0.0) instead of the "-dev" prerelease.
    [switch] $Release
)

$ErrorActionPreference = 'Stop'
$repository = Split-Path -Parent $PSScriptRoot
$output = [System.IO.Path]::GetFullPath($OutputDirectory, $repository)
$solution = Join-Path $repository 'FluxerFramework.slnx'

$versionArguments = @(if ($Release) { '-p:IsTagBuild=true' })

dotnet build $solution --configuration Release --nologo @versionArguments
if ($LASTEXITCODE -ne 0) { throw 'Release build failed.' }

# Remove packages from earlier runs so the output holds a single version.
if (Test-Path -LiteralPath $output) {
    Get-ChildItem -LiteralPath $output -File -Include '*.nupkg', '*.snupkg', 'SHA256SUMS.txt' -Recurse | Remove-Item
}

$projects = @(
    'src/FluxerFramework.Core/FluxerFramework.Core.csproj'
    'src/FluxerFramework.Rest/FluxerFramework.Rest.csproj'
    'tools/FluxerFramework.Dave/FluxerFramework.Dave.csproj'
    'src/FluxerFramework.WebSocket/FluxerFramework.WebSocket.csproj'
    'src/FluxerFramework.Commands/FluxerFramework.Commands.csproj'
    'src/FluxerFramework.Webhook/FluxerFramework.Webhook.csproj'
    'src/FluxerFramework.Interactions/FluxerFramework.Interactions.csproj'
    'src/FluxerFramework.Providers.WS4Net/FluxerFramework.Providers.WS4Net.csproj'
    'src/FluxerFramework.Interop/FluxerFramework.Interop.csproj'
    'src/FluxerFramework/FluxerFramework.csproj'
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
