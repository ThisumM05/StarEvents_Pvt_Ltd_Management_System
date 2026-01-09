@echo off
echo ================================================================
echo StarEvents - Workspace Cleanup Script
echo ================================================================
echo.
echo This script will remove unnecessary files and folders from your workspace.
echo.
echo Files to be deleted:
echo - All documentation .md files (except README.md)
echo - Test batch files
echo - Temporary build artifacts
echo - KMSpico temp file references
echo.

set /p confirm="Do you want to proceed? (Y/N): "
if /i not "%confirm%"=="Y" (
    echo Cleanup cancelled.
    pause
    exit /b 0
)

cd /d "%~dp0"

echo.
echo [1/8] Removing documentation files...
if exist "ALL_FIXES_APPLIED.md" del /q "ALL_FIXES_APPLIED.md"
if exist "CLEAN_BUILD_FIX.md" del /q "CLEAN_BUILD_FIX.md"
if exist "COMPLETE_FIX_GUIDE.md" del /q "COMPLETE_FIX_GUIDE.md"
if exist "CONNECTION_STRING_FIX.md" del /q "CONNECTION_STRING_FIX.md"
if exist "DATABASE_CONNECTION_TEST.md" del /q "DATABASE_CONNECTION_TEST.md"
if exist "LOGOUT_AND_EVENTS_IMPLEMENTATION.md" del /q "LOGOUT_AND_EVENTS_IMPLEMENTATION.md"
if exist "LOGOUT_BUTTON_VISIBLE.md" del /q "LOGOUT_BUTTON_VISIBLE.md"
if exist "LOGOUT_VISUAL_GUIDE.md" del /q "LOGOUT_VISUAL_GUIDE.md"
if exist "MY_EVENTS_PAGE_CREATED.md" del /q "MY_EVENTS_PAGE_CREATED.md"
if exist "QUICK_FIX.md" del /q "QUICK_FIX.md"
if exist "QUICK_VISUAL_GUIDE.md" del /q "QUICK_VISUAL_GUIDE.md"
if exist "TROUBLESHOOTING.md" del /q "TROUBLESHOOTING.md"
echo    Documentation files removed

echo.
echo [2/8] Removing test scripts...
if exist "TEST_DATABASE.bat" del /q "TEST_DATABASE.bat"
if exist "TEST_DATABASE.ps1" del /q "TEST_DATABASE.ps1"
if exist "CLEAN_BUILD.bat" del /q "CLEAN_BUILD.bat"
echo    Test scripts removed

echo.
echo [3/8] Removing DatabaseConnectionTest.cs...
if exist "StarEvents Pvt Ltd\Tests\DatabaseConnectionTest.cs" (
    del /q "StarEvents Pvt Ltd\Tests\DatabaseConnectionTest.cs"
    echo    DatabaseConnectionTest.cs removed
)
if exist "StarEvents Pvt Ltd\Tests" (
    rmdir "StarEvents Pvt Ltd\Tests" 2>nul
    echo    Tests folder removed
)

echo.
echo [4/8] Cleaning bin folders...
if exist "StarEvents Pvt Ltd\bin" (
    rmdir /s /q "StarEvents Pvt Ltd\bin"
    echo    bin folder removed
)

echo.
echo [5/8] Cleaning obj folders...
if exist "StarEvents Pvt Ltd\obj" (
    rmdir /s /q "StarEvents Pvt Ltd\obj"
    echo    obj folder removed
)

echo.
echo [6/8] Cleaning .vs folder...
if exist ".vs" (
    rmdir /s /q ".vs"
    echo    .vs folder removed
)

echo.
echo [7/8] Removing user-specific files...
if exist "*.user" del /q "*.user"
if exist "*.suo" del /q "*.suo"
echo    User-specific files removed

echo.
echo [8/8] Removing this cleanup script...
echo    (Will remove after you close)

echo.
echo ================================================================
echo Cleanup Complete!
echo ================================================================
echo.
echo Files kept:
echo  ? All source code (.cs files)
echo  ? All views (.cshtml files)
echo  ? Database schema (.sql file)
echo  ? Project configuration files
echo  ? README.md, SETUP_GUIDE.md, PROJECT_SUMMARY.md
echo.
echo Files removed:
echo  ? All troubleshooting documentation
echo  ? Test scripts
echo  ? Build artifacts (bin, obj, .vs)
echo  ? DatabaseConnectionTest.cs
echo.
echo Next steps:
echo  1. Close Visual Studio if open
echo  2. Reopen Visual Studio
echo  3. Build the solution (Ctrl+Shift+B)
echo  4. Run the application (F5)
echo.
pause

rem Self-delete this script
(goto) 2>nul & del "%~f0"
