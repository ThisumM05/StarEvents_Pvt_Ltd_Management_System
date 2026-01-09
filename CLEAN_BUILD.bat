@echo off
echo ================================================================
echo StarEvents - Clean Build Script
echo ================================================================
echo.
echo This script will clean all build artifacts and rebuild the project.
echo.

cd /d "%~dp0StarEvents Pvt Ltd"

echo [1/5] Cleaning bin folder...
if exist "bin" (
    rmdir /s /q "bin"
    echo       bin folder deleted
) else (
    echo       bin folder not found
)

echo.
echo [2/5] Cleaning obj folder...
if exist "obj" (
    rmdir /s /q "obj"
    echo       obj folder deleted
) else (
    echo       obj folder not found
)

echo.
echo [3/5] Running dotnet clean...
dotnet clean
if errorlevel 1 (
    echo       Warning: dotnet clean had issues
) else (
    echo       dotnet clean completed
)

echo.
echo [4/5] Running dotnet build...
dotnet build
if errorlevel 1 (
    echo.
    echo ================================================================
    echo ERROR: Build failed!
    echo ================================================================
    echo.
    echo Please check the errors above and:
    echo 1. Make sure all files are saved
    echo 2. Close Visual Studio
    echo 3. Run this script again
    echo.
    pause
    exit /b 1
)

echo.
echo ================================================================
echo SUCCESS: Clean build completed!
echo ================================================================
echo.
echo Next steps:
echo 1. Open Visual Studio
echo 2. Press F5 to run the application
echo 3. Login as organizer: nimal@eventpro.lk / organizer123
echo 4. Click "My Events" - should work now!
echo.
pause
