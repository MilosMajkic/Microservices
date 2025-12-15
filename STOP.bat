@echo off
echo ========================================
echo Stopping MicroCommerce Services
echo ========================================
echo.

echo Stopping Catalog Service...
taskkill /F /IM Catalog.API.exe /T >nul 2>&1
if %errorlevel% == 0 (
    echo Catalog Service stopped.
) else (
    echo Catalog Service was not running.
)

echo Stopping Identity Service...
taskkill /F /IM Identity.API.exe /T >nul 2>&1
if %errorlevel% == 0 (
    echo Identity Service stopped.
) else (
    echo Identity Service was not running.
)

echo Stopping API Gateway...
taskkill /F /IM ApiGateway.exe /T >nul 2>&1
if %errorlevel% == 0 (
    echo API Gateway stopped.
) else (
    echo API Gateway was not running.
)

echo.
echo All services stopped.
pause

