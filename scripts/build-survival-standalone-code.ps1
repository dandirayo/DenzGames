param([switch]$Apply)

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
$gameRoot = Join-Path $repoRoot 'games/Survival-Shooter'
$assets = Join-Path $gameRoot 'survivalshooter_fileproject/Assets'
$managed = Join-Path $gameRoot 'survivalshooter_fileproject_Data/Managed'
$installedAssembly = Join-Path $managed 'Assembly-CSharp.dll'
if (-not (Test-Path -LiteralPath $installedAssembly -PathType Leaf)) {
    throw 'The existing Survival Shooter standalone player is required.'
}

$sdkVersion = dotnet --version
if ($LASTEXITCODE -ne 0) { throw 'A .NET SDK is required.' }
$sdkList = dotnet --list-sdks
if ($LASTEXITCODE -ne 0) { throw 'Could not list installed .NET SDKs.' }
$sdkPattern = '^' + [regex]::Escape($sdkVersion) + ' \[(.+)\]$'
$sdk = $sdkList | Select-String -Pattern $sdkPattern | Select-Object -First 1
if (-not $sdk) { throw "Could not locate SDK $sdkVersion." }
$compiler = Join-Path $sdk.Matches[0].Groups[1].Value "$sdkVersion/Roslyn/bincore/csc.dll"

$outputDirectory = Join-Path $repoRoot 'artifacts/survival-shooter-hotfix'
New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null
$output = Join-Path $outputDirectory 'Assembly-CSharp.dll'
$sources = Get-ChildItem -LiteralPath $assets -Recurse -File -Filter '*.cs' |
    Where-Object { $_.FullName -notmatch '[/\\]Editor[/\\]' } |
    Sort-Object FullName | ForEach-Object FullName
$references = Get-ChildItem -LiteralPath $managed -File -Filter '*.dll' |
    Where-Object { $_.Name -notlike 'Assembly-CSharp*.dll' } |
    Sort-Object Name | ForEach-Object { '/reference:' + $_.FullName }

# Compile against the player that will load the assembly, including its Mono
# framework assemblies. Keep the assembly name referenced by the built scenes.
dotnet $compiler /nologo /noconfig /nostdlib+ /target:library /langversion:6 /optimize+ /deterministic+ `
    /define:DENZGAMES_SURVIVAL_STANDALONE ("/out:" + $output) @references @sources
if ($LASTEXITCODE -ne 0) { throw 'Survival Shooter managed build failed.' }
Write-Host "Compiled $output"

if ($Apply) {
    Copy-Item -LiteralPath $output -Destination $installedAssembly
    Write-Host "Updated $installedAssembly"
}
