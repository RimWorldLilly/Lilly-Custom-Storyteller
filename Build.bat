@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo ERROR: .NET SDK 10 required.& exit /b 1)
dotnet --list-sdks | findstr /R "^10\." >nul || (echo ERROR: .NET SDK 10 not found.& exit /b 1)
set "GAME_ROOT=..\.."
set "HARMONY_PATH=%GAME_ROOT%\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"
if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (echo ERROR: Assembly-CSharp.dll missing.& exit /b 1)
if not exist "%GAME_ROOT%\UnityStubs.dll" (echo ERROR: UnityStubs.dll missing.& exit /b 1)
if not exist "%HARMONY_PATH%" (echo ERROR: Harmony 3.0 DLL missing.& exit /b 1)
dotnet build "Source\Mod.csproj" --configuration Release --nologo
exit /b %ERRORLEVEL%