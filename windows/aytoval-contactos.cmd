@echo off
rem Lanzador Windows para aytoval Contactos (delega en el .ps1 de esta carpeta)
setlocal
powershell -ExecutionPolicy Bypass -File "%~dp0aytoval-contactos.ps1" %*
exit /b %ERRORLEVEL%
