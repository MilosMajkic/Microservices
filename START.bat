@echo off
echo ========================================
echo Starting MicroCommerce Services
echo ========================================
echo.

echo Stopping existing services...
taskkill /F /IM Catalog.API.exe /T >nul 2>&1
taskkill /F /IM Identity.API.exe /T >nul 2>&1
taskkill /F /IM Basket.API.exe /T >nul 2>&1
taskkill /F /IM Order.API.exe /T >nul 2>&1
taskkill /F /IM ApiGateway.exe /T >nul 2>&1
timeout /t 2 /nobreak >nul

echo Starting Catalog Service...
start "Catalog.API" cmd /k "cd src\Services\Catalog.API && dotnet run"
timeout /t 3 /nobreak >nul

echo Starting Identity Service...
start "Identity.API" cmd /k "cd src\Services\Identity.API && dotnet run"
timeout /t 3 /nobreak >nul

echo Starting Basket Service...
start "Basket.API" cmd /k "cd src\Services\Basket.API && dotnet run"
timeout /t 3 /nobreak >nul

echo Starting Order Service...
start "Order.API" cmd /k "cd src\Services\Order.API && dotnet run"
timeout /t 3 /nobreak >nul

echo Starting API Gateway...
start "ApiGateway" cmd /k "cd src\Gateways\ApiGateway && dotnet run"
timeout /t 3 /nobreak >nul

echo.
echo ========================================
echo All services are starting...
echo ========================================
echo.
echo Waiting for services to start...
timeout /t 5 /nobreak >nul

echo Opening browser...
timeout /t 5 /nobreak >nul
start http://localhost:5000

echo.
echo ========================================
echo Services are running!
echo ========================================
echo.
echo API Gateway (Frontend): http://localhost:5000
echo Catalog Service:        http://localhost:5001
echo Basket Service:          http://localhost:5002
echo Identity Service:         http://localhost:5003
echo Order Service:            http://localhost:5004
echo.
echo Browsers have been opened automatically.
echo Press any key to exit this window...
echo (Services will continue running in separate windows)
pause >nul

