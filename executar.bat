@echo off
setlocal
REM Arquivo para automatizar a execução do AppSkyWalker
REM Este script limpa, compila e executa a aplicação

cd /d "%~dp0"

echo.
echo ====================================
echo   AppSkyWalker - Executor Automático
echo ====================================
echo.

REM Mata qualquer instância anterior
echo Encerrando instâncias anteriores...
taskkill /IM AppSkyWalker.exe /F 2>nul

REM Limpa o projeto
echo.
echo Limpando projeto...
dotnet clean

REM Compila em modo Release
echo.
echo Compilando projeto...
dotnet build --configuration Release

REM Verifica se a compilação foi bem-sucedida
if errorlevel 1 (
    echo.
    echo [ERRO] A compilação falhou!
    exit /b 1
)

REM Executa a aplicação
echo.
echo Iniciando AppSkyWalker...
echo.
start "AppSkyWalker" "bin\x64\Release\net10.0-windows\AppSkyWalker.exe"

if errorlevel 1 (
    echo.
    echo [ERRO] Falha ao executar a aplicação!
    exit /b 1
)

echo.
echo AppSkyWalker iniciado com sucesso.
exit /b 0
