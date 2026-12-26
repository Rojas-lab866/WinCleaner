@echo off
setlocal
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist "%CSC%" (
    echo csc.exe not found
    pause
    exit /b 1
)
"%CSC%" /nologo /target:winexe /out:WinCleaner.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll WinCleaner.cs
if errorlevel 1 (
    echo Build failed
    pause
    exit /b 1
)
echo Build OK: WinCleaner.exe
pause