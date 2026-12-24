using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Calculator
{
    public class CalculatorForm : Form
    {
        private readonly CalculatorEngine engine = new CalculatorEngine();
        private readonly Label memoryLabel = new Label();
        private readonly Label result = new Label();
        private readonly Label expression = new Label();
        private readonly ListBox historyList = new ListBox();
        private readonly Label emptyHistory = new Label();
        private readonly KeyButton clearHistory = new KeyButton();
        private readonly Label title = new Label(), historyTitle = new Label();
        private readonly Panel panel = new Panel();
        private readonly KeyButton theme = new KeyButton();
        private bool light;
        private Color accent, muted;

        public CalculatorForm()
        {
            Text = "Hesap Makinesi v" + typeof(CalculatorForm).Assembly.GetName().Version.ToString(3);
            ClientSize = new Size(660, 594);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ShowIcon = false;

            AddLabel(title, "HESAP MAKİNESİ", 20, 18, 148, 24, 11, Color.White, ContentAlignment.MiddleLeft);
            theme.Name = "ToggleTheme";
            theme.SetBounds(168, 13, 90, 34);
            theme.Font = new Font("Segoe UI", 10);
            theme.Click += delegate { ApplyTheme(!light); };
            Controls.Add(theme);
            CreateHistoryPanel();
            AddLabel(expression, "", 20, 49, 328, 28, 14, Color.LightSteelBlue, ContentAlignment.MiddleRight);
            AddLabel(result, "0", 17, 77, 330, 66, 38, Color.White, ContentAlignment.MiddleRight);

            memoryLabel.Name = "MemoryValue";
            AddLabel(memoryLabel, "Hafıza boş", 20, 142, 328, 22, 10, muted, ContentAlignment.MiddleLeft);
            string[] memoryKeys = { "MC", "MR", "M+", "M−" };
            string[] names = { "Hafızayı temizle", "Hafızayı getir", "Hafızaya ekle", "Hafızadan çıkar" };
            for (int i = 0; i < memoryKeys.Length; i++)
            {
                var memoryKey = new KeyButton { Text = memoryKeys[i], AccessibleName = names[i] };
                memoryKey.SetBounds(20 + i * 84, 169, 76, 38);
                memoryKey.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                memoryKey.Click += delegate(object sender, EventArgs args) { HandleInput(((Button)sender).Text); };
                Controls.Add(memoryKey);
            }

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
                button.SetBounds(20 + cell % 4 * 84, 215 + cell / 4 * 60, span * 84 - 8, 53);
                button.Font = new Font(key == "⌫" ? "Segoe UI Symbol" : "Segoe UI", 19);
                if (cell >= 4 && cell < 7)
                    button.AccessibleName = key == "√" ? "Karekök" : key == "x²" ? "Kare" : "Yüzde";
                button.Click += delegate(object sender, EventArgs args) { HandleInput(((Button)sender).Text); };
                Controls.Add(button);
                cell += span;
            }
            ApplyTheme(false);
        }

        private void ApplyTheme(bool useLight)
        {
            light = useLight;
            BackColor = light ? Color.FromArgb(230, 236, 245) : Color.FromArgb(18, 24, 36);
            ForeColor = light ? Color.FromArgb(26, 37, 58) : Color.White;
            accent = light ? Color.FromArgb(0, 101, 86) : Color.FromArgb(113, 235, 201);
            muted = light ? Color.FromArgb(67, 84, 110) : Color.LightSteelBlue;
            panel.BackColor = light ? Color.FromArgb(245, 248, 253) : Color.FromArgb(24, 32, 47);
            historyList.BackColor = panel.BackColor;
            title.ForeColor = historyTitle.ForeColor = accent;
            result.ForeColor = ForeColor;
            expression.ForeColor = emptyHistory.ForeColor = muted;
            memoryLabel.ForeColor = engine.Memory.HasValue ? accent : muted;
            theme.Text = light ? "Koyu tema" : "Açık tema";
            Color normal = light ? Color.White : Color.FromArgb(36, 46, 64);
            clearHistory.Fill = normal;
            clearHistory.ForeColor = ForeColor;

            foreach (Control control in Controls)
            {
                var button = control as KeyButton;
                if (button == null) continue;
                button.Fill = normal;
                button.ForeColor = ForeColor;
                switch (button.Text)
                {
                    case "MC": case "MR": case "M+": case "M−":
                        button.ForeColor = accent;
                        break;
                    case "√": case "x²": case "%":
                        button.Fill = light ? Color.FromArgb(216, 222, 255) : Color.FromArgb(48, 55, 82);
                        button.ForeColor = light ? Color.FromArgb(62, 57, 148) : Color.FromArgb(194, 201, 255);
                        break;
                    case "+": case "−": case "×": case "÷":
                        button.Fill = light ? Color.FromArgb(194, 232, 226) : Color.FromArgb(30, 66, 69);
                        button.ForeColor = accent;
                        break;
                    case "=":
                        button.Fill = accent;
                        button.ForeColor = light ? Color.White : BackColor;
                        break;
                    case "C":
                        button.ForeColor = light ? Color.Firebrick : Color.FromArgb(255, 158, 146);
                        break;
                }
            }
            Invalidate(true);
        }

        private void CreateHistoryPanel()
        {

            panel.SetBounds(368, 0, 292, 594);
            Controls.Add(panel);

            var toggle = new KeyButton { Name = "ToggleHistory", Text = "Gizle ›", Fill = Color.FromArgb(36, 46, 64) };
            toggle.SetBounds(264, 13, 84, 34);
            toggle.Font = new Font("Segoe UI", 10);
            toggle.AccessibleName = "İşlem geçmişini aç veya kapat";
            toggle.Click += delegate
            {
                panel.Visible = !panel.Visible;
                ClientSize = new Size(panel.Visible ? 660 : 368, 594);
                toggle.Text = panel.Visible ? "Gizle ›" : "Geçmiş ‹";
            };
            Controls.Add(toggle);

            var title = historyTitle;
            AddLabel(title, "İŞLEM GEÇMİŞİ", 20, 18, 240, 24, 11, Color.White, ContentAlignment.MiddleLeft);
            panel.Controls.Add(title);

            historyList.Name = "HistoryList";
            historyList.AccessibleName = "Son işlemler";
            historyList.SetBounds(12, 56, 268, 468);
            historyList.BorderStyle = BorderStyle.None;
            historyList.BackColor = panel.BackColor;
            historyList.DrawMode = DrawMode.OwnerDrawFixed;
            historyList.ItemHeight = 78;
            historyList.IntegralHeight = false;
            historyList.DrawItem += DrawHistoryEntry;
            panel.Controls.Add(historyList);

            AddLabel(emptyHistory, "Henüz işlem yok", 14, 244, 264, 48, 12,
                Color.LightSteelBlue, ContentAlignment.MiddleCenter);
            panel.Controls.Add(emptyHistory);
            emptyHistory.BringToFront();

            clearHistory.Name = "ClearHistory";
            clearHistory.Text = "Geçmişi temizle";
            clearHistory.Font = new Font("Segoe UI", 10);
            clearHistory.Fill = Color.FromArgb(36, 46, 64);
            clearHistory.SetBounds(20, 536, 252, 40);
            clearHistory.Visible = false;
            clearHistory.Click += delegate
            {
                engine.ClearHistory();
                historyList.Items.Clear();
                clearHistory.Hide();
                emptyHistory.Show();
            };
            panel.Controls.Add(clearHistory);
        }

        private void DrawHistoryEntry(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var entry = (HistoryEntry)historyList.Items[e.Index];
            var bounds = e.Bounds;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using (var fill = new SolidBrush(selected ? (light ? Color.FromArgb(221, 230, 244) : Color.FromArgb(40, 54, 72)) : historyList.BackColor))
                e.Graphics.FillRectangle(fill, bounds);
            using (var pen = new Pen(light ? Color.FromArgb(215, 224, 237) : Color.FromArgb(48, 60, 78)))
                e.Graphics.DrawLine(pen, 8, bounds.Bottom - 1, bounds.Right - 8, bounds.Bottom - 1);

            var line = new Rectangle(6, bounds.Top + 4, bounds.Width - 12, 34);
            var flags = TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak;
            using (var font = new Font("Segoe UI", 10, GraphicsUnit.Pixel))
            using (var regular = new Font("Segoe UI", 14, GraphicsUnit.Pixel))
            {
                bool longText = TextRenderer.MeasureText(entry.Expression, regular).Width > line.Width;
                TextRenderer.DrawText(e.Graphics, entry.Expression, longText ? font : regular,
                    line, muted, flags);
            }
            line.Y += 34;
            using (var large = new Font("Segoe UI", 23, GraphicsUnit.Pixel))
            using (var small = new Font("Segoe UI", 13, GraphicsUnit.Pixel))
            {
                bool compact = TextRenderer.MeasureText(entry.Result, large).Width > line.Width;
                TextRenderer.DrawText(e.Graphics, entry.Result, compact ? small : large, line,
                    e.Index == 0 ? accent : ForeColor, flags);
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
            memoryLabel.ForeColor = engine.Memory.HasValue ? accent : muted;
            if (engine.Memory.HasValue)
                FitText(memoryLabel, "M   " + engine.Memory.Value.ToString("0.############################",
                    System.Globalization.CultureInfo.GetCultureInfo("tr-TR")), 10);
            else memoryLabel.Text = "Hafıza boş";
            if (historyList.Items.Count < engine.History.Count)
            {
                historyList.Items.Insert(0, engine.History[0]);
                historyList.TopIndex = 0;
                emptyHistory.Hide();
                clearHistory.Show();
            }
            FitText(expression, engine.Expression, 14);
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
                case Keys.Control | Keys.T: ApplyTheme(!light); return true;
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
                if (Focused && ShowFocusCues) e.Graphics.DrawPath(SystemPens.Highlight, path);
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
