using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class ZonesInfoForm : Form
    {
        public ZonesInfoForm()
        {
            InitializeComponent();

            // Применяем градиент к кнопке внизу
            DarkTheme.ApplyGradientButton(btnAllComputers,
                DarkTheme.AccentPurple, DarkTheme.AccentCyan);

            // Загружаем зоны из БД при открытии формы
            this.Load += (s, e) => LoadZones();
        }

        // Загружает зоны из БД и создаёт карточку для каждой
        private void LoadZones()
        {
            try
            {
                using (var conn = DatabaseHelper.GetMainConnection())
                {
                    // Получаем все зоны, отсортированные по цене
                    DataTable zones = DatabaseHelper.ExecuteQuery(conn,
                        "SELECT ZoneID, ZoneName, [Description], PricePerHour " +
                        "FROM Zones ORDER BY PricePerHour");

                    // Иконки для зон по порядку цены
                    string[] icons   = { "🖥️", "🎮", "👑", "📡" };
                    // Цвета акцентов для каждой карточки
                    Color[]  accents = {
                        Color.FromArgb(5,   150, 105), // зелёный — Standard
                        DarkTheme.AccentPurple,         // фиолетовый — Gaming
                        DarkTheme.AccentOrange,         // оранжевый — VIP
                        DarkTheme.AccentPink            // розовый — Stream
                    };

                    panelCards.Controls.Clear();

                    int cardW = 175, cardH = 200, gap = 12, x = 0;

                    for (int i = 0; i < zones.Rows.Count; i++)
                    {
                        DataRow zone = zones.Rows[i];

                        string zoneName  = zone["ZoneName"].ToString();
                        string desc      = zone["Description"].ToString();
                        decimal price    = Convert.ToDecimal(zone["PricePerHour"]);
                        string icon      = i < icons.Length   ? icons[i]   : "🖥️";
                        Color  accent    = i < accents.Length ? accents[i] : DarkTheme.AccentPurple;

                        // Создаём карточку и добавляем на панель
                        Panel card = CreateZoneCard(zoneName, icon, price, desc, accent, x, 0, cardW, cardH);
                        panelCards.Controls.Add(card);

                        x += cardW + gap;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки зон:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Создаёт одну карточку зоны.
        // Карточка — это Panel с кастомной отрисовкой через событие Paint.
        private Panel CreateZoneCard(string name, string icon, decimal price,
            string desc, Color accent, int x, int y, int w, int h)
        {
            bool isHovered = false;

            var card = new Panel
            {
                Location  = new Point(x, y),
                Size      = new Size(w, h),
                Cursor    = Cursors.Hand,
                BackColor = Color.Transparent
            };

            // Рисуем карточку вручную для кастомного вида
            card.Paint += (s, e) =>
            {
                Graphics g    = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect      = new Rectangle(0, 0, w - 1, h - 1);

                // Фон карточки — темнее при наведении
                using (var bgBrush = new SolidBrush(isHovered ? DarkTheme.BgHover : DarkTheme.BgCard))
                using (var path    = DarkTheme.MakeRoundedRect(rect, 14))
                    g.FillPath(bgBrush, path);

                // Цветная полоска сверху
                using (var topBrush = new SolidBrush(accent))
                    g.FillRectangle(topBrush, 0, 0, w - 1, 5);

                // Свечение при наведении
                if (isHovered)
                    DarkTheme.DrawGlow(g, rect, accent, 6);

                // Рамка — цветная при наведении, обычная в покое
                using (var pen  = new Pen(isHovered ? accent : DarkTheme.BorderColor, isHovered ? 2 : 1))
                using (var path = DarkTheme.MakeRoundedRect(rect, 14))
                    g.DrawPath(pen, path);

                // Иконка зоны
                TextRenderer.DrawText(g, icon,
                    new Font("Segoe UI", 28F),
                    new Point(w / 2 - 24, 15),
                    Color.White);

                // Название зоны
                TextRenderer.DrawText(g, name,
                    new Font("Segoe UI", 12F, FontStyle.Bold),
                    new Rectangle(0, 62, w, 22),
                    DarkTheme.TextPrimary,
                    TextFormatFlags.HorizontalCenter);

                // Цена
                TextRenderer.DrawText(g, price.ToString("N0") + " р/ч",
                    new Font("Segoe UI", 11F, FontStyle.Bold),
                    new Rectangle(0, 88, w, 22),
                    accent,
                    TextFormatFlags.HorizontalCenter);

                // Описание (первые 20 символов чтобы влезло)
                string shortDesc = desc.Length > 20 ? desc.Substring(0, 20) + "..." : desc;
                TextRenderer.DrawText(g, shortDesc,
                    new Font("Segoe UI", 8F),
                    new Rectangle(0, 118, w, 18),
                    DarkTheme.TextSecondary,
                    TextFormatFlags.HorizontalCenter);

                // Подсказка при наведении
                if (isHovered)
                    TextRenderer.DrawText(g, "▶ Нажмите для брони",
                        new Font("Segoe UI", 7.5F),
                        new Rectangle(0, 165, w, 18),
                        accent,
                        TextFormatFlags.HorizontalCenter);
            };

            // Перерисовываем карточку при наведении/уходе мыши
            card.MouseEnter += (s, e) => { isHovered = true;  card.Invalidate(); };
            card.MouseLeave += (s, e) => { isHovered = false; card.Invalidate(); };

            // По клику открываем бронирование с фильтром по этой зоне
            card.Click += (s, e) => new BookComputerForm(name).ShowDialog();

            return card;
        }

        // Кнопка "Все свободные ПК" — открываем без фильтра
        private void btnAllComputers_Click(object sender, EventArgs e)
        {
            new BookComputerForm("").ShowDialog();
        }
    }
}
