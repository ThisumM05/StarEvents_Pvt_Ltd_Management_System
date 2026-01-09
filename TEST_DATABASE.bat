@echo off
echo ================================================================
echo StarEvents Database Connection Test
echo ================================================================
echo.
echo Starting database connection test...
echo.

cd /d "%~dp0StarEvents Pvt Ltd"

dotnet run --project "StarEvents Pvt Ltd.csproj" --no-build Tests/DatabaseConnectionTest.cs

if errorlevel 1 (
    echo.
    echo ================================================================
    echo ERROR: Test failed to run
    echo ================================================================
    echo.
    echo Please make sure:
    echo 1. .NET 8 SDK is installed
    echo 2. Project has been built (press Ctrl+Shift+B in Visual Studio)
    echo 3. XAMPP MySQL is running
    echo.
    pause
    exit /b 1
)

pause
