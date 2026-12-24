using System;
using System.Drawing;
using System.Windows.Forms;

namespace Calculator
{
    public sealed class ScientificForm : Form
    {
        private readonly TextBox editor = new TextBox();
        private readonly Font answerFont = new Font("Segoe UI", 28);
        private readonly Font errorFont = new Font("Segoe UI", 14);
        private readonly Label result = new Label(), memoryText = new Label(), heading = new Label();
        private readonly ListBox history = new ListBox();
        private readonly Label historyTitle = new Label(), empty = new Label();
        private readonly KeyButton clear = new KeyButton(), theme = new KeyButton();
        private readonly Panel screen = new Panel();
        private bool degrees = true, light, committed;
        private double answer, expressionAnswer;
        private double? memory;
        private string answerText = "0";
        private Color accent, muted, ink;

        private class Entry
        {
            public string Formula, Value;
            public bool Degrees;
            public double Previous;
            public override string ToString() { return (Degrees ? "DEG   " : "RAD   ") + Formula + " = " + Value; }
        }

        public ScientificForm()
        {
            Text = "Kiraz  •  Bilimsel v2.0.0";
            ClientSize = new Size(674, 572);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Icon = Icon.ExtractAssociatedIcon(typeof(ScientificForm).Assembly.Location);
            light = true;
            var logo = new CherryMark();
            logo.SetBounds(18, 6, 44, 44);
            Controls.Add(logo);
            DoubleBuffered = true;
            AddLabel(heading, "Kiraz", 64, 7, 90, 42, 12);
            heading.Font = new Font("Georgia", 20, FontStyle.Bold | FontStyle.Italic);
            AddKey("♥", 301, 14, 56, 34, 14);
            Controls["♥"].AccessibleName = "Sana bir not";
            AddKey("DEG", 158, 14, 64, 34, 10);
            AddKey("RAD", 224, 14, 64, 34, 10);
            AddKey("Klasik", 370, 14, 80, 34, 10);
            AddKey("Açık tema", 454, 14, 94, 34, 10, theme);
            AddKey("Geçmiş", 552, 14, 102, 34, 10);

            screen.SetBounds(20, 60, 634, 118);
            Controls.Add(screen);
            editor.Name = "Expression";
            editor.AccessibleName = "İşlem satırı";
            editor.Font = new Font("Segoe UI", 20);
            editor.MaxLength = 256;
            editor.BorderStyle = BorderStyle.None;
            editor.TextAlign = HorizontalAlignment.Right;
            editor.SetBounds(14, 12, 606, 40);
            editor.TextChanged += delegate
            {
                if (editor.TextLength == 0) expressionAnswer = answer;
                committed = false;
                Preview();
            };
            editor.KeyPress += delegate(object sender, KeyPressEventArgs e) {
                if (e.KeyChar == '=') { e.Handled = true; Press("="); }
                else if (committed && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                    Insert(e.KeyChar.ToString());
                }
            };
            editor.MouseDown += delegate { committed = false; };
            editor.KeyDown += delegate(object sender, KeyEventArgs e) {
                if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right || e.KeyCode == Keys.Home ||
                    e.KeyCode == Keys.End || e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete || e.Control)
                    committed = false;
            };
            screen.Controls.Add(editor);
            result.Name = "Result";
            AddLabel(result, "", 12, 51, 608, 60, 28);
            result.TextAlign = ContentAlignment.MiddleRight;
            screen.Controls.Add(result);

            AddLabel(memoryText, "Hafıza boş", 20, 187, 268, 36, 10);
            string[] mem = { "MC", "MR", "M+", "M−" };
            for (int i = 0; i < 4; i++) AddKey(mem[i], 295 + i*91, 186, 86, 37, 11);
            string[] keys = {
                "(", ")", "x!", "√", "%", "⌫", "C",
                "sin", "cos", "tan", "7", "8", "9", "÷",
                "ln", "log", "xʸ", "4", "5", "6", "×",
                "π", "e", "x²", "1", "2", "3", "−",
                "Ans", "1/x", "±", "0", ",", "=", "+"
            };
            for (int i = 0; i < keys.Length; i++)
                AddKey(keys[i], 20 + i%7*91, 234 + i/7*64, 87, 59, keys[i].Length > 1 ? 15 : 19);

            AddLabel(historyTitle, "İŞLEM GEÇMİŞİ", 685, 14, 250, 34, 11);
            historyTitle.Font = new Font("Georgia", 14, FontStyle.Italic);
            historyTitle.Text = "İşlem geçmişi";
            history.SetBounds(686, 60, 255, 438);
            history.Name = "History";
            history.IntegralHeight = false;
            history.BorderStyle = BorderStyle.None;
            history.DrawMode = DrawMode.OwnerDrawFixed;
            history.ItemHeight = 73;
            history.DrawItem += DrawEntry;
            history.AccessibleName = "İşlemi düzenlemek için çift tıkla";
            history.Font = new Font("Segoe UI", 12);
            history.DoubleClick += delegate { Restore(); };
            history.KeyDown += delegate(object sender, KeyEventArgs e) {
                if (e.KeyCode == Keys.Enter) { Restore(); e.SuppressKeyPress = true; }
            };
            Controls.Add(history);
            AddLabel(empty, "Henüz işlem yok", 692, 216, 240, 40, 11);
            empty.TextAlign = ContentAlignment.MiddleCenter;
            AddKey("Geçmişi temizle", 686, 511, 255, 40, 10, clear);
            HistoryVisibility();
            PaintTheme();
            Preview();
            Shown += delegate { editor.Focus(); };
        }

