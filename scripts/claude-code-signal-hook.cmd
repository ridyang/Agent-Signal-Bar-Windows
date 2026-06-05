@echo off
setlocal
call "%~dp0agent-signal.cmd" claude-hook %*
exit /b %ERRORLEVEL%
