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
        private bool transformed;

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
            transformed = false;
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
                else if (transformed)
                {
                    Display = "0";
                    transformed = false;
                }
                else if (!waitingForNumber)
                    Display = Display.Length > 1 ? Display.Substring(0, Display.Length - 1) : "0";
                return;
            }

            if (key == "," || (key.Length == 1 && char.IsDigit(key[0])))
            {
                if (finished) Clear();
                if (waitingForNumber || transformed) Display = "0";
                waitingForNumber = false;
                transformed = false;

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

            if (key == "√" || key == "x²" || key == "%")
            {
                if (!waitingForNumber) ApplyUnary(key, current);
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

            transformed = false;
            firstNumber = current;
            finished = key == "=";
            waitingForNumber = !finished;
            operation = finished ? null : key;
            if (!finished) Expression = Display + " " + key;
        }

        // Tek sayıya uygulanan işlemler, bekleyen +, −, × veya ÷ işlemini korur.
        private void ApplyUnary(string key, decimal value)
        {
            string label;
            decimal result;
            try
            {
                if (key == "√")
                {
                    if (value < 0)
                    {
                        Expression = "√(" + Display + ")";
                        Display = "Negatif sayının karekökü alınamaz";
                        return;
                    }
                    label = "√(" + Display + ")";
                    result = (decimal)Math.Sqrt((double)value);
                }
                else if (key == "x²")
                {
                    label = "(" + Display + ")²";
                    result = value * value;
                }
                else
                {
                    label = Display + "%";
                    // 200 + 10% için 20, 200 × 10% için 0,1 kullanılır.
                    result = value / 100m;
                    if (operation == "+" || operation == "−") result *= firstNumber;
                }
            }
            catch (OverflowException)
            {
                Display = "Sayı çok büyük";
                return;
            }

            Display = result.ToString("0.############################", Turkish);
            finished = operation == null;
            if (finished) Expression = label + " =";
            transformed = true;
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
