using System;
using System.Windows.Forms;
using System.Drawing;
using Calculator;

class Tests
{
    static int passed;
    static void Check(string keys, string expected)
    {
        var engine = new CalculatorEngine();
        foreach (char key in keys) engine.Press(key == '²' ? "x²" : key.ToString());
        if (engine.Display != expected)
            throw new Exception(keys + " -> " + engine.Display + " expected " + expected);
        passed++;
    }

    static void CheckButtons(Form form, string keys, string expected)
    {
        foreach (char key in keys)
        {
            string caption = key == '²' ? "x²" : key.ToString();
            Button button = null;
            foreach (Control control in form.Controls)
                if (control is Button && control.Text == caption) button = (Button)control;
            if (button == null) throw new Exception("Missing button: " + caption);
            button.PerformClick();
        }
        foreach (Control control in form.Controls)
            if (control is Label && control.Text == expected) return;
        throw new Exception("Button test failed: " + keys);
    }

    [STAThread]
    static void Main()
    {
        Check("12+7=", "19");
        Check("2−7=", "-5");
        Check("3×4=", "12");
        Check("7÷2=", "3,5");
        Check("8÷0=", "Sıfıra bölünemez");
        Check("8÷0=4+1=", "5");
        Check("0,1+0,2=", "0,3");
        Check("12⌫+5=", "6");
        Check("8+C9=", "9");
        Check("5+×2=", "10");
        Check("2+3×4=", "20");
        Check("3+5=÷2=", "4");
        Check("2,,5×2=", "5");
        Check("4+1=6", "6");
        Check("999999999999999×999999999999999=", "Sayı çok büyük");
        Check("144√", "12");
        Check("0√", "0");
        Check("2,25√", "1,5");
        Check("12²", "144");
        Check("2−7=²", "25");
        Check("0−1=√", "Negatif sayının karekökü alınamaz");
        Check("0−1=√7+1=", "8");
        Check("999999999999999²", "Sayı çok büyük");
        Check("25%", "0,25");
        Check("200+10%=", "220");
        Check("200−10%=", "180");
        Check("200×10%=", "20");
        Check("200÷10%=", "2000");
        Check("5+9√=", "8");
        Check("5+9√2=", "7");
        Check("5+3²⌫4=", "9");
        Check("9√²", "9");
        Check("2²+3²=", "13");
        Check("9√8", "8");
        Console.WriteLine(passed + " calculation checks passed.");

        using (var form = new CalculatorForm())
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-3000, -3000);
            form.ShowInTaskbar = false;
            form.Show();
            CheckButtons(form, "17+8=", "25");
            CheckButtons(form, "C200+10%=", "220");
            CheckButtons(form, "C7²", "49");
            CheckButtons(form, "C144√", "12");
            using (var image = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size));
                image.Save("bin/preview.png");
            }
            Console.WriteLine("4 button tests passed.");
        }
    }
}
