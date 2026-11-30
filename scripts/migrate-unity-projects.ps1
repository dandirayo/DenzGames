[CmdletBinding()]
param(
    [ValidateSet('all', 'tower-defense', 'pong', 'endless-runner', 'angry-birds-game', 'survival-shooter')]
    [string]$Project = 'all',

    [string]$Unity2018LtsPath,
    [string]$Unity2019LtsPath,
    [string]$Unity2020LtsPath,
    [string]$Unity2021LtsPath,
    [string]$Unity2022LtsPath,

    [switch]$BuildFinal
)

$ErrorActionPreference = 'Stop'
$repositoryRoot = Split-Path -Parent $PSScriptRoot
$configurationPath = Join-Path $PSScriptRoot 'unity-migration.json'
$configuration = Get-Content -LiteralPath $configurationPath -Raw | ConvertFrom-Json

$dirtyFiles = & git -C $repositoryRoot status --porcelain
if ($LASTEXITCODE -ne 0) {
    throw 'Unable to read the Git working tree status.'
}
if ($dirtyFiles) {
    throw 'The working tree must be clean before migration. Commit or stash the current source-preparation changes first.'
}

$editorPaths = @{
    Unity2018LtsPath = $Unity2018LtsPath
    Unity2019LtsPath = $Unity2019LtsPath
    Unity2020LtsPath = $Unity2020LtsPath
    Unity2021LtsPath = $Unity2021LtsPath
    Unity2022LtsPath = $Unity2022LtsPath
}

$selectedProjects = @($configuration.projects | Where-Object {
    $Project -eq 'all' -or $_.id -eq $Project
})
if ($selectedProjects.Count -eq 0) {
    throw "No migration project matched '$Project'."
}

function Get-RequiredStages {
    param([Parameter(Mandatory)]$ProjectConfiguration)

    $startIndex = -1
    for ($index = 0; $index -lt $configuration.stages.Count; $index++) {
        if ($configuration.stages[$index].id -eq $ProjectConfiguration.startStage) {
            $startIndex = $index
            break
        }
    }
    if ($startIndex -lt 0) {
        throw "Unknown start stage '$($ProjectConfiguration.startStage)' for $($ProjectConfiguration.id)."
    }

    return @($configuration.stages[$startIndex..($configuration.stages.Count - 1)])
}

function Assert-EditorPath {
    param([Parameter(Mandatory)]$Stage)

    $editorPath = $editorPaths[$Stage.parameter]
    if ([string]::IsNullOrWhiteSpace($editorPath) -or -not (Test-Path -LiteralPath $editorPath -PathType Leaf)) {
        throw "Provide -$($Stage.parameter) with the full path to Unity.exe for stage $($Stage.id)."
    }
    return (Resolve-Path -LiteralPath $editorPath).Path
}

function Invoke-Unity {
    param(
        [Parameter(Mandatory)][string]$EditorPath,
        [Parameter(Mandatory)][string]$ProjectPath,
        [Parameter(Mandatory)][string]$Method,
        [Parameter(Mandatory)][string]$LogPath
    )

    $logDirectory = Split-Path -Parent $LogPath
    New-Item -ItemType Directory -Path $logDirectory -Force | Out-Null

    $arguments = @(
        '-batchmode',
        '-nographics',
        '-quit',
        '-accept-apiupdate',
        '-projectPath', $ProjectPath,
        '-executeMethod', $Method,
        '-logFile', $LogPath
    )

    & $EditorPath @arguments
    if ($LASTEXITCODE -ne 0) {
        throw "Unity failed with exit code $LASTEXITCODE. See $LogPath"
    }
}

function Assert-ProjectVersion {
    param(
        [Parameter(Mandatory)][string]$ProjectPath,
        [Parameter(Mandatory)]$Stage
    )

    $versionFile = Join-Path $ProjectPath 'ProjectSettings\ProjectVersion.txt'
    $versionLine = Get-Content -LiteralPath $versionFile | Where-Object { $_ -match '^m_EditorVersion:' } | Select-Object -First 1
    $actualVersion = ($versionLine -replace '^m_EditorVersion:\s*', '').Trim()
    if (-not $actualVersion.StartsWith($Stage.expectedVersionPrefix, [StringComparison]::Ordinal)) {
        throw "Expected Unity version '$($Stage.expectedVersionPrefix)*' after stage $($Stage.id), but found '$actualVersion'."
    }
}

foreach ($projectConfiguration in $selectedProjects) {
    $projectPath = Join-Path $repositoryRoot $projectConfiguration.path
    if (-not (Test-Path -LiteralPath $projectPath -PathType Container)) {
        throw "Unity project directory does not exist: $projectPath"
    }

    Write-Host "Migrating $($projectConfiguration.id)..."
    foreach ($stage in (Get-RequiredStages -ProjectConfiguration $projectConfiguration)) {
        $editorPath = Assert-EditorPath -Stage $stage
        $logPath = Join-Path $repositoryRoot "artifacts\unity-migration\$($projectConfiguration.id)\$($stage.id).log"
        Write-Host "  Unity $($stage.id)"
        Invoke-Unity -EditorPath $editorPath -ProjectPath $projectPath -Method 'DenzGames.Editor.DenzGamesMigrationValidator.ValidateProject' -LogPath $logPath
        Assert-ProjectVersion -ProjectPath $projectPath -Stage $stage
    }

    if ($BuildFinal) {
        $finalStage = $configuration.stages[-1]
        $editorPath = Assert-EditorPath -Stage $finalStage
        $buildOutput = Join-Path $repositoryRoot $projectConfiguration.buildOutput
        $previousBuildOutput = $env:DENZGAMES_BUILD_OUTPUT
        try {
            $env:DENZGAMES_BUILD_OUTPUT = $buildOutput
            $logPath = Join-Path $repositoryRoot "artifacts\unity-migration\$($projectConfiguration.id)\build.log"
            Invoke-Unity -EditorPath $editorPath -ProjectPath $projectPath -Method 'DenzGames.Editor.DenzGamesMigrationValidator.BuildWindows' -LogPath $logPath
        }
        finally {
            $env:DENZGAMES_BUILD_OUTPUT = $previousBuildOutput
        }
    }
}

Write-Host "Migration completed. Target: $($configuration.targetVersion) ($($configuration.targetRevision))."
