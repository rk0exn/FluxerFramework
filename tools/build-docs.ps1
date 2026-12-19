param([string] $OutputDirectory = 'artifacts/docs-site-release')

$ErrorActionPreference = 'Stop'
$repository = Split-Path -Parent $PSScriptRoot
$docs = Join-Path $repository 'docs'
$configuration = Get-Content (Join-Path $docs 'docfx.json') -Raw | ConvertFrom-Json -AsHashtable
foreach ($metadata in $configuration.metadata) {
    # DocFX resolves XML <code source> includes against this directory.
    # Resolve it here so the configuration works from any checkout location.
    $metadata.codeSourceBasePath = $repository
}
$resolvedConfig = Join-Path $docs '.docfx-build.json'
$configuration | ConvertTo-Json -Depth 30 | Set-Content -LiteralPath $resolvedConfig -Encoding utf8
$docfx = Join-Path $repository 'artifacts/tools/docfx/docfx.exe'
if (-not (Test-Path -LiteralPath $docfx)) {
    dotnet tool install docfx --version 2.81.0 --tool-path (Join-Path $repository 'artifacts/tools/docfx')
    if ($LASTEXITCODE -ne 0) { throw 'DocFX installation failed.' }
}
$output = [IO.Path]::GetFullPath($OutputDirectory, $repository)
Push-Location $repository
try {
    & $docfx $resolvedConfig --disableGitFeatures --warningsAsErrors --output $output
    if ($LASTEXITCODE -ne 0) { throw 'Documentation build failed.' }
}
finally { Pop-Location }
