@echo off
setlocal
call "%~dp0agent-signal.cmd" agent-hook %*
exit /b %ERRORLEVEL%
