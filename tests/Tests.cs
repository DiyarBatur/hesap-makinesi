using System;
using System.Windows.Forms;
using System.Drawing;
using System.Reflection;
using Calculator;

class Tests
{
    static int passed;
    static void Check(string keys, string expected)
    {
        var engine = new CalculatorEngine();
        foreach (char key in keys) engine.Press(key.ToString());
        if (engine.Display != expected)
            throw new Exception(keys + " -> " + engine.Display + " expected " + expected);
        passed++;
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
        Console.WriteLine(passed + " calculation checks passed.");

        using (var form = new CalculatorForm())
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-3000, -3000);
            form.ShowInTaskbar = false;
            form.Show();
            var click = typeof(Button).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (char key in "17+8=")
                foreach (Control c in form.Controls)
                    if (c is Button && c.Text == key.ToString())
                        click.Invoke(c, new object[] { EventArgs.Empty });
            bool ok = false;
            foreach (Control c in form.Controls)
                if (c is Label && c.Text == "25") ok = true;
            if (!ok) throw new Exception("Button test failed");
            using (var image = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size));
                image.Save("bin/preview.png");
            }
            Console.WriteLine("Button test passed.");
        }
    }
}
