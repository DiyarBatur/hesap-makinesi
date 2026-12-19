using System;
using System.Globalization;

namespace Calculator
{
    // Arayüzden bağımsız hesaplama mantığı.
    public class CalculatorEngine
    {
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
        private decimal firstNumber;
        private string operation;
        private bool waitingForNumber;
        private bool finished;

        public string Display { get; private set; }
        public string Expression { get; private set; }

        public CalculatorEngine()
        {
            Clear();
        }

        private void Clear()
        {
            Display = "0";
            Expression = "";
            operation = null;
            waitingForNumber = false;
            finished = false;
        }

        public void Press(string key)
        {
            if (key == "C") { Clear(); return; }

            decimal current;
            if (!decimal.TryParse(Display, NumberStyles.Number, Turkish, out current))
            {
                // Hatadan sonra yeni bir sayı girilebilir.
                Clear();
                if (key.Length != 1 || (!char.IsDigit(key[0]) && key != ",")) return;
            }

            if (key == "⌫")
            {
                if (finished) Clear();
                else if (!waitingForNumber)
                    Display = Display.Length > 1 ? Display.Substring(0, Display.Length - 1) : "0";
                return;
            }

            if (key == "," || (key.Length == 1 && char.IsDigit(key[0])))
            {
                if (finished) Clear();
                if (waitingForNumber) Display = "0";
                waitingForNumber = false;

                if (key == ",")
                {
                    if (!Display.Contains(",")) Display += ",";
                }
                else if (Display.Replace(",", "").Length < 15)
                {
                    Display = Display == "0" ? key : Display + key;
                }
                return;
            }

            if (key != "=" && key != "+" && key != "−" && key != "×" && key != "÷") return;

            // İkinci sayı girilmediyse işlem tuşu değiştirilebilir.
            if (key == "=" && (operation == null || waitingForNumber)) return;

            if (operation != null && !waitingForNumber)
            {
                Expression += " " + Display + " =";
                try
                {
                    current = Calculate(firstNumber, operation, current);
                }
                catch (DivideByZeroException)
                {
                    Display = "Sıfıra bölünemez";
                    return;
                }
                catch (OverflowException)
                {
                    Display = "Sayı çok büyük";
                    return;
                }
                Display = current.ToString("0.############################", Turkish);
            }

            firstNumber = current;
            finished = key == "=";
            waitingForNumber = !finished;
            operation = finished ? null : key;
            if (!finished) Expression = Display + " " + key;
        }

        public static decimal Calculate(decimal left, string op, decimal right)
        {
            switch (op)
            {
                case "+": return left + right;
                case "−": return left - right;
                case "×": return left * right;
                case "÷": return left / right;
                default: throw new ArgumentException("Geçersiz işlem");
            }
        }
    }
}
