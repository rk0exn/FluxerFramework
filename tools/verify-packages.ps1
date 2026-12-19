#Requires -Version 7.2
<#
.SYNOPSIS
Validates the local unsigned FluxerFramework package set without loading its assemblies.
.EXAMPLE
./tools/verify-packages.ps1 -ExpectedVersion 1.0.2
#>
[CmdletBinding()]
param(
    [string] $PackageDirectory = 'artifacts/packages/FluxerFramework',
    [string] $ExpectedVersion
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repository = Split-Path -Parent $PSScriptRoot
$packageRoot = [System.IO.Path]::GetFullPath($PackageDirectory, $repository)
$iconSource = Join-Path $repository 'assets/branding/FluxerFramework.png'
$webSocketProject = [xml] (Get-Content -LiteralPath (Join-Path $repository 'src/FluxerFramework.WebSocket/FluxerFramework.WebSocket.csproj') -Raw)
$liveKitReferences = @($webSocketProject.SelectNodes('/Project/ItemGroup/PackageReference[@Include="Livekit.Rtc.Dotnet"]'))
if ($liveKitReferences.Count -ne 1 -or -not $liveKitReferences[0].GetAttribute('Version')) { throw 'The WebSocket project must declare one LiveKit dependency version.' }
$liveKitVersion = $liveKitReferences[0].GetAttribute('Version')

# These are the packages and direct project references shipped by pack.ps1.
$internalDependencies = [ordered] @{
    'FluxerFramework' = @('FluxerFramework.Core', 'FluxerFramework.Rest', 'FluxerFramework.WebSocket', 'FluxerFramework.Commands', 'FluxerFramework.Webhook', 'FluxerFramework.Interactions')
    'FluxerFramework.Commands' = @('FluxerFramework.Core')
    'FluxerFramework.Core' = @()
    'FluxerFramework.Dave' = @()
    'FluxerFramework.Interactions' = @('FluxerFramework.Core', 'FluxerFramework.Rest')
    'FluxerFramework.Interop' = @('FluxerFramework.Core', 'FluxerFramework.Rest', 'FluxerFramework.WebSocket', 'FluxerFramework.Commands', 'FluxerFramework.Interactions', 'FluxerFramework.Dave', 'FluxerFramework.Webhook')
    'FluxerFramework.Providers.WS4Net' = @('FluxerFramework.Core')
    'FluxerFramework.Rest' = @('FluxerFramework.Core')
    'FluxerFramework.Webhook' = @('FluxerFramework.Core', 'FluxerFramework.Rest')
    'FluxerFramework.WebSocket' = @('FluxerFramework.Core', 'FluxerFramework.Rest', 'FluxerFramework.Dave')
}
$interopDiscordDependencies = @('Discord.Net.Core', 'Discord.Net.Rest', 'Discord.Net.WebSocket', 'Discord.Net.Commands', 'Discord.Net.Interactions', 'Discord.Net.Dave', 'Discord.Net.Webhook')

function Assert-Valid([bool] $Condition, [string] $Message) {
    if (-not $Condition) { throw $Message }
}

$iconBytes = [System.IO.File]::ReadAllBytes($iconSource)
Assert-Valid ($iconBytes.Length -gt 32 -and $iconBytes.Length -le 1MB) 'The package icon must be a PNG of at most 1 MB.'
Assert-Valid ($iconBytes[0] -eq 137 -and [Text.Encoding]::ASCII.GetString($iconBytes, 1, 3) -ceq 'PNG') 'The package icon is not a PNG.'
$iconWidth = [System.Net.IPAddress]::NetworkToHostOrder([BitConverter]::ToInt32($iconBytes, 16))
$iconHeight = [System.Net.IPAddress]::NetworkToHostOrder([BitConverter]::ToInt32($iconBytes, 20))
Assert-Valid ($iconWidth -gt 0 -and $iconWidth -eq $iconHeight) 'The package icon must be square.'
$iconHash = [Convert]::ToHexString([System.Security.Cryptography.SHA256]::HashData($iconBytes))

function Read-Nuspec([System.IO.Compression.ZipArchiveEntry] $Entry) {
    $settings = [System.Xml.XmlReaderSettings]::new()
    $settings.DtdProcessing = [System.Xml.DtdProcessing]::Prohibit
    $settings.XmlResolver = $null
    $stream = $Entry.Open()
    try {
        $reader = [System.Xml.XmlReader]::Create($stream, $settings)
        try {
            $document = [System.Xml.XmlDocument]::new()
            $document.XmlResolver = $null
            $document.Load($reader)
            return ,$document
        }
        finally { $reader.Dispose() }
    }
    finally { $stream.Dispose() }
}

function Assert-UnsignedAssembly([System.IO.Compression.ZipArchiveEntry] $Entry, [string] $PackageId) {
    $source = $Entry.Open()
    $buffer = [System.IO.MemoryStream]::new()
    try {
        $source.CopyTo($buffer)
        $buffer.Position = 0
        $pe = [System.Reflection.PortableExecutable.PEReader]::new($buffer)
        try {
            Assert-Valid $pe.HasMetadata "$PackageId contains a non-managed library: $($Entry.FullName)"
            $metadata = [System.Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($pe)
            Assert-Valid $metadata.IsAssembly "$PackageId contains a managed module without an assembly definition."
            $definition = $metadata.GetAssemblyDefinition()
            $assemblyName = $metadata.GetString($definition.Name)
            Assert-Valid ($assemblyName -ceq $PackageId) "$PackageId contains the unexpected assembly $assemblyName."
            Assert-Valid (($definition.Flags -band [System.Reflection.AssemblyFlags]::PublicKey) -eq 0) "$assemblyName has the assembly PublicKey flag."
            Assert-Valid ($definition.PublicKey.IsNil -or $metadata.GetBlobBytes($definition.PublicKey).Length -eq 0) "$assemblyName has a public key."
            $corHeader = $pe.PEHeaders.CorHeader
            Assert-Valid ($null -ne $corHeader) "$assemblyName has no CLR header."
            Assert-Valid (($corHeader.Flags -band [System.Reflection.PortableExecutable.CorFlags]::StrongNameSigned) -eq 0) "$assemblyName is strong-name signed."
            Assert-Valid ($corHeader.StrongNameSignatureDirectory.Size -eq 0) "$assemblyName contains a strong-name signature directory."

            foreach ($handle in $metadata.AssemblyReferences) {
                $reference = $metadata.GetAssemblyReference($handle)
                $name = $metadata.GetString($reference.Name)
                Assert-Valid (-not ($name.StartsWith('Fluxer.Net', [StringComparison]::OrdinalIgnoreCase) -or $name.StartsWith('FluxerSharp', [StringComparison]::OrdinalIgnoreCase))) "$assemblyName references obsolete assembly $name."
                if ($name.StartsWith('Discord.Net', [StringComparison]::OrdinalIgnoreCase)) {
                    Assert-Valid ($PackageId -ceq 'FluxerFramework.Interop' -and $interopDiscordDependencies -ccontains $name) "$assemblyName unexpectedly references $name."
                }
            }
        }
        finally { $pe.Dispose() }
    }
    finally {
        $buffer.Dispose()
        $source.Dispose()
    }
}

$files = @(Get-ChildItem -LiteralPath $packageRoot -File -Filter '*.nupkg' | Sort-Object Name)
Assert-Valid ($files.Count -eq $internalDependencies.Count) "Expected $($internalDependencies.Count) .nupkg files in $packageRoot; found $($files.Count)."

$seenIds = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
$commonVersion = $ExpectedVersion
$assemblyCount = 0
$results = [System.Collections.Generic.List[object]]::new()

foreach ($file in $files) {
    $archive = [System.IO.Compression.ZipFile]::OpenRead($file.FullName)
    try {
        $entries = [System.Collections.Generic.Dictionary[string, System.IO.Compression.ZipArchiveEntry]]::new([StringComparer]::OrdinalIgnoreCase)
        foreach ($entry in $archive.Entries) {
            Assert-Valid ($entries.TryAdd($entry.FullName, $entry)) "$($file.Name) contains duplicate archive entry $($entry.FullName)."
            Assert-Valid (-not $entry.FullName.EndsWith('.signature.p7s', [StringComparison]::OrdinalIgnoreCase)) "$($file.Name) contains a NuGet signature."
            if ($entry.FullName -match '^(?:lib|ref)/([^/]+)/') {
                Assert-Valid ($Matches[1] -ceq 'net10.0') "$($file.Name) contains a library for $($Matches[1]); only net10.0 is allowed."
            }
        }

        $nuspecEntries = @($archive.Entries | Where-Object { $_.FullName -match '^[^/]+\.nuspec$' })
        Assert-Valid ($nuspecEntries.Count -eq 1) "$($file.Name) must contain exactly one root nuspec."
        $document = Read-Nuspec $nuspecEntries[0]
        $metadata = $document.SelectSingleNode('/*[local-name()="package"]/*[local-name()="metadata"]')
        Assert-Valid ($null -ne $metadata) "$($file.Name) has no package metadata."
        $idNode = $metadata.SelectSingleNode('*[local-name()="id"]')
        $versionNode = $metadata.SelectSingleNode('*[local-name()="version"]')
        Assert-Valid ($null -ne $idNode -and $null -ne $versionNode) "$($file.Name) has no package ID or version."
        $id = $idNode.InnerText
        $version = $versionNode.InnerText
        Assert-Valid ($internalDependencies.Contains($id)) "$($file.Name) has unexpected package ID $id."
        Assert-Valid ($seenIds.Add($id)) "Duplicate package ID $id."
        if ([string]::IsNullOrEmpty($commonVersion)) { $commonVersion = $version }
        Assert-Valid ($version -ceq $commonVersion) "$id has version $version; expected the common version $commonVersion."
        Assert-Valid ($file.Name -ceq "$id.$version.nupkg") "Package filename does not match its nuspec: $($file.Name)."
        Assert-Valid ($nuspecEntries[0].FullName -ceq "$id.nuspec") "$id has an unexpected nuspec filename."

        foreach ($required in @('NUGET_README.md', 'LICENSE', 'FluxerFramework.png')) {
            Assert-Valid ($entries.ContainsKey($required) -and $entries[$required].Length -gt 0) "$id is missing nonempty $required."
        }
        $icon = $metadata.SelectSingleNode('*[local-name()="icon"]')
        Assert-Valid ($null -ne $icon -and $icon.InnerText -ceq 'FluxerFramework.png') "$id does not declare the FluxerFramework package icon."
        $iconStream = $entries['FluxerFramework.png'].Open()
        try {
            $packedIconHash = [Convert]::ToHexString([System.Security.Cryptography.SHA256]::HashData($iconStream))
            Assert-Valid ($packedIconHash -ceq $iconHash) "$id contains a different package icon."
        }
        finally { $iconStream.Dispose() }
        $readme = $metadata.SelectSingleNode('*[local-name()="readme"]')
        Assert-Valid ($null -ne $readme -and $readme.InnerText -ceq 'NUGET_README.md') "$id does not declare NUGET_README.md as its package readme."
        $license = $metadata.SelectSingleNode('*[local-name()="license"]')
        Assert-Valid ($null -ne $license -and $license.GetAttribute('type') -ceq 'expression' -and $license.InnerText -ceq 'MIT') "$id does not declare the MIT license expression."

        $groups = @($metadata.SelectNodes('*[local-name()="dependencies"]/*[local-name()="group"]'))
        Assert-Valid ($groups.Count -eq 1 -and $groups[0].GetAttribute('targetFramework') -ceq 'net10.0') "$id must have one net10.0 dependency group."
        $ungrouped = @($metadata.SelectNodes('*[local-name()="dependencies"]/*[local-name()="dependency"]'))
        Assert-Valid ($ungrouped.Count -eq 0) "$id has dependencies outside its target framework group."
        $dependencies = @($groups[0].SelectNodes('*[local-name()="dependency"]'))
        $actualInternal = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
        $dependencyIds = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
        $actualDiscord = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
        $hasLiveKit = $false
        foreach ($dependency in $dependencies) {
            $dependencyId = $dependency.GetAttribute('id')
            $dependencyVersion = $dependency.GetAttribute('version')
            Assert-Valid ($dependencyIds.Add($dependencyId)) "$id has a duplicate dependency on $dependencyId."
            Assert-Valid (-not ($dependencyId.StartsWith('Fluxer.Net', [StringComparison]::OrdinalIgnoreCase) -or $dependencyId.StartsWith('FluxerSharp', [StringComparison]::OrdinalIgnoreCase))) "$id depends on obsolete $dependencyId."
            if ($dependencyId -ceq 'Livekit.Rtc.Dotnet') {
                Assert-Valid ($id -ceq 'FluxerFramework.WebSocket' -and ($dependencyVersion -ceq $liveKitVersion -or $dependencyVersion -ceq "[$liveKitVersion, )" -or $dependencyVersion -ceq "[$liveKitVersion]")) "$id has an unexpected LiveKit dependency version."
                $hasLiveKit = $true
            }
            if ($dependencyId.StartsWith('Discord.Net', [StringComparison]::OrdinalIgnoreCase)) {
                Assert-Valid ($id -ceq 'FluxerFramework.Interop' -and $interopDiscordDependencies -ccontains $dependencyId -and $dependencyVersion -ceq '[3.20.2]') "$id has an unexpected Discord.Net dependency or version: $dependencyId $dependencyVersion."
                [void] $actualDiscord.Add($dependencyId)
            }
            if ($dependencyId.StartsWith('FluxerFramework', [StringComparison]::OrdinalIgnoreCase)) {
                Assert-Valid ($internalDependencies.Contains($dependencyId)) "$id depends on unknown internal package $dependencyId."
                Assert-Valid ($dependencyVersion -ceq $commonVersion -or $dependencyVersion -ceq "[$commonVersion]" -or $dependencyVersion -ceq "[$commonVersion, )") "$id depends on $dependencyId $dependencyVersion instead of $commonVersion."
                [void] $actualInternal.Add($dependencyId)
            }
        }
        [string[]] $expectedDiscord = @()
        if ($id -ceq 'FluxerFramework.Interop') { $expectedDiscord = $interopDiscordDependencies }
        Assert-Valid ($actualDiscord.SetEquals($expectedDiscord)) "$id has an incorrect set of Discord.Net compatibility dependencies."
        Assert-Valid ($actualInternal.SetEquals([string[]] $internalDependencies[$id])) "$id has missing or unexpected internal package dependencies."
        Assert-Valid ($hasLiveKit -eq ($id -ceq 'FluxerFramework.WebSocket')) "$id has a missing or unexpected LiveKit dependency."

        $libraries = @($archive.Entries | Where-Object { $_.FullName.EndsWith('.dll', [StringComparison]::OrdinalIgnoreCase) })
        $expectedAssemblyCount = if ($id -ceq 'FluxerFramework') { 0 } else { 1 }
        Assert-Valid ($libraries.Count -eq $expectedAssemblyCount) "$id must contain $expectedAssemblyCount managed SDK assemblies; found $($libraries.Count)."
        foreach ($library in $libraries) {
            Assert-Valid ($library.FullName -ceq "lib/net10.0/$id.dll") "$id contains unexpected assembly path $($library.FullName)."
            Assert-UnsignedAssembly $library $id
            $assemblyCount++
        }
        if ($id -ceq 'FluxerFramework') {
            Assert-Valid ($entries.ContainsKey('lib/net10.0/_._')) 'The FluxerFramework metapackage is missing its net10.0 marker.'
        }
        $results.Add([pscustomobject] @{ Package = $file.Name; Version = $version; UnsignedAssemblies = $libraries.Count })
    }
    finally { $archive.Dispose() }
}

Assert-Valid ($seenIds.SetEquals([string[]] $internalDependencies.Keys)) 'The package set has missing or unexpected IDs.'
$results
Write-Host "Verified $($files.Count) unsigned packages, $assemblyCount unsigned assemblies, version $commonVersion in $packageRoot."
