@echo off
setlocal
set "ROOT_DIR=%~dp0.."
set "RELEASE_BIN=%ROOT_DIR%\dist\bin\agent-signal.exe"
set "DEBUG_BIN=%ROOT_DIR%\windows\AgentSignalBar.Cli\bin\Debug\net8.0\agent-signal.exe"
set "DEBUG_BIN_LEGACY=%ROOT_DIR%\windows\AgentSignalBar.Cli\bin\Debug\net8.0\AgentSignalBar.Cli.exe"
set "LOCAL_DOTNET=%ROOT_DIR%\.dotnet\dotnet.exe"
set "CLI_PROJECT=%ROOT_DIR%\windows\AgentSignalBar.Cli\AgentSignalBar.Cli.csproj"

if defined AGENT_SIGNAL_BIN (
  if exist "%AGENT_SIGNAL_BIN%" (
    "%AGENT_SIGNAL_BIN%" %*
    exit /b %ERRORLEVEL%
  )
)

if exist "%RELEASE_BIN%" (
  "%RELEASE_BIN%" %*
  exit /b %ERRORLEVEL%
)

if exist "%DEBUG_BIN%" (
  "%DEBUG_BIN%" %*
  exit /b %ERRORLEVEL%
)

if exist "%DEBUG_BIN_LEGACY%" (
  "%DEBUG_BIN_LEGACY%" %*
  exit /b %ERRORLEVEL%
)

if exist "%LOCAL_DOTNET%" (
  "%LOCAL_DOTNET%" run --project "%CLI_PROJECT%" -- %*
  exit /b %ERRORLEVEL%
)

dotnet run --project "%CLI_PROJECT%" -- %*
exit /b %ERRORLEVEL%
