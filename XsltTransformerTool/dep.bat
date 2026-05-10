@echo off
setlocal

:: Set variables
set "PROJECT_NAME=XslTransformerTool"
set "BUILD_CONFIG=Debug"
set "FRAMEWORK=net8.0-windows"
set "SOURCE_DIR=%~dp0bin\%BUILD_CONFIG%\%FRAMEWORK%"
set "PACKAGE_DIR=%~dp0%PROJECT_NAME%_Package"
set "ZIP_FILE=%PACKAGE_DIR%.zip"

:: Create package directory
if not exist "%PACKAGE_DIR%" mkdir "%PACKAGE_DIR%"

:: Copy necessary files
for %%F in (*.exe *.dll *.json *.pdb) do (
    if exist "%SOURCE_DIR%\%%F" copy "%SOURCE_DIR%\%%F" "%PACKAGE_DIR%\"
)

:: Compress the folder into a ZIP file
powershell -Command "Compress-Archive -Path '%PACKAGE_DIR%\*' -DestinationPath '%ZIP_FILE%' -Force"

echo Packaging complete. Files are in %PACKAGE_DIR% and zipped as %ZIP_FILE%.
pause
