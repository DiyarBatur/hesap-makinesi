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

    static void CheckHistory()
    {
        var engine = new CalculatorEngine();
        foreach (char key in "17+8=C200+10%==C8÷0=C9√")
            engine.Press(key.ToString());
        if (engine.History.Count != 3 ||
            engine.History[0].ToString() != "√(9) = 3" ||
            engine.History[1].ToString() != "200 + 10% = 220" ||
            engine.History[2].ToString() != "17 + 8 = 25")
            throw new Exception("History order or formatting");
        engine.Press("+");
        engine.ClearHistory();
        engine.Press("2");
        engine.Press("=");
        if (engine.History.Count != 1 || engine.Display != "5")
            throw new Exception("Clearing history changed calculation");
        if (new CalculatorEngine().History.Count != 0)
            throw new Exception("History leaked between sessions");
        Console.WriteLine("History checks passed.");
    }

    static void CheckMemory()
    {
        var engine = new CalculatorEngine();
        engine.Press("0");
        engine.Press("M+");
        if (engine.Memory != 0m) throw new Exception("Stored zero");
        foreach (string key in new[] { "1", ",", "5", "M+", "2", "M−", "C", "MR" })
            engine.Press(key);
        if (engine.Display != "-0,5" || engine.History.Count != 0) throw new Exception("Memory and C");
        foreach (string key in new[] { "8", "÷", "MR", "=" }) engine.Press(key);
        if (engine.Display != "-16") throw new Exception("Recall as operand");
        engine.ClearHistory();
        if (engine.Memory != -0.5m) throw new Exception("History cleared memory");
        foreach (string key in new[] { "5", "+", "MC", "MR", "6", "=" }) engine.Press(key);
        if (engine.Memory.HasValue || engine.Display != "11") throw new Exception("Empty memory");
        foreach (string key in new[] { "8", "M+", "C", "1", "÷", "0", "=", "MR" }) engine.Press(key);
        if (engine.Display != "8") throw new Exception("Recall after error");
        engine.Press("MC");
        foreach (char digit in "250000000000000") engine.Press(digit.ToString());
        engine.Press("x²");
        engine.Press("M+");
        decimal? previous = engine.Memory;
        engine.Press("M+");
        if (engine.Memory != previous || engine.Display != "Hafıza sınırı aşıldı")
            throw new Exception("Overflow changed memory");
        if (new CalculatorEngine().Memory.HasValue) throw new Exception("Session isolation");
        Console.WriteLine("Memory checks passed.");
    }

    static void PressButton(Form form, string caption)
    {
        foreach (Control control in form.Controls)
            if (control is Button && control.Text == caption)
            {
                ((Button)control).PerformClick();
                return;
            }
        throw new Exception("Button missing: " + caption);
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

        CheckHistory();
        CheckMemory();
        using (var form = new CalculatorForm())
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-3000, -3000);
            form.ShowInTaskbar = false;
            form.Show();
            if (!form.Text.EndsWith("v" + typeof(CalculatorForm).Assembly.GetName().Version.ToString(3)))
                throw new Exception("Window version mismatch");
            CheckButtons(form, "17+8=", "25");
            CheckButtons(form, "C200+10%=", "220");
            CheckButtons(form, "C7²", "49");
            CheckButtons(form, "C144√", "12");
            var list = (ListBox)form.Controls.Find("HistoryList", true)[0];
            var toggle = (Button)form.Controls.Find("ToggleHistory", true)[0];
            if (list.Items.Count != 4) throw new Exception("Missing results");
            toggle.PerformClick();
            CheckButtons(form, "C7÷2=", "3,5");
            toggle.PerformClick();
            if (!list.Visible || list.Items.Count != 5) throw new Exception("History toggle");
            PressButton(form, "M+");
            var memory = form.Controls.Find("MemoryValue", true)[0];
            if (memory.Text != "M   3,5") throw new Exception("Memory indicator");
            list.Refresh();
            using (var image = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size));
                image.Save("bin/preview.png");
            }
            var theme = (Button)form.Controls.Find("ToggleTheme", true)[0];
            var dark = form.BackColor;
            theme.PerformClick();
            form.Refresh();
            if (form.BackColor == dark || list.Items.Count != 5) throw new Exception("Light theme");
            using (var image = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(image, new Rectangle(Point.Empty, form.Size));
                image.Save("bin/light.png");
            }
            PressButton(form, "M−");
            if (memory.Text != "M   0") throw new Exception("Subtract in light theme");
            PressButton(form, "C");
            PressButton(form, "MR");
            CheckButtons(form, "", "0");
            PressButton(form, "MC");
            if (memory.Text != "Hafıza boş") throw new Exception("Clear button");
            CheckButtons(form, "C5+", "5");
            toggle.PerformClick();
            theme.PerformClick();
            toggle.PerformClick();
            CheckButtons(form, "3=", "8");
            if (form.BackColor != dark || list.Items.Count != 6) throw new Exception("Dark theme");
            Console.WriteLine("Theme tests passed.");
            ((Button)form.Controls.Find("ClearHistory", true)[0]).PerformClick();
            if (list.Items.Count != 0) throw new Exception("Clear history button");
            CheckButtons(form, "+2=", "10");
            for (int i = 0; i < 10; i++) CheckButtons(form, "C1+2=", "3");
            if (list.Items.Count != 11 || list.TopIndex != 0) throw new Exception("History scrolling");
            Console.WriteLine("Button and history panel checks passed.");
        }
    }
}
