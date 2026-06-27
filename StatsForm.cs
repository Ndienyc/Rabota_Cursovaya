using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class StatsForm : Form
    {
        private const int CardX = 25;
        private const int CardY = 20;
        private const int CardW = 220;
        private const int CardH = 95;
        private const int CardGap = 15;

        public StatsForm()
        {
            InitializeComponent();

            DarkTheme.ApplyGradientButton(btnRefresh,
                DarkTheme.AccentPink, Color.FromArgb(120, 20, 60));

            Load += (s, e) => LoadAllStats();
        }

        /// <summary>
        /// Загружает статистику.
        /// В этой версии нет статистики по зонам и нет топа пользователя.
        /// </summary>
        private void LoadAllStats()
        {
            panelContent.Controls.Clear();

            LoadCounters();
            LoadTopComputer();
        }

        /// <summary>
        /// Основные показатели клуба.
        /// </summary>
        private void LoadCounters()
        {
            try
            {
                string totalUsers;
                string totalBookings;
                string totalRevenue;
                string activeSessions;
                string avgCheck;

                using (OleDbConnection authConn = DatabaseHelper.GetAuthConnection())
                {
                    totalUsers = DatabaseHelper.ExecuteScalar(authConn,
                        "SELECT COUNT(*) FROM Users")?.ToString() ?? "0";
                }

                using (OleDbConnection mainConn = DatabaseHelper.GetMainConnection())
                {
                    totalBookings = DatabaseHelper.ExecuteScalar(mainConn,
                        "SELECT COUNT(*) FROM Bookings")?.ToString() ?? "0";

                    object revenueValue = DatabaseHelper.ExecuteScalar(mainConn,
                        "SELECT SUM(Amount) FROM Payments");

                    totalRevenue = revenueValue != null && revenueValue != DBNull.Value
                        ? Convert.ToDecimal(revenueValue).ToString("N0")
                        : "0";

                    activeSessions = DatabaseHelper.ExecuteScalar(mainConn,
                        "SELECT COUNT(*) FROM Bookings WHERE [Status]='Active'")?.ToString() ?? "0";

                    object avgValue = DatabaseHelper.ExecuteScalar(mainConn,
                        "SELECT AVG(TotalCost) FROM Bookings WHERE [Status]='Completed' AND TotalCost IS NOT NULL");

                    avgCheck = avgValue != null && avgValue != DBNull.Value
                        ? Convert.ToDecimal(avgValue).ToString("N0")
                        : "0";
                }

                var cards = new[]
                {
                    (Title: "Пользователей",       Value: totalUsers,     Color: DarkTheme.AccentPurple),
                    (Title: "Всего бронирований", Value: totalBookings,  Color: DarkTheme.AccentCyan),
                    (Title: "Доход, руб",         Value: totalRevenue,   Color: DarkTheme.AccentNeonGreen),
                    (Title: "Активных сейчас",    Value: activeSessions, Color: DarkTheme.AccentOrange),
                    (Title: "Средний чек, руб",   Value: avgCheck,       Color: DarkTheme.AccentPink),
                };

                for (int i = 0; i < cards.Length; i++)
                {
                    int col = i % 3;
                    int row = i / 3;

                    int x = CardX + col * (CardW + CardGap);
                    int y = CardY + row * (CardH + CardGap);

                    Panel card = CreateStatCard(cards[i].Title, cards[i].Value, cards[i].Color, x, y);
                    panelContent.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки счётчиков:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Показывает самый популярный компьютер по количеству бронирований.
        /// </summary>
        private void LoadTopComputer()
        {
            try
            {
                string topComputerText = "нет данных";

                using (OleDbConnection mainConn = DatabaseHelper.GetMainConnection())
                {
                    DataTable topComputerTable = DatabaseHelper.ExecuteQuery(mainConn,
                        @"SELECT TOP 1 co.ComputerName, COUNT(b.BookingID) AS BookCount
                          FROM Bookings b
                          INNER JOIN Computers co ON b.ComputerID = co.ComputerID
                          GROUP BY co.ComputerName
                          ORDER BY COUNT(b.BookingID) DESC");

                    if (topComputerTable.Rows.Count > 0)
                    {
                        topComputerText =
                            $"{topComputerTable.Rows[0]["ComputerName"]}  " +
                            $"({topComputerTable.Rows[0]["BookCount"]} брони)";
                    }
                }

                int widgetY = CardY + 2 * (CardH + CardGap) + 20;

                Panel topComputerPanel = CreateWideCard(
                    "Топ ПК", topComputerText,
                    Color.FromArgb(79, 70, 229),
                    CardX, widgetY, 690, 75);

                panelContent.Controls.Add(topComputerPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки топ ПК:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateStatCard(string title, string value, Color accent, int x, int y)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(CardW, CardH),
                BackColor = Color.Transparent
            };

            card.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = new Rectangle(0, 0, CardW - 1, CardH - 1);

                using (SolidBrush bg = new SolidBrush(DarkTheme.BgCard))
                using (GraphicsPath path = DarkTheme.MakeRoundedRect(rect, 12))
                    g.FillPath(bg, path);

                using (SolidBrush topBrush = new SolidBrush(accent))
                    g.FillRectangle(topBrush, 0, 0, CardW - 1, 4);

                using (Pen pen = new Pen(DarkTheme.BorderColor, 1))
                using (GraphicsPath path = DarkTheme.MakeRoundedRect(rect, 12))
                    g.DrawPath(pen, path);

                TextRenderer.DrawText(g, title,
                    new Font("Segoe UI", 9F),
                    new Rectangle(12, 10, CardW - 24, 22),
                    DarkTheme.TextSecondary,
                    TextFormatFlags.Left);

                TextRenderer.DrawText(g, value,
                    new Font("Segoe UI", 19F, FontStyle.Bold),
                    new Rectangle(12, 36, CardW - 24, 48),
                    accent,
                    TextFormatFlags.Left);
            };

            return card;
        }

        private Panel CreateWideCard(string title, string value, Color accent, int x, int y, int w, int h)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = Color.Transparent
            };

            card.Paint += (s, e) =>
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = new Rectangle(0, 0, w - 1, h - 1);

                using (SolidBrush bg = new SolidBrush(DarkTheme.BgCard))
                using (GraphicsPath path = DarkTheme.MakeRoundedRect(rect, 12))
                    g.FillPath(bg, path);

                using (SolidBrush topBrush = new SolidBrush(accent))
                    g.FillRectangle(topBrush, 0, 0, w - 1, 4);

                using (Pen pen = new Pen(DarkTheme.BorderColor, 1))
                using (GraphicsPath path = DarkTheme.MakeRoundedRect(rect, 12))
                    g.DrawPath(pen, path);

                TextRenderer.DrawText(g, title,
                    new Font("Segoe UI", 9F),
                    new Rectangle(12, 8, w - 24, 20),
                    DarkTheme.TextSecondary,
                    TextFormatFlags.Left);

                TextRenderer.DrawText(g, value,
                    new Font("Segoe UI", 13F, FontStyle.Bold),
                    new Rectangle(12, 34, w - 24, 32),
                    accent,
                    TextFormatFlags.Left);
            };

            return card;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllStats();
        }
    }
}
