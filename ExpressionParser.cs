using System;
using System.Globalization;

namespace Calculator
{
    // Each level consumes operators of one precedence, from sums down to atoms.
    public sealed class ExpressionParser
    {
        private string input;
        private int index;
        private bool degrees;
        private double answer;
        private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

        public static string Format(double value)
        {
            return value == 0 ? "0" : value.ToString("G15", Turkish);
        }

        public static double Evaluate(string text, bool degrees, double answer)
        {
            if (string.IsNullOrWhiteSpace(text)) throw new FormatException("Bir işlem girin");
            if (text.Length > 256) throw new FormatException("En fazla 256 karakter");
            var p = new ExpressionParser {
                input = text.Replace('×','*').Replace('÷','/').Replace('−','-').Replace(',','.'),
                degrees = degrees, answer = answer
            };
            double result = p.Sum();
            if (p.Peek() != '\0' || p.index != p.input.Length) throw p.Syntax();
            return Finite(result);
        }

        private FormatException Syntax()
        {
            return new FormatException((index + 1) + ". karakteri kontrol edin");
        }

        private char Peek()
        {
            while (index < input.Length && char.IsWhiteSpace(input[index])) index++;
            return index < input.Length ? input[index] : '\0';
        }

        private bool Eat(char c)
        {
            if (Peek() != c) return false;
            index++;
            return true;
        }

        private static double Finite(double value)
        {
            if (double.IsNaN(value)) throw new ArithmeticException("Gerçek sayılarda tanımsız");
            if (double.IsInfinity(value)) throw new ArithmeticException("Sayı çok büyük");
            return value;
        }

        private double Sum()
        {
            double value = Product();
            while (Peek() == '+' || Peek() == '-')
            {
                bool add = input[index++] == '+';
                int start = index;
                double right = Product();
                // A standalone percentage after + or - is relative to the left side.
                string term = input.Substring(start, index-start).Trim();
                double percent;
                if (term.EndsWith("%") && double.TryParse(term.Substring(0, term.Length-1),
                    NumberStyles.Float, CultureInfo.InvariantCulture, out percent)) right *= value;
                value = Finite(add ? value + right : value - right);
            }
            return value;
        }

        private double Product()
        {
            double value = Unary();
            while (true)
            {
                if (Eat('*')) value = Finite(value * Unary());
                else if (Eat('/'))
                {
                    double divisor = Unary();
                    if (divisor == 0) throw new DivideByZeroException("Sıfıra bölünemez");
                    value = Finite(value / divisor);
                }
                else if (Peek() == '(' || Peek() == '√' || char.IsLetter(Peek()))
                    value = Finite(value * Unary());
                else return value;
            }
        }

        private double Unary()
        {
            if (Eat('-')) return -Unary();
            if (Eat('+')) return Unary();
            double value = Atom();
            while (true)
            {
                if (Eat('%')) value /= 100;
                else if (Eat('²')) value = Finite(value * value);
                else if (Eat('!'))
                {
                    if (value < 0 || value > 170 || value != Math.Truncate(value))
                        throw new ArithmeticException("Faktöriyel için 0–170 arası tam sayı girin");
                    double product = 1;
                    for (int n = 2; n <= value; n++) product *= n;
                    value = product;
                }
                else break;
            }
            return Eat('^') ? Finite(Math.Pow(value, Unary())) : value;
        }

        private double Group()
        {
            double value = Sum();
            if (!Eat(')')) throw new FormatException("Kapanış parantezi eksik");
            return value;
        }

        private double Atom()
        {
            if (Eat('(')) return Group();
            if (Eat('π')) return Math.PI;
            if (Eat('√')) return Finite(Math.Sqrt(Atom()));
            if (char.IsLetter(Peek()))
            {
                int start = index;
                while (index < input.Length && char.IsLetter(input[index]) && input[index] != 'π') index++;
                string name = input.Substring(start, index-start).ToLowerInvariant();
                if (name == "pi") return Math.PI;
                if (name == "e") return Math.E;
                if (name == "ans") return answer;
                if (!Eat('(')) throw new FormatException("Fonksiyon için parantez açın");
                double x = Group();
                double angle = degrees ? (x % 360) * Math.PI / 180 : x;
                switch (name)
                {
                    case "sin": return CleanTrig(Math.Sin(angle));
                    case "cos": return CleanTrig(Math.Cos(angle));
                    case "tan":
                        if (Math.Abs(Math.Cos(angle)) < 1e-15) throw new ArithmeticException("Tanjant tanımsız");
                        return CleanTrig(Math.Tan(angle));
                    case "sqrt": return Finite(Math.Sqrt(x));
                    case "ln":
                    case "log":
                        if (x <= 0) throw new ArithmeticException("Logaritma için pozitif sayı girin");
                        return name == "ln" ? Math.Log(x) : Math.Log10(x);
                    default: throw new FormatException("Bilinmeyen fonksiyon");
                }
            }
            int from = index;
            while (index < input.Length && char.IsDigit(input[index])) index++;
            if (index < input.Length && input[index] == '.')
            {
                index++;
                while (index < input.Length && char.IsDigit(input[index])) index++;
            }
            if (index > from && index + 1 < input.Length && input[index] == 'E')
            {
                index++;
                if (input[index] == '+' || input[index] == '-') index++;
                while (index < input.Length && char.IsDigit(input[index])) index++;
            }
            double number;
            if (!double.TryParse(input.Substring(from,index-from), NumberStyles.Float,
                CultureInfo.InvariantCulture, out number)) throw Syntax();
            return Finite(number);
        }

        private static double CleanTrig(double value)
        {
            return Math.Abs(value) < 1e-15 ? 0 : value;
        }
    }
}