        private void AddLabel(Label l, string text, int x, int y, int w, int h, int size)
        {
            l.Text = text;
            l.Font = new Font("Segoe UI", size);
            l.SetBounds(x,y,w,h);
            l.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(l);
        }

        private void AddKey(string key, int x, int y, int w, int h, int size, KeyButton button = null)
        {
            var b = button ?? new KeyButton();
            b.TabStop = true;
            b.Text = key;
            b.Name = key;
            b.SetBounds(x,y,w,h);
            b.Font = new Font(key == "⌫" ? "Segoe UI Symbol" : "Segoe UI", size);
            b.Click += delegate { Press(key); };
            Controls.Add(b);
        }

        private void PaintTheme()
        {
            BackColor = light ? Artwork.Ink("FFDFEB") : Artwork.Ink("30162A");
            ink = light ? Artwork.Ink("542239") : Color.White;
            muted = light ? Artwork.Ink("86435F") : Artwork.Ink("EAB9D5");
            accent = light ? Artwork.Ink("BA1955") : Artwork.Ink("FF98BF");
            Color normal = light ? Color.White : Artwork.Ink("56304B");
            Color science = light ? Artwork.Ink("F7C5DE") : Artwork.Ink("733A60");
            Color action = light ? Artwork.Ink("FFB0CE") : Artwork.Ink("7A2C54");
            screen.BackColor = editor.BackColor = history.BackColor = light ? Artwork.Ink("FFFAFC") : Artwork.Ink("36182C");
            editor.ForeColor = history.ForeColor = ink;
            heading.ForeColor = historyTitle.ForeColor = accent;
            memoryText.ForeColor = empty.ForeColor = muted;
            theme.Text = light ? "Gece" : "Gündüz";
            foreach (Control control in Controls)
            {
                var b = control as KeyButton;
                if (b == null) continue;
                b.ForeColor = ink;
                b.Fill = normal;
                if (b.Top >= 234 && (b.Left < 292 || b.Top == 234))
                {
                    b.Fill = science;
                    b.ForeColor = light ? Artwork.Ink("772051") : Artwork.Ink("FFE1F2");
                }
                if ("+−×÷".Contains(b.Text)) { b.Fill = action; b.ForeColor = accent; }
                if (b.Text == "=" || b.Text == (degrees ? "DEG" : "RAD"))
                { b.Fill = accent; b.ForeColor = light ? Color.White : BackColor; }
                if (b.Text == "♥" || b.Text.StartsWith("M")) b.ForeColor = accent;
                if (b.Text == "C") b.ForeColor = light ? Color.Firebrick : Color.LightSalmon;
            }
            Invalidate(true);
        }

        private void DrawEntry(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var item = (Entry)history.Items[e.Index];
            var row = e.Bounds;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            using (var brush = new SolidBrush(selected ? (light ? Artwork.Ink("FFD5E5") : Artwork.Ink("68334E")) : history.BackColor))
                e.Graphics.FillRectangle(brush, row);
            var flags = TextFormatFlags.Right | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            using (var small = new Font("Segoe UI", 10))
            using (var big = new Font("Segoe UI", 14))
            {
                var rect = new Rectangle(8,row.Top+8,row.Width-16,24);
                TextRenderer.DrawText(e.Graphics,(item.Degrees ? "DEG   " : "RAD   ") + item.Formula,small,rect,muted,flags);
                rect.Y += 24;
                rect.Height = 32;
                TextRenderer.DrawText(e.Graphics,item.Value,item.Value.Length > 16 ? small : big,rect,accent,flags);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                answerFont.Dispose();
                errorFont.Dispose();
            }
            base.Dispose(disposing);
        }

        private void HistoryVisibility()
        {
            clear.Visible = history.Visible = history.Items.Count > 0;
            empty.Visible = history.Items.Count == 0;
        }

        private void Restore()
        {
            var entry = history.SelectedItem as Entry;
            if (entry == null) return;
            degrees = entry.Degrees;
            expressionAnswer = entry.Previous;
            editor.Text = entry.Formula;
            committed = false;
            PaintTheme();
            Preview();
            editor.Focus();
            editor.SelectAll();
        }

        private void ShowValue(string value, bool error)
        {
            result.ForeColor = error ? (light ? Color.Firebrick : Color.LightSalmon) : accent;
            result.Font = error ? errorFont : answerFont;
            result.Text = value;
        }

