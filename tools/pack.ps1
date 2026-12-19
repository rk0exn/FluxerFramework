param(
    [string] $OutputDirectory = "artifacts/packages/FluxerSharp"
)

$ErrorActionPreference = 'Stop'
$repository = Split-Path -Parent $PSScriptRoot
$output = [System.IO.Path]::GetFullPath($OutputDirectory, $repository)
$solution = Join-Path $repository 'FluxerSharp.slnx'

dotnet build $solution --configuration Release --nologo
if ($LASTEXITCODE -ne 0) { throw 'Release build failed.' }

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
    dotnet pack (Join-Path $repository $project) --configuration Release --no-build --nologo --output $output
    if ($LASTEXITCODE -ne 0) { throw "Packaging failed: $project" }
}
