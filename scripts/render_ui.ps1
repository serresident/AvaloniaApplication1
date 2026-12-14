param(
    [string]$ViewName = "MainWindow",
    [switch]$Fast,
    [string]$Target,
    [switch]$Diff,
    [switch]$Tree,
    [switch]$NoBuild
)

$ErrorActionPreference = "Stop"

# Minimal agent environments may not expose machine paths required by NuGet.
if ([string]::IsNullOrWhiteSpace($env:ProgramFiles)) {
    $env:ProgramFiles = [Environment]::GetEnvironmentVariable("ProgramFiles", "Machine")
    if ([string]::IsNullOrWhiteSpace($env:ProgramFiles)) { $env:ProgramFiles = "C:\Program Files" }
}
if ([string]::IsNullOrWhiteSpace($env:ProgramData)) {
    $env:ProgramData = [Environment]::GetEnvironmentVariable("ProgramData", "Machine")
    if ([string]::IsNullOrWhiteSpace($env:ProgramData)) { $env:ProgramData = "C:\ProgramData" }
}
$dotnetDir = "C:\Program Files\dotnet"
if ((Test-Path (Join-Path $dotnetDir "dotnet.exe")) -and ($env:PATH -notlike "*$dotnetDir*")) {
    $env:PATH = "$dotnetDir;$env:PATH"
}

Write-Host "[render_ui] Rendering view: $ViewName..." -ForegroundColor Cyan

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir = Split-Path -Parent $scriptDir

Set-Location $rootDir
$project = 'AvaloniaApplication1.UIValidation'
$renderArgs = @($ViewName)
if ($Fast) { $renderArgs += '--fast' }
if ($Target) { $renderArgs += "--target=$Target" }
if ($Diff) { $renderArgs += '--diff' }
if ($Tree) { $renderArgs += '--tree' }

foreach ($file in 'ui_preview.png','ui_tree.json','ui_summary.txt','ui_before.png','ui_diff.png') {
    $path = Join-Path 'artifacts' $file
    if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path -ErrorAction Stop }
}
if (!$NoBuild) {
    dotnet build "$project/$project.csproj" -c Debug --nologo -nr:false -p:BaseOutputPath=bin/preview/ -v:q
    if ($LASTEXITCODE -ne 0) { throw "UIValidation build failed with exit code $LASTEXITCODE." }
} else {
    Write-Host "[render_ui] Using existing Debug binaries. Source changes are not compiled."
}
dotnet "$project/bin/preview/Debug/net8.0/$project.dll" @renderArgs
if ($LASTEXITCODE -ne 0) { throw "UIValidation failed with exit code $LASTEXITCODE." }
if (!(Test-Path artifacts/ui_preview.png)) { throw "Missing preview." }
Write-Host "[render_ui] artifacts/ui_preview.png + artifacts/ui_summary.txt"
if (!$Fast -or $Tree) { Write-Host " - artifacts/ui_tree.json" }
