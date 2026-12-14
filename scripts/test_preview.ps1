# Run after a successful render_ui.ps1 build. Uses the same artifact directory.
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
function Invoke-PreviewCheck([string[]]$Options) {
    $timer = [Diagnostics.Stopwatch]::StartNew()
    & "$PSScriptRoot/render_ui.ps1" PumpFaceplateView -NoBuild -Fast:($Options -contains 'fast') -Diff -Tree:($Options -contains 'tree') -Target $(if ($Options -contains 'crop') { 'TextBox' })
    Write-Host "$Options elapsed: $($timer.ElapsedMilliseconds) ms"
}
Invoke-PreviewCheck @('crop','fast','tree')
if (!(Test-Path artifacts/ui_tree.json) -or !(Select-String ' / TextBox ' artifacts/ui_summary.txt -Quiet)) { throw 'Crop failed' }
foreach ($name in 'MissingPreviewControl','Button') {
    $failed = $false
    try { & "$PSScriptRoot/render_ui.ps1" PumpFaceplateView -NoBuild -Fast -Target $name }
    catch { $failed = $true }
    if (!$failed -or (Test-Path artifacts/ui_preview.png)) { throw "Invalid target accepted or stale image: $name" }
}
Invoke-PreviewCheck @('fast')
if (Test-Path artifacts/ui_tree.json) { throw 'Unexpected tree' }
Invoke-PreviewCheck @('full')
if (!(Select-String 'Changed pixels: 0 /' artifacts/ui_summary.txt -Quiet)) { throw 'Fast/full mismatch' }
if (!(Test-Path artifacts/ui_diff.png) -or !(Test-Path artifacts/ui_tree.json)) { throw 'Missing artifacts' }
Write-Host 'Preview checks passed.'
