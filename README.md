# Dört İşlem

A small Windows Forms calculator built with C# and .NET Framework 4.8.
The interface is in Turkish. Version 0.1 supports addition, subtraction,
multiplication and division.

![Calculator displaying 17 + 8 = 25](docs/calculator.png)

## Run on Windows

Open a command prompt in the project directory and run:

```bat
build.cmd
bin\Calculator.exe
```

The script uses the .NET Framework C# compiler installed with Windows.
Alternatively, open Calculator.csproj in Visual Studio with the .NET desktop
workload and the .NET Framework 4.8 targeting pack.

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

The tests exercise arithmetic, input editing, error recovery and button events.
They also render a preview to bin/preview.png.
