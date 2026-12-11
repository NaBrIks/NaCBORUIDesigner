@echo off
setlocal EnableExtensions

set "REPO_DIR=%~dp0"
if "%REPO_DIR:~-1%"=="\" set "REPO_DIR=%REPO_DIR:~0,-1%"

if exist "%REPO_DIR%\..\local\" (
    for %%I in ("%REPO_DIR%\..\local\builds\NaCBORUIDesigner") do set "ARTIFACTS_DIR=%%~fI"
) else (
    set "ARTIFACTS_DIR=%REPO_DIR%\.artifacts"
)

set "EXE_DIR=%ARTIFACTS_DIR%\bin\NaCBORUI.Designer.App\debug_net11.0-windows10.0.19041.0"
set "EXE_PATH=%EXE_DIR%\NaCBORUI.Designer.App.exe"

set "FORCE_BUILD=0"
set "CHECK_ONLY=0"

:parse_args
if "%~1"=="" goto args_done
if /I "%~1"=="--build" (
    set "FORCE_BUILD=1"
    shift
    goto parse_args
)
if /I "%~1"=="-Build" (
    set "FORCE_BUILD=1"
    shift
    goto parse_args
)
if /I "%~1"=="--check" (
    set "CHECK_ONLY=1"
    shift
    goto parse_args
)
if /I "%~1"=="--mcp" (
    if "%~2"=="" (
        echo Missing port value after --mcp.>&2
        exit /b 2
    )
    set "NACBORUI_DESIGNER_MCP_PORT=%~2"
    shift
    shift
    goto parse_args
)
echo Unknown argument: %~1>&2
echo Usage: RunDesigner.cmd [--build] [--mcp ^<port^>] [--check]>&2
exit /b 2

:args_done
if "%FORCE_BUILD%"=="1" goto run_build
if not exist "%EXE_PATH%" goto run_build
goto launch_or_check

:run_build
where pwsh >nul 2>&1
if %ERRORLEVEL%==0 (
    pwsh -NoProfile -ExecutionPolicy Bypass -File "%REPO_DIR%\build.ps1" -Target Windows
) else (
    powershell -NoProfile -ExecutionPolicy Bypass -File "%REPO_DIR%\build.ps1" -Target Windows
)
if errorlevel 1 exit /b %ERRORLEVEL%

:launch_or_check
if not exist "%EXE_PATH%" (
    echo Expected executable not found: "%EXE_PATH%">&2
    exit /b 1
)

if "%CHECK_ONLY%"=="1" (
    echo Executable: "%EXE_PATH%"
    if defined NACBORUI_DESIGNER_MCP_PORT (
        echo Loopback MCP port: %NACBORUI_DESIGNER_MCP_PORT%
    ) else (
        echo Loopback MCP port: disabled
    )
    exit /b 0
)

start "" /D "%EXE_DIR%" "%EXE_PATH%"
exit /b 0