        private void Preview()
        {
            if (editor.TextLength == 0) { ShowValue("0", false); return; }
            try { ShowValue(ExpressionParser.Format(ExpressionParser.Evaluate(editor.Text, degrees, expressionAnswer)), false); }
            catch (FormatException) { ShowValue("", false); }
            catch (ArithmeticException ex) { ShowValue(ex.Message, true); }
        }

        private void Insert(string key)
        {
            if (committed)
            {
                bool chain = "+-−*/×÷^%²!".Contains(key) || key == "xʸ" || key == "x²" || key == "x!";
                bool wrap = IsFunction(key) || key == "±";
                expressionAnswer = answer;
                editor.Text = chain || wrap ? (answer < 0 ? "(" + answerText + ")" : answerText) : "";
                if (wrap) editor.SelectAll();
                else editor.Select(editor.TextLength, 0);
                committed = false;
            }
            if (editor.TextLength == 0) expressionAnswer = answer;
            string selected = editor.SelectedText;
            string token = key;
            bool inside = false;
            if (IsFunction(key) || key == "±")
            {
                string prefix = key == "1/x" ? "1/" : key == "±" ? "-" : key;
                if (selected.Length == 0 && key == "±" && editor.TextLength > 0)
                {
                    editor.SelectAll();
                    selected = editor.SelectedText;
                }
                token = prefix + "(" + selected + ")";
                inside = selected.Length == 0;
            }
            else if (key == "xʸ") token = "^";
            else if (key == "x²") token = "²";
            else if (key == "x!") token = "!";
            else if (key == ")" && editor.SelectionLength == 0 && editor.SelectionStart < editor.TextLength &&
                editor.Text[editor.SelectionStart] == ')')
            { editor.SelectionStart++; return; }
            if (editor.TextLength - editor.SelectionLength + token.Length > editor.MaxLength) return;
            if (selected.Length > 0 && (key == "x²" || key == "x!" || key == "xʸ"))
                token = "(" + selected + ")" + token;
            editor.SelectedText = token;
            if (inside) editor.SelectionStart--;
            editor.ScrollToCaret();
        }

        private static bool IsFunction(string key)
        {
            return key == "sin" || key == "cos" || key == "tan" || key == "√" ||
                key == "ln" || key == "log" || key == "1/x";
        }

        private void Press(string key)
        {
            editor.Focus();
            switch (key)
            {
                case "♥": CalculatorForm.ShowNote(this,accent); return;
                case "Klasik": new CalculatorForm().Show(this); return;
                case "Açık tema": PaintThemeAfterToggle(); return;
                case "Geçmiş": ClientSize = new Size(ClientSize.Width == 674 ? 960 : 674, 572); return;
                case "Geçmişi temizle": history.Items.Clear(); HistoryVisibility(); return;
                case "DEG": case "RAD": degrees = key == "DEG"; PaintTheme(); committed = false; Preview(); return;
                case "C": expressionAnswer = answer; editor.Clear(); committed = false; Preview(); return;
                case "⌫":
                    if (editor.SelectionLength == 0 && editor.SelectionStart > 0)
                        editor.Select(editor.SelectionStart-1,1);
                    editor.SelectedText = "";
                    committed = false;
                    return;
                case "MC": memory = null; memoryText.Text = "Hafıza boş"; return;
                case "MR":
                    if (memory.HasValue) Insert(ExpressionParser.Format(memory.Value));
                    return;
                case "M+": case "M−": case "=":
                    if (editor.TextLength == 0 || committed && key == "=") return;
                    try
                    {
                        double value = committed ? answer : ExpressionParser.Evaluate(editor.Text, degrees, expressionAnswer);
                        string text = ExpressionParser.Format(value);
                        if (key == "=")
                        {
                            history.Items.Insert(0,new Entry { Formula = editor.Text, Value = text, Degrees = degrees, Previous = expressionAnswer });
                            history.TopIndex = 0;
                            HistoryVisibility();
                            answer = value;
                            answerText = text;
                        }
                        else
                        {
                            double next = (memory ?? 0) + (key == "M+" ? value : -value);
                            if (double.IsInfinity(next)) throw new ArithmeticException("Hafıza sınırı aşıldı");
                            memory = next;
                            memoryText.Text = "M   " + ExpressionParser.Format(next);
                            answer = value;
                            answerText = text;
                        }
                        ShowValue(text,false);
                        committed = true;
                    }
                    catch (FormatException ex) { ShowValue(ex.Message,true); }
                    catch (ArithmeticException ex) { ShowValue(ex.Message,true); }
                    return;
                default: Insert(key); return;
            }
        }

        private void PaintThemeAfterToggle()
        {
            light = !light;
            PaintTheme();
            if (committed) ShowValue(answerText,false);
            else Preview();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && editor.Focused) { Press("="); return true; }
            if (keyData == Keys.Escape) { Press("C"); return true; }
            if (keyData == (Keys.Control | Keys.T)) { PaintThemeAfterToggle(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
