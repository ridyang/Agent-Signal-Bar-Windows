@echo off
setlocal
call "%~dp0agent-signal.cmd" codex-hook %*
exit /b %ERRORLEVEL%
