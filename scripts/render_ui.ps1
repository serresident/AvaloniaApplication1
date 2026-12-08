param(
    [string]$ViewName = "MainWindow"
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
dotnet build AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj -c Debug --nologo -nr:false
if ($LASTEXITCODE -ne 0) { throw "UIValidation build failed with exit code $LASTEXITCODE." }

dotnet run --project AvaloniaApplication1.UIValidation/AvaloniaApplication1.UIValidation.csproj --no-build -- $ViewName
if ($LASTEXITCODE -ne 0) { throw "UIValidation failed with exit code $LASTEXITCODE." }

Write-Host "[render_ui] Artifacts ready:" -ForegroundColor Green
Write-Host " - Screenshot: artifacts/ui_preview.png"
Write-Host " - Visual Tree: artifacts/ui_tree.json"
