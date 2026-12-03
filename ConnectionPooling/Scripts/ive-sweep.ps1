
$ErrorActionPreference = "Stop"

# ==================================================
# 1. PROJECT CONFIGURATION
# ==================================================

$Root = Split-Path $PSScriptRoot -Parent

$Project = Join-Path $Root "ConnectionPoolingDemo\ConnectionPoolingDemo.csproj"

$PublishDir = Join-Path $Root "publish"

$Dll = Join-Path $PublishDir "ConnectionPoolingDemo.dll"

$DashboardDir = Join-Path $Root "Dashboard"

$Out = Join-Path $DashboardDir "pool-size-sweep.tsv"

$ServerLog = Join-Path $Root "server.log"

# ==================================================
# 2. SWEEP CONFIGURATION
# ==================================================

$Sizes = @(
    1, 2, 4, 8, 16, 32, 64,
    128, 256, 512, 768, 1024,
    1536, 2000
)

$Duration = "8s"

$Workers = 2000

$Port = 8080

$HealthUrl = "http://localhost:$Port/healthz"

$TargetUrl = "http://localhost:$Port/pool"

# ==================================================
# 3. CHECK REQUIRED TOOLS
# ==================================================

foreach ($Tool in @("dotnet", "vegeta")) {

    if (-not (Get-Command $Tool -ErrorAction SilentlyContinue)) {

        throw "$Tool is not installed or not available in PATH."
    }
}

# ==================================================
# 4. BUILD APPLICATION
# ==================================================

Write-Host ""
Write-Host "========================================="
Write-Host "Building ASP.NET Core application"
Write-Host "========================================="

dotnet publish $Project `
    -c Release `
    -o $PublishDir

if ($LASTEXITCODE -ne 0) {
    throw "Application publish failed."
}

if (-not (Test-Path $Dll)) {
    throw "Published DLL not found: $Dll"
}

# ==================================================
# 5. INITIALIZE TSV
# ==================================================

if (-not (Test-Path $DashboardDir)) {
    New-Item -ItemType Directory -Path $DashboardDir | Out-Null
}

"pool_size`tthroughput_req_s`tp50_ms`tp95_ms`tp99_ms`tmax_ms" |
    Set-Content -Path $Out -Encoding utf8

# ==================================================
# 6. HELPER: WAIT FOR SERVER
# ==================================================

function Wait-ForServer {

    param(
        [int]$TimeoutSeconds = 30
    )

    $Start = Get-Date

    while (
        ((Get-Date) - $Start).TotalSeconds -lt $TimeoutSeconds
    ) {

        try {

            $Response = Invoke-WebRequest `
                -Uri $HealthUrl `
                -TimeoutSec 2

            if ($Response.StatusCode -eq 200) {
                return $true
            }

        }
        catch {

            Start-Sleep -Milliseconds 250
        }
    }

    return $false
}

# ==================================================
# 7. HELPER: EXTRACT LATENCY
# ==================================================

function Get-LatencyMs {

    param(
        $Latencies,
        [string]$Percentile
    )

    $Property = $Latencies.PSObject.Properties[
        $Percentile
    ]

    if ($null -eq $Property) {
        throw "Missing latency percentile: $Percentile"
    }

    return [math]::Round(
        ([double]$Property.Value / 1000000),
        2
    )
}

# ==================================================
# 8. RUN POOL SIZE SWEEP
# ==================================================

try {

    foreach ($Size in $Sizes) {

        Write-Host ""
        Write-Host "========================================="
        Write-Host "POOL SIZE: $Size"
        Write-Host "========================================="

        $Server = $null

        try {

            # --------------------------------------
            # Configure pool size
            # --------------------------------------

            $env:POOL_SIZE = "$Size"

            # --------------------------------------
            # Start API
            # --------------------------------------

            Write-Host "Starting API..."

            $Server = Start-Process `
                -FilePath "dotnet" `
                -ArgumentList "`"$Dll`"" `
                -WorkingDirectory $PublishDir `
                -RedirectStandardOutput $ServerLog `
                -RedirectStandardError "$ServerLog.err" `
                -PassThru `
                -WindowStyle Hidden

            # --------------------------------------
            # Wait for health endpoint
            # --------------------------------------

            if (-not (Wait-ForServer)) {

                throw "API failed to start for pool size $Size"
            }

            Write-Host "API started successfully."

            # --------------------------------------
            # Warmup
            # --------------------------------------

            Write-Host "Warming up..."

            $WarmupOutput = "GET $TargetUrl" |
                vegeta attack `
                    -duration=2s `
                    -rate=0 `
                    -max-workers=$Size

            $WarmupOutput | Out-Null

            if ($LASTEXITCODE -ne 0) {
                throw "Vegeta warmup failed."
            }

            # --------------------------------------
            # Performance measurement
            # --------------------------------------

            Write-Host "Running performance test..."

            $AttackOutput = "GET $TargetUrl" |
                vegeta attack `
                    -duration=$Duration `
                    -rate=0 `
                    -max-workers=$Workers

            if ($LASTEXITCODE -ne 0) {
                throw "Vegeta attack failed."
            }

            $ReportJson = $AttackOutput |
                vegeta report -type=json

            if ($LASTEXITCODE -ne 0) {
                throw "Vegeta report failed."
            }

            $Result = $ReportJson | ConvertFrom-Json

            # --------------------------------------
            # Extract metrics
            # --------------------------------------

            $Throughput = [math]::Floor(
                [double]$Result.throughput
            )

            $P50 = Get-LatencyMs `
                -Latencies $Result.latencies `
                -Percentile "50th"

            $P95 = Get-LatencyMs `
                -Latencies $Result.latencies `
                -Percentile "95th"

            $P99 = Get-LatencyMs `
                -Latencies $Result.latencies `
                -Percentile "99th"

            $Max = [math]::Round(
                ([double]$Result.latencies.max / 1000000),
                2
            )

            # --------------------------------------
            # Append result
            # --------------------------------------

            $Row = "$Size`t$Throughput`t$P50`t$P95`t$P99`t$Max"

            Add-Content -Path $Out -Value $Row

            # --------------------------------------
            # Display result
            # --------------------------------------

            Write-Host ""
            Write-Host "Pool Size  : $Size"
            Write-Host "Throughput : $Throughput req/s"
            Write-Host "P50        : $P50 ms"
            Write-Host "P95        : $P95 ms"
            Write-Host "P99        : $P99 ms"
            Write-Host "Max        : $Max ms"

        }
        finally {

            # --------------------------------------
            # Stop API
            # --------------------------------------

            if (
                $null -ne $Server -and
                -not $Server.HasExited
            ) {

                Write-Host "Stopping API..."

                Stop-Process `
                    -Id $Server.Id `
                    -Force `
                    -ErrorAction SilentlyContinue

                $Server.WaitForExit()
            }

            Start-Sleep -Seconds 2
        }
    }

}
finally {

    Remove-Item Env:POOL_SIZE -ErrorAction SilentlyContinue
}

# ==================================================
# 9. DISPLAY FINAL RESULTS
# ==================================================

Write-Host ""
Write-Host "========================================="
Write-Host "SWEEP COMPLETED"
Write-Host "========================================="

Write-Host ""
Write-Host "CSV FOR GOOGLE SHEETS"

Import-Csv `
    -Path $Out `
    -Delimiter "`t" |
    ConvertTo-Csv -NoTypeInformation

Write-Host ""
Write-Host "Final TSV: $Out"
