# Stdio-to-HTTP MCP proxy for the in-process ScadaDebugBridge.
param(
    [string]$EndpointUrl = "http://127.0.0.1:5110/mcp"
)

$ErrorActionPreference = "Stop"
$tokenPath = Join-Path ([System.IO.Path]::GetTempPath()) "scada_bridge.token"
$stdin = [System.Console]::In
$stdout = [System.Console]::Out

while ($true) {
    $line = $stdin.ReadLine()
    if ($line -eq $null) { break }
    if ([string]::IsNullOrWhiteSpace($line)) { continue }

    $requestId = $null
    try {
        $parsedRequest = $line | ConvertFrom-Json -ErrorAction Stop
        if ($parsedRequest.PSObject.Properties.Name -contains "id") {
            $requestId = $parsedRequest.id
        }
    }
    catch {
        # Forward malformed JSON unchanged so the server can return -32700.
    }

    try {
        $debugToken = [System.IO.File]::ReadAllText($tokenPath).Trim()
        $headers = @{ "X-Debug-Token" = $debugToken }
        $response = Invoke-WebRequest -UseBasicParsing -Uri $EndpointUrl -Method Post `
            -Body $line -ContentType "application/json" -Headers $headers -TimeoutSec 5

        # Notifications return HTTP 202 with no JSON-RPC response body.
        if (-not [string]::IsNullOrWhiteSpace($response.Content)) {
            $stdout.WriteLine($response.Content)
            $stdout.Flush()
        }
    }
    catch {
        $errorResponse = @{
            jsonrpc = "2.0"
            error = @{
                code = -32000
                message = "ScadaDebugBridge connection error: $($_.Exception.Message)"
            }
            id = $requestId
        } | ConvertTo-Json -Compress
        $stdout.WriteLine($errorResponse)
        $stdout.Flush()
    }
}
