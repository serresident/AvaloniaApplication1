# Reproducible MCP harness setup for AvaloniaApplication1.
param(
    [switch]$InstallNet10 = $false
)

$ErrorActionPreference = "Stop"
$projectRoot = Split-Path -Parent $PSScriptRoot

# Minimal agent environments may not expose machine variables required by NuGet.
if ([string]::IsNullOrWhiteSpace($env:ProgramFiles)) {
    $env:ProgramFiles = [Environment]::GetEnvironmentVariable("ProgramFiles", "Machine")
    if ([string]::IsNullOrWhiteSpace($env:ProgramFiles)) { $env:ProgramFiles = "C:\Program Files" }
}
if ([string]::IsNullOrWhiteSpace($env:ProgramData)) {
    $env:ProgramData = [Environment]::GetEnvironmentVariable("ProgramData", "Machine")
    if ([string]::IsNullOrWhiteSpace($env:ProgramData)) { $env:ProgramData = "C:\ProgramData" }
}

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host " [MCP Harness] Restoring and validating project servers... " -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

Push-Location $projectRoot
try {
    Write-Host "`n[1/3] Restoring local .NET tools..." -ForegroundColor Yellow
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet tool restore failed with exit code $LASTEXITCODE. The MCP harness is not ready."
    }
    Write-Host "[OK] Local .NET tools restored." -ForegroundColor Green

    Write-Host "`n[2/3] Checking .NET 10 Runtime for diagnostics tools..." -ForegroundColor Yellow
    $net10 = dotnet --list-runtimes | Select-String "Microsoft.NETCore.App 10\."
    if (-not $net10 -and $InstallNet10) {
        Write-Host "Installing Microsoft.DotNet.Runtime.10 through winget..." -ForegroundColor Yellow
        winget install Microsoft.DotNet.Runtime.10 --silent --accept-package-agreements --accept-source-agreements
        if ($LASTEXITCODE -ne 0) { throw ".NET 10 Runtime installation failed with exit code $LASTEXITCODE." }
        $net10 = dotnet --list-runtimes | Select-String "Microsoft.NETCore.App 10\."
    }
    if (-not $net10) {
        throw ".NET 10 Runtime is required for dotnet-dump/dotnet-gcdump and SharpLens. Install it or rerun with -InstallNet10."
    }
    $net10Lines = @($net10 | ForEach-Object { $_.Line })
    Write-Host ("[OK] .NET 10 Runtime found:`n" + ($net10Lines -join "`n")) -ForegroundColor Green

    Write-Host "`n[3/3] Validating portable MCP configurations..." -ForegroundColor Yellow
    foreach ($configPath in @(".vscode/mcp.json", ".cursor/mcp.json")) {
        if (-not (Test-Path $configPath)) { throw "Configuration file not found: $configPath" }
        $null = Get-Content -Raw -LiteralPath $configPath | ConvertFrom-Json
        Write-Host "[OK] Valid JSON configuration: $configPath" -ForegroundColor Green
    }

    Write-Host "`n=== MCP harness is ready ===" -ForegroundColor Cyan
    Write-Host "  1. avalonia-docs              - Avalonia documentation (HTTP)." -ForegroundColor White
    Write-Host "  2. dotnet tool run binlog-mcp - MSBuild and XAMLIL analysis." -ForegroundColor White
    Write-Host "  3. dotnet tool run sharplens  - C# semantic analysis." -ForegroundColor White
    Write-Host "  4. dotnet tool run ilspycmd   - Assembly decompilation." -ForegroundColor White
    Write-Host "  5. scripts/diag_memory.ps1    - Memory diagnostics." -ForegroundColor White
    Write-Host "  6. scripts/scada_mcp.ps1      - SCADA debug bridge stdio proxy." -ForegroundColor White
    Write-Host "  7. XamlMcp (in-process)       - `$env:XAML_MCP=1; dotnet run -c Debug`." -ForegroundColor Green
}
finally {
    Pop-Location
}
