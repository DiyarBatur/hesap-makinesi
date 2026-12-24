# Kiraz · Scientific Calculator

[![Latest release](https://img.shields.io/github/v/release/DiyarBatur/hesap-makinesi?style=for-the-badge)](https://github.com/DiyarBatur/hesap-makinesi/releases/latest)
[![Total downloads](https://img.shields.io/github/downloads/DiyarBatur/hesap-makinesi/total?style=for-the-badge)](https://github.com/DiyarBatur/hesap-makinesi/releases)
[![GitHub stars](https://img.shields.io/github/stars/DiyarBatur/hesap-makinesi?style=for-the-badge)](https://github.com/DiyarBatur/hesap-makinesi/stargazers)

A cherry-themed Turkish Windows calculator with an editable expression line, live results and a separate classic keypad.

[Download Kiraz.exe](https://github.com/DiyarBatur/hesap-makinesi/releases/download/kiraz-v2.0.0/Kiraz.exe) · [Release notes](https://github.com/DiyarBatur/hesap-makinesi/releases/tag/kiraz-v2.0.0)

Run the EXE on Windows with .NET Framework 4.8 or 4.8.1. No installer is required.

<img src="docs/scientific-light.png" alt="Kiraz keypad" width="43%"> <img src="docs/scientific.png" alt="Night theme and calculation history" width="55%">

Use **Gece** and **Gündüz** to switch palettes. Tap the heart for a small greeting.

## Try it

- Enter `2+3×4` for 14 or `(2+3)×4` for 20. Select part of a formula to replace it or wrap it in a function.
- Choose **DEG** for degrees or **RAD** for radians. Try `sin(30)` in DEG or `sin(π/2)` in RAD.
- Use `^` for powers, `!` for factorial, `log` for base 10 and `ln` for natural logarithms.
- Press Enter or **=** to save a result. **Ans** recalls the previous answer. Double-click a **Geçmiş** entry to edit it.
- **M+** and **M−** add to or subtract from memory. **MR** recalls the value and **MC** clears memory.
- **Ctrl + T** changes the theme. **Klasik** opens the original left-to-right calculator with independent session history and memory.

## Limits

Scientific mode uses double precision and displays up to 15 significant digits. Use either a comma or a period as the decimal separator. Expressions are limited to 256 characters and factorials to integers from 0 to 170. History and memory are cleared on exit.

## Build and test

Open Calculator.csproj in Visual Studio with .NET desktop development and the .NET Framework 4.8 targeting pack. Alternatively, run these commands in Command Prompt from the repository root.

```bat
build.cmd
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /out:bin\Tests.exe /r:bin\Calculator.exe tests\Tests.cs
bin\Tests.exe
```

ScientificForm.cs handles editing and ExpressionParser.cs evaluates expressions. CalculatorForm.cs and CalculatorEngine.cs implement classic mode.
