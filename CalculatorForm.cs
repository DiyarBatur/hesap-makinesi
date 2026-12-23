using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Calculator
{
    public class CalculatorForm : Form
    {
        private readonly CalculatorEngine engine = new CalculatorEngine();
        private readonly Label result = new Label();
        private readonly Label history = new Label();
        private readonly Color mint = Color.FromArgb(113, 235, 201);

        public CalculatorForm()
        {
            Text = "Hesap Makinesi";
            ClientSize = new Size(368, 594);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ShowIcon = false;
            BackColor = Color.FromArgb(18, 24, 36);
            ForeColor = Color.White;

            AddLabel(new Label(), "HESAP MAKİNESİ", 22, 18, 200, 24, 11, mint, ContentAlignment.MiddleLeft);
            AddLabel(new Label(), "v0.2", 230, 18, 114, 24, 10, Color.LightSteelBlue, ContentAlignment.MiddleRight);
            AddLabel(history, "", 20, 54, 328, 30, 14, Color.LightSteelBlue, ContentAlignment.MiddleRight);
            AddLabel(result, "0", 17, 85, 330, 72, 38, Color.White, ContentAlignment.MiddleRight);

            string[] keys = {
                "C", "⌫",
                "√", "x²", "%", "÷",
                "7", "8", "9", "×",
                "4", "5", "6", "−",
                "1", "2", "3", "+",
                "0", ",", "="
            };
            int cell = 0;
            foreach (string key in keys)
            {
                int span = key == "C" || key == "⌫" || key == "0" ? 2 : 1;
                var button = new KeyButton();
                button.Text = key;
                button.AccessibleName = key == "⌫" ? "Son rakamı sil" : key == "C" ? "Temizle" : key;
                button.SetBounds(20 + cell % 4 * 84, 168 + cell / 4 * 68, span * 84 - 8, 60);
                button.Font = new Font(key == "⌫" ? "Segoe UI Symbol" : "Segoe UI", 19);
                button.Fill = Color.FromArgb(36, 46, 64);
                if (cell >= 4 && cell < 7)
                {
                    button.Fill = Color.FromArgb(48, 55, 82);
                    button.ForeColor = Color.FromArgb(194, 201, 255);
                    button.AccessibleName = key == "√" ? "Karekök" : key == "x²" ? "Kare" : "Yüzde";
                }
                if (cell % 4 == 3)
                {
                    button.Fill = Color.FromArgb(30, 66, 69);
                    button.ForeColor = mint;
                }
                if (key == "=") { button.Fill = mint; button.ForeColor = BackColor; }
                if (key == "C") button.ForeColor = Color.FromArgb(255, 158, 146);
                button.Click += delegate(object sender, EventArgs args) { HandleInput(((Button)sender).Text); };
                Controls.Add(button);
                cell += span;
            }
        }

        private void AddLabel(Label label, string text, int x, int y, int width, int height,
                              int size, Color color, ContentAlignment alignment)
        {
            label.SetBounds(x, y, width, height);
            label.Text = text;
            label.TextAlign = alignment;
            label.ForeColor = color;
            label.Font = new Font("Segoe UI", size);
            Controls.Add(label);
        }

        private void HandleInput(string key)
        {
            engine.Press(key);
            FitText(history, engine.Expression, 14);
            FitText(result, engine.Display, 38);
        }

        private static void FitText(Label label, string text, int size)
        {
            Font font = new Font("Segoe UI", size);
            while (size > 7 && TextRenderer.MeasureText(text, font).Width > label.Width - 4)
            {
                font.Dispose();
                font = new Font("Segoe UI", --size);
            }
            Font old = label.Font;
            label.Font = font;
            if (!ReferenceEquals(old, label.Font)) old.Dispose();
            else font.Dispose();
            label.Text = text;
        }

        // Klavye ve fare aynı hesaplama kodunu kullanır.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Enter: HandleInput("="); return true;
                case Keys.Escape:
                case Keys.Delete: HandleInput("C"); return true;
                case Keys.Back: HandleInput("⌫"); return true;
                case Keys.Decimal: HandleInput(","); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override bool ProcessKeyPreview(ref Message msg)
        {
            const int WM_CHAR = 0x102;
            if (msg.Msg == WM_CHAR)
            {
                char ch = (char)msg.WParam.ToInt32();
                if (ch == 'r' || ch == 'R') { HandleInput("√"); return true; }
                if (ch == 's' || ch == 'S') { HandleInput("x²"); return true; }
                if (ch == '%') { HandleInput("%"); return true; }
                int index = "0123456789.,+-*/=cC".IndexOf(ch);
                if (index >= 0)
                {
                    HandleInput("0123456789,,+−×÷=CC"[index].ToString());
                    return true;
                }
            }
            return base.ProcessKeyPreview(ref msg);
        }
    }

    internal class KeyButton : Button
    {
        public Color Fill;
        private bool hover;
        private bool down;

        public KeyButton()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(Parent.BackColor);
            Color color = down ? ControlPaint.Dark(Fill, 0.1f) : hover ? ControlPaint.Light(Fill, 0.16f) : Fill;
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(color))
            {
                int right = Width - 23, bottom = Height - 23;
                path.AddArc(1, 1, 22, 22, 180, 90);
                path.AddArc(right, 1, 22, 22, 270, 90);
                path.AddArc(right, bottom, 22, 22, 0, 90);
                path.AddArc(1, bottom, 22, 22, 90, 90);
                path.CloseFigure();
                e.Graphics.FillPath(brush, path);
                if (Focused && ShowFocusCues) e.Graphics.DrawPath(Pens.White, path);
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
