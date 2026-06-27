using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CyberClubV2
{
    public static class DarkTheme
    {
        public static readonly Color BgDark  = Color.FromArgb(15, 15, 26);
        public static readonly Color BgCard  = Color.FromArgb(26, 26, 46);
        public static readonly Color BgInput = Color.FromArgb(35, 35, 60);
        public static readonly Color BgHover = Color.FromArgb(45, 45, 75);

        public static readonly Color AccentPurple      = Color.FromArgb(124, 58, 237);
        public static readonly Color AccentPurpleLight = Color.FromArgb(167, 139, 250);
        public static readonly Color AccentNeonGreen   = Color.FromArgb(6, 255, 165);
        public static readonly Color AccentCyan        = Color.FromArgb(6, 182, 212);
        public static readonly Color AccentPink        = Color.FromArgb(236, 72, 153);
        public static readonly Color AccentOrange      = Color.FromArgb(251, 146, 60);
        public static readonly Color AccentRed         = Color.FromArgb(239, 68, 68);

        public static readonly Color TextPrimary   = Color.FromArgb(226, 232, 240);
        public static readonly Color TextSecondary = Color.FromArgb(148, 163, 184);
        public static readonly Color TextDim       = Color.FromArgb(100, 116, 139);
        public static readonly Color BorderColor   = Color.FromArgb(55, 55, 90);

        public static void StyleTextBox(TextBox textBox)
        {
            textBox.BackColor = BgInput;
            textBox.ForeColor = TextPrimary;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = new Font("Segoe UI", 11F);
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            grid.BackgroundColor = BgDark;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = BorderColor;
            grid.EnableHeadersVisualStyles = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ScrollBars = ScrollBars.Both;

            grid.ColumnHeadersHeight = 46;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor = AccentPurple;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = AccentPurple;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            grid.DefaultCellStyle.BackColor = BgCard;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(55, 48, 120);
            grid.DefaultCellStyle.SelectionForeColor = AccentNeonGreen;
            grid.DefaultCellStyle.Padding = new Padding(4);
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 54);
            grid.RowTemplate.Height = 38;
        }

        public static void ApplyGradientButton(Button btn, Color colorLeft, Color colorRight)
        {
            Color hoverLeft = ControlPaint.Light(colorLeft, 0.15f);
            Color hoverRight = ControlPaint.Light(colorRight, 0.15f);
            bool isHovered = false;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = colorLeft;
            btn.FlatAppearance.MouseOverBackColor = colorLeft;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.TabStop = false;
            btn.UseVisualStyleBackColor = false;

            btn.Paint += (sender, e) =>
            {
                Rectangle rect = btn.ClientRectangle;
                Color parentColor = btn.Parent != null ? btn.Parent.BackColor : BgDark;
                e.Graphics.Clear(parentColor);

                Color c1 = isHovered ? hoverLeft : colorLeft;
                Color c2 = isHovered ? hoverRight : colorRight;

                using (LinearGradientBrush brush = new LinearGradientBrush(rect, c1, c2, LinearGradientMode.Horizontal))
                using (GraphicsPath path = MakeRoundedRect(new Rectangle(0, 0, rect.Width - 1, rect.Height - 1), 12))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }

                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, rect, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            btn.MouseEnter += (s, e) => { isHovered = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { isHovered = false; btn.Invalidate(); };
        }

        public static GraphicsPath MakeRoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void DrawGlow(Graphics g, Rectangle rect, Color glowColor, int glowSize)
        {
            for (int i = glowSize; i > 0; i--)
            {
                int alpha = (int)(40.0 * (glowSize - i) / glowSize);
                using (Pen pen = new Pen(Color.FromArgb(alpha, glowColor), 2))
                using (GraphicsPath path = MakeRoundedRect(new Rectangle(rect.X - i, rect.Y - i, rect.Width + 2 * i, rect.Height + 2 * i), 12 + i))
                    g.DrawPath(pen, path);
            }
        }
    }
}
