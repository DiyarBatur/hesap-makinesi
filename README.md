# Hesap Makinesi

[![Latest release](https://img.shields.io/github/v/release/DiyarBatur/hesap-makinesi?style=for-the-badge)](https://github.com/DiyarBatur/hesap-makinesi/releases/latest)
[![Total downloads](https://img.shields.io/github/downloads/DiyarBatur/hesap-makinesi/total?style=for-the-badge)](https://github.com/DiyarBatur/hesap-makinesi/releases)
[![GitHub stars](https://img.shields.io/github/stars/DiyarBatur/hesap-makinesi?style=for-the-badge)](https://github.com/DiyarBatur/hesap-makinesi/stargazers)

A small Windows Forms calculator built with C# and .NET Framework 4.8.
Version 1.0.0 includes a Turkish interface, calculation history, memory
controls and light and dark themes.

[Download Calculator.exe for Windows](https://github.com/DiyarBatur/hesap-makinesi/releases/download/v1.0.0/Calculator.exe)

Run the downloaded file on Windows with .NET Framework 4.8 or 4.8.1.
No installer is needed. History and memory are cleared when you close the app.

<img src="docs/calculator.png" alt="Dark theme" width="46%"> <img src="docs/light.png" alt="Light theme" width="46%">

## Memory

| Button | Action |
| --- | --- |
| M+ | Add the displayed value to memory. |
| M− | Subtract the displayed value from memory. |
| MR | Recall the stored value, including as the second operand. |
| MC | Clear memory without changing the current calculation. |

Try **25 → M+ → C → 10 → + → MR → =** to get **35**.
The indicator distinguishes empty memory from a stored zero. Memory is local
to the open window and survives clearing the display or history. Closing the
window clears it. Memory actions do not create history entries.

## Themes

Click **Açık tema** or **Koyu tema**, or press **Ctrl + T**.
Switching themes preserves the current calculation and history.
The calculator starts in dark mode each time.

## Build from source on Windows

Open a command prompt in the project directory and run:

```bat
build.cmd
bin\Calculator.exe
```

The script uses the .NET Framework C# compiler installed with Windows.
Alternatively, open Calculator.csproj in Visual Studio with the .NET desktop
workload and the .NET Framework 4.8 targeting pack.

## Calculation history

- The panel shows successful calculations with the newest result first.
  Chained calculations include intermediate results. Errors are skipped.
- **Gizle** hides the panel. Click **Geçmiş** to reopen it.
  Calculations continue to be recorded while the panel is hidden.
- **C** resets the current calculation. **Geçmişi temizle** clears only the history.
- Closing the window discards the history. No calculations are saved to disk.

## Square root, square and percentage

| Key | Keyboard | Example | Result |
| --- | --- | --- | --- |
| √ | R | 144 √ | 12 |
| x² | S | 1,5 x² | 2,25 |
| % | % | 10 % | 0,1 |
| % | % | 200 + 10 % = | 220 |
| % | % | 200 × 10 % = | 20 |

For addition and subtraction, the percentage is relative to the first number.
For multiplication and division, the second number is divided by 100.
Square roots use Math.Sqrt with double precision. Negative inputs show an error.
A digit entered after a unary operation replaces the displayed result.

## Controls

- Use digits, +, -, *, / and Enter or =.
- Both a comma and a period enter a decimal separator. The display uses a comma.
- Backspace removes one digit. C, Delete or Escape clears the calculation.
- Operations run from left to right. For example, 2 + 3 × 4 gives 20.
- Input is limited to 15 digits per number. Division by zero and overflow
  display a message. Start typing a new number to recover.

## Code guide

- Program.cs starts the application.
- CalculatorEngine.cs stores the current calculation. Start with Calculate.
- CalculatorForm.cs builds the interface and routes user input to the engine.

## Tests

After building, run these commands in Command Prompt:

```bat
"%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe" /nologo /out:bin\Tests.exe /r:bin\Calculator.exe tests\Tests.cs
bin\Tests.exe
```

The tests exercise arithmetic, input editing, error recovery, history, memory, theme switching and button events.
They also render a preview to bin/preview.png.
