using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CyberClub
{
    public static class DarkTheme
    {
        public static readonly Color BgDark  = Color.FromArgb(15, 15, 26);
        public static readonly Color BgCard  = Color.FromArgb(26, 26, 46);
        public static readonly Color BgInput = Color.FromArgb(35, 35, 60);
        public static readonly Color BgHover = Color.FromArgb(45, 45, 75);

        public static readonly Color Purple      = Color.FromArgb(124, 58, 237);
        public static readonly Color PurpleLight = Color.FromArgb(167, 139, 250);
        public static readonly Color NeonGreen   = Color.FromArgb(6, 255, 165);
        public static readonly Color Cyan        = Color.FromArgb(6, 182, 212);
        public static readonly Color Pink        = Color.FromArgb(236, 72, 153);
        public static readonly Color Orange      = Color.FromArgb(251, 146, 60);
        public static readonly Color Red         = Color.FromArgb(239, 68, 68);

        public static readonly Color TextMain = Color.FromArgb(226, 232, 240);
        public static readonly Color TextSub  = Color.FromArgb(148, 163, 184);
        public static readonly Color TextDim  = Color.FromArgb(100, 116, 139);
        public static readonly Color Border   = Color.FromArgb(55, 55, 90);

        public static void StyleGrid(DataGridView g)
        {
            g.BackgroundColor = BgDark;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Border;
            g.EnableHeadersVisualStyles = false;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.ReadOnly = true;
            g.MultiSelect = false;
            g.RowHeadersVisible = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.ScrollBars = ScrollBars.Both;

            g.ColumnHeadersHeight = 46;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersDefaultCellStyle.BackColor = Purple;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Purple;
            g.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            g.DefaultCellStyle.BackColor = BgCard;
            g.DefaultCellStyle.ForeColor = TextMain;
            g.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(55, 48, 120);
            g.DefaultCellStyle.SelectionForeColor = NeonGreen;
            g.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 54);
            g.RowTemplate.Height = 38;
        }

        public static void ApplyGradient(Button btn, Color c1, Color c2)
        {
            Color h1 = ControlPaint.Light(c1, 0.15f);
            Color h2 = ControlPaint.Light(c2, 0.15f);
            bool hover = false;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseDownBackColor = c1;
            btn.FlatAppearance.MouseOverBackColor = c1;
            btn.ForeColor = Color.White;
            btn.Cursor = Cursors.Hand;
            btn.TabStop = false;
            btn.UseVisualStyleBackColor = false;

            btn.Paint += (s, e) =>
            {
                Rectangle rect = btn.ClientRectangle;
                Color parentColor = btn.Parent != null ? btn.Parent.BackColor : BgDark;
                e.Graphics.Clear(parentColor);

                using (LinearGradientBrush brush = new LinearGradientBrush(rect, hover ? h1 : c1, hover ? h2 : c2, LinearGradientMode.Horizontal))
                using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, rect.Width - 1, rect.Height - 1), 12))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }

                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, rect, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            btn.MouseEnter += (s, e) => { hover = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { hover = false; btn.Invalidate(); };
        }

        public static GraphicsPath RoundedRect(Rectangle b, int r)
        {
            int d = r * 2;
            GraphicsPath p = new GraphicsPath();
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void DrawGlow(Graphics g, Rectangle rect, Color color, int size)
        {
            for (int i = size; i > 0; i--)
            {
                int alpha = (int)(40.0 * (size - i) / size);
                using (Pen pen = new Pen(Color.FromArgb(alpha, color), 2))
                using (GraphicsPath path = RoundedRect(new Rectangle(rect.X - i, rect.Y - i, rect.Width + 2 * i, rect.Height + 2 * i), 12 + i))
                    g.DrawPath(pen, path);
            }
        }
    }
}
