@echo off
REM Script para entrar al proyecto y ejecutar el generador de controladores

cd /d "E:\Documents\Programacion Software\Diseño WEB\Optica\optica\Optica"

echo 📂 Directorio actual:
cd

echo 🚀 Ejecutando GenerarControladores.ps1 ...
powershell -ExecutionPolicy Bypass -File ".\GenerarControladores.ps1"

pause
