param(
    [Parameter(Mandatory=$true)][string]$RiderHome,
    [string]$DotNet = 'dotnet'
)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    if (!(Test-Path -LiteralPath "$RiderHome/lib/ReSharperHost/JetBrains.ReSharper.Psi.CSharp.dll")) { throw 'RiderHome must point to a Rider installation.' }
    & $DotNet build src/ConstructorArgumentNames.csproj -c Release "-p:RiderHome=$RiderHome" -v:minimal
    if ($LASTEXITCODE) { throw 'Build failed' }
    & $DotNet run --project tests/Tests.csproj -c Release
    if ($LASTEXITCODE) { throw 'Checks failed' }
    $stage = Join-Path $PSScriptRoot 'artifacts/package/ConstructorArgumentNames'
    New-Item -ItemType Directory -Force "$stage/dotnet", "$stage/META-INF", 'dist' | Out-Null
    Copy-Item src/bin/Release/net8.0/ConstructorArgumentNames.dll "$stage/dotnet/" -Force
    Copy-Item plugin/META-INF/plugin.xml "$stage/META-INF/" -Force
    $zip = Join-Path $PSScriptRoot 'dist/ConstructorArgumentNames-0.1.0.zip'
    Compress-Archive -Path $stage -DestinationPath $zip -Force
    $archive = [System.IO.Compression.ZipFile]::OpenRead($zip)
    try {
        foreach ($entry in @('ConstructorArgumentNames/dotnet/ConstructorArgumentNames.dll','ConstructorArgumentNames/META-INF/plugin.xml')) {
            if (!($archive.Entries | Where-Object { $_.FullName.Replace('\','/') -eq $entry -and $_.Length -gt 0 })) { throw "Missing ZIP entry: $entry" }
        }
        if ($archive.Entries.Count -ne 2) { throw 'Unexpected files in ZIP' }
    } finally { $archive.Dispose() }
    Get-FileHash $zip -Algorithm SHA256
} finally { Pop-Location }
