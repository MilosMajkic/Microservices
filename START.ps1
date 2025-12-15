Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Starting MicroCommerce Services" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "Stopping existing services..." -ForegroundColor Yellow
Get-Process -Name "Catalog.API" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Get-Process -Name "Identity.API" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Get-Process -Name "Basket.API" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Get-Process -Name "Order.API" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Get-Process -Name "ApiGateway" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2

Write-Host "Starting Catalog Service..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\Services\Catalog.API'; dotnet run"
Start-Sleep -Seconds 3

Write-Host "Starting Identity Service..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\Services\Identity.API'; dotnet run"
Start-Sleep -Seconds 3

Write-Host "Starting Basket Service..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\Services\Basket.API'; dotnet run"
Start-Sleep -Seconds 3

Write-Host "Starting Order Service..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\Services\Order.API'; dotnet run"
Start-Sleep -Seconds 3

Write-Host "Starting API Gateway..." -ForegroundColor Yellow
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PSScriptRoot\src\Gateways\ApiGateway'; dotnet run"
Start-Sleep -Seconds 3

Write-Host ""
Write-Host "Waiting for services to start..." -ForegroundColor Yellow
Start-Sleep -Seconds 5

Write-Host "Opening browser..." -ForegroundColor Yellow
Start-Process "http://localhost:5000"

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "All services are running!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "API Gateway (Frontend): http://localhost:5000" -ForegroundColor Cyan
Write-Host "Catalog Service:       http://localhost:5001" -ForegroundColor Cyan
Write-Host "Basket Service:         http://localhost:5002" -ForegroundColor Cyan
Write-Host "Identity Service:       http://localhost:5003" -ForegroundColor Cyan
Write-Host "Order Service:          http://localhost:5004" -ForegroundColor Cyan
Write-Host ""
Write-Host "Browsers have been opened automatically." -ForegroundColor Green
Write-Host "Services are running in separate windows." -ForegroundColor Yellow
Write-Host "Close those windows to stop the services." -ForegroundColor Yellow
Write-Host ""
Write-Host "Press any key to exit..." -ForegroundColor Gray
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

