Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Stopping MicroCommerce Services" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$stopped = $false

$processes = @("Catalog.API", "Identity.API", "Basket.API", "Order.API", "ApiGateway")

foreach ($processName in $processes) {
    $processes = Get-Process -Name $processName -ErrorAction SilentlyContinue
    if ($processes) {
        Write-Host "Stopping $processName..." -ForegroundColor Yellow
        $processes | Stop-Process -Force
        Write-Host "$processName stopped." -ForegroundColor Green
        $stopped = $true
    } else {
        Write-Host "$processName was not running." -ForegroundColor Gray
    }
}

if (-not $stopped) {
    Write-Host ""
    Write-Host "No services were running." -ForegroundColor Gray
} else {
    Write-Host ""
    Write-Host "All services stopped." -ForegroundColor Green
}

Write-Host ""
Write-Host "Press any key to exit..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

