@echo off
setlocal
pushd "%~dp0.." || exit /b 1
if not exist "AscensionSandbox.exe" goto misplaced
if not exist "data_SandboxCultivation_windows_x86_64\GodotSharp.dll" goto misplaced
if not exist "Mod\Patch\bin\Release\net10.0\Patch.dll" goto misplaced
dotnet "Mod\Patch\bin\Release\net10.0\Patch.dll" restore
if not "%errorlevel%"=="0" goto failed
echo Restore complete.
popd
if /i not "%~1"=="--quiet" pause
exit /b 0
:misplaced
echo Extract the complete Mod folder beside AscensionSandbox.exe.
goto end
:failed
echo Restore failed. Check .NET 10, the game version and that the game is closed.
:end
popd
if /i not "%~1"=="--quiet" pause
exit /b 1
