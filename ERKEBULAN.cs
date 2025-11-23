using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Erkebulan
{
    public partial class Form1 : Form
    {
        private Size originalFormSize;
        private Dictionary<Control, Rectangle>
            originalAbsBounds = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float>
            originalFontSizes = new Dictionary<Control, float>();

        private float bmiValue = 0;
        private const float bmiMax = 40f;
        public Form1()
        {
            InitializeComponent();

            cbxGender.Items.Clear();
            cbxGender.Items.Add("Мужской");
            cbxGender.Items.Add("Женский");
            cbxGender.DropDownStyle = ComboBoxStyle.DropDownList;

            this.BackColor = Color.FromArgb(245, 247, 250);

            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(60, 60, 100);

            Color textColor = Color.FromArgb(50, 50, 80);

            lblHeight.ForeColor = textColor;
            lblWeight.ForeColor = textColor;
            lblAge.ForeColor = textColor;
            lblGender.ForeColor = textColor;
            lblResult.ForeColor = Color.Black;

            lblAdvice.ForeColor = Color.Black;
            lblAdvice.MaximumSize = new Size(350, 0);
            lblAdvice.AutoSize = true;

            StyleButton(btnCalculate, Color.MediumSeaGreen);
            StyleButton(btnClear, Color.DarkOrange);
            StyleButton(btnExit, Color.Crimson);

            btnCalculate.Click += btnCalculate_Click;
            btnClear.Click += btnClear_Click;
            btnExit.Click += btnExit_Click;

            CaptureOriginalLayout();
            this.Resize += Form1_Resize;

            this.DoubleBuffered = true;
        }

        private void StyleButton(Button b, Color bg)
        {
            b.BackColor = bg;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
        }

        private void CaptureOriginalLayout()
        {
            originalAbsBounds.Clear();
            originalFontSizes.Clear();

            originalFormSize = this.ClientSize;

            foreach (Control c in GetAllControls(this))
            {
                Rectangle abs = GetAbsoluteBounds(c);
                originalAbsBounds[c] = abs;
                originalFontSizes[c] = c.Font?.Size ?? 9f;
            }
        }

        private IEnumerable<Control> GetAllControls(Control parent)
        {
            var stack = new Stack<Control>();
            stack.Push(parent);
            while (stack.Count > 0)
            {
                var cur = stack.Pop();
                foreach (Control child in cur.Controls)
                {
                    yield return child;
                    stack.Push(child);
                }
            }
        }

        private Rectangle GetAbsoluteBounds(Control ctrl)
        {
            Point topLeft = new Point(0, 0);
            Control cur = ctrl;
            while (cur != null && cur != this)
            {
                topLeft.Offset(cur.Location);
                cur = cur.Parent;
            }
            return new Rectangle(topLeft, ctrl.Size);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (originalFormSize.Width == 0) return;

            float scaleX = (float)this.ClientSize.Width / originalFormSize.Width;
            float scaleY = (float)this.ClientSize.Height / originalFormSize.Height;
            float scaleFont = Math.Min(scaleX, scaleY);

            foreach (var kv in originalAbsBounds)
            {
                Control ctrl = kv.Key;
                Rectangle origAbs = kv.Value;

                Rectangle newAbs = new Rectangle(
                    (int)(origAbs.X * scaleX),
                    (int)(origAbs.Y * scaleY),
                    Math.Max(8, (int)(origAbs.Width * scaleX)),
                    Math.Max(8, (int)(origAbs.Height * scaleY))
                );

                if (ctrl.Parent == this)
                    ctrl.Location = new Point(newAbs.X, newAbs.Y);
                else
                {
                    Rectangle parentAbs = GetAbsoluteBounds(ctrl.Parent);
                    ctrl.Location = new Point(newAbs.X - parentAbs.X, 
                        newAbs.Y - parentAbs.Y);
                }

                ctrl.Size = newAbs.Size;

                if (originalFontSizes.TryGetValue(ctrl, out float origSize))
                {
                    float newFontSize = Math.Max(6f, origSize * scaleFont);
                    ctrl.Font = new Font(ctrl.Font.FontFamily, 
                        newFontSize, ctrl.Font.Style);
                }

            }

            this.Invalidate();
        }

        // ------------------------------------
        //  ИМТ КНОПКА РАССЧЁТ
        // ------------------------------------

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string heightText = (txtHeight?.Text ?? "").Trim().Replace(',', '.');
            string weightText = (txtWeight?.Text ?? "").Trim().Replace(',', '.');

            if (!float.TryParse(heightText, NumberStyles.Float, 
                CultureInfo.InvariantCulture, out float heightCm) ||
                !float.TryParse(weightText, NumberStyles.Float, 
                CultureInfo.InvariantCulture, out float weightKg))
            {
                MessageBox.Show("Введите корректные числа.", "Ошибка");
                return;
            }

            if (heightCm <= 0 || weightKg <= 0)
            {
                MessageBox.Show("Рост и вес должны быть больше нуля.", "Ошибка");
                return;
            }

            float h = heightCm / 100f;
            float bmi = weightKg / (h * h);

            bmiValue = bmi;
            this.Invalidate();

            string gender = cbxGender.SelectedItem?.ToString() ?? "";

            string category, advice;
            Color color;

            if (bmi < 18.5f)
            {
                category = "Недостаток веса";
                advice = "Вам рекомендуется увеличить питание и " +
                    "добавить силовые упражнения.";
                color = Color.Orange;
            }
            else if (bmi < 25f)
            {
                category = "Норма";
                advice = "Ваш вес в норме. Продолжайте поддерживать " +
                    "активный образ жизни.";
                color = Color.Green;
            }
            else if (bmi < 30f)
            {
                category = "Избыточный вес";
                advice = "Рекомендуется снизить калорийность и добавить кардио.";
                color = Color.DarkOrange;
            }
            else
            {
                category = "Ожирение";
                advice = "Рекомендуется консультация врача и " +
                    "составление плана питания.";
                color = Color.Red;
            }

            lblResult.Text = $"Ваш ИМТ: {bmi:F1} — {category}";
            lblResult.ForeColor = color;

            lblAdvice.Text = "Рекомендации:\n" + advice;
            lblAdvice.ForeColor = color;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHeight.Clear();
            txtWeight.Clear();
            txtAge.Clear();
            cbxGender.SelectedIndex = -1;

            lblResult.Text = "Ваш ИМТ:";
            lblAdvice.Text = "Рекомендации:";
            lblAdvice.ForeColor = Color.Black;

            bmiValue = 0;
            this.Invalidate();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            DrawBmiCircle(e.Graphics);
        }

        private void DrawBmiCircle(Graphics g)
        {
            int size = Math.Min(this.ClientSize.Width, this.ClientSize.Height) / 3;
            size = Math.Max(300, size);

            int margin = Math.Max(20, this.ClientSize.Width / 60);
            int rightHalfStart = this.ClientSize.Width / 2;
            int centerRightX = (rightHalfStart + this.ClientSize.Width) / 2;

            int x = centerRightX - size / 2;
            x = Math.Min(x, this.ClientSize.Width - size - margin);
            x = Math.Max(x, rightHalfStart + margin);

            int y = (this.ClientSize.Height - size) / 2;

            Rectangle rect = new Rectangle(x, y, size, size);

            using (Pen bg = new Pen(Color.LightGray, 15))
                g.DrawArc(bg, rect, 0, 360);

            float sweep = (bmiValue / bmiMax) * 360f;
            using (Pen p = new Pen(GetBmiColor(bmiValue), 15))
                g.DrawArc(p, rect, -90, sweep);

            using (Font f = new Font("Segoe UI", 16, FontStyle.Bold))
            using (StringFormat sf = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                g.DrawString(bmiValue.ToString("0.0"), f, Brushes.Black, rect, sf);
            }
        }

        private Color GetBmiColor(float v)
        {
            if (v < 18.5f) return Color.Orange;
            if (v < 25f) return Color.Green;
            if (v < 30f) return Color.DarkOrange;
            return Color.Red;
        }
    }
}
