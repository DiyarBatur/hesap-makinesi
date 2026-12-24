@echo off
setlocal
cd /d "%~dp0"
if not exist bin mkdir bin
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /target:winexe /optimize+ /out:bin\Calculator.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /win32icon:Kiraz.ico Artwork.cs Program.cs ExpressionParser.cs ScientificForm.cs CalculatorEngine.cs CalculatorForm.cs
if errorlevel 1 exit /b 1
echo Built bin\Calculator.exe
