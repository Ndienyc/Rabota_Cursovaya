using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class BookComputerForm : Form
    {
        // Параметр оставлен для совместимости со старым кодом.
        // Зон больше нет, поэтому фильтр не используется.
        private readonly string _zoneFilter;

        public BookComputerForm(string zoneFilter)
        {
            InitializeComponent();
            _zoneFilter = zoneFilter;
            DarkTheme.StyleDataGridView(dgvComputers);
            DarkTheme.ApplyGradientButton(btnBook, DarkTheme.AccentPurple, DarkTheme.AccentNeonGreen);

            lblTitle.Text = "Забронировать ПК";
            lblSubtitle.Text = "Выберите свободный компьютер";

            Load += (s, e) => LoadComputers();
        }

        private void LoadComputers()
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    DataTable computers = DatabaseHelper.ExecuteQuery(conn,
                        @"SELECT ComputerID, ComputerName, Specs, PricePerHour
                          FROM Computers
                          WHERE [Status] = 'Available'
                          ORDER BY ComputerName");

                    dgvComputers.DataSource = computers;
                    RenameColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ПК:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenameColumns()
        {
            if (dgvComputers.Columns.Contains("ComputerID")) dgvComputers.Columns["ComputerID"].Visible = false;
            if (dgvComputers.Columns.Contains("ComputerName")) dgvComputers.Columns["ComputerName"].HeaderText = "ПК";
            if (dgvComputers.Columns.Contains("Specs")) dgvComputers.Columns["Specs"].HeaderText = "Характеристики";
            if (dgvComputers.Columns.Contains("PricePerHour")) dgvComputers.Columns["PricePerHour"].HeaderText = "Руб/ч";
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (dgvComputers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите компьютер из списка!",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selected = dgvComputers.SelectedRows[0];
            int pcId = Convert.ToInt32(selected.Cells["ComputerID"].Value);
            string pcName = selected.Cells["ComputerName"].Value.ToString();
            decimal priceH = Convert.ToDecimal(selected.Cells["PricePerHour"].Value);
            decimal priceM = priceH / 60m;

            int minutes = ShowTimeDialog(pcName, priceH, priceM);
            if (minutes <= 0) return;

            SaveBooking(pcId, pcName, minutes, priceM);
        }

        private int ShowTimeDialog(string pcName, decimal priceH, decimal priceM)
        {
            Form dlg = new Form
            {
                Text = "Выбор времени",
                Size = new Size(420, 535),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = DarkTheme.BgDark
            };

            Panel headerPanel = new Panel { Dock = DockStyle.Top, Height = 65 };
            headerPanel.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(headerPanel.ClientRectangle,
                    DarkTheme.AccentPurple, Color.FromArgb(30, 20, 80), LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(brush, headerPanel.ClientRectangle);
            };

            headerPanel.Controls.Add(new Label
            {
                Text = pcName,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Location = new Point(15, 8),
                AutoSize = true
            });

            headerPanel.Controls.Add(new Label
            {
                Text = priceH.ToString("N0") + " руб/ч",
                Font = new Font("Segoe UI", 10F),
                ForeColor = DarkTheme.AccentNeonGreen,
                BackColor = Color.Transparent,
                Location = new Point(17, 34),
                AutoSize = true
            });

            dlg.Controls.Add(new Label { Text = "Быстрый выбор:", Font = new Font("Segoe UI Semibold", 10F), ForeColor = DarkTheme.AccentPurpleLight, Location = new Point(20, 80), AutoSize = true });
            dlg.Controls.Add(new Label { Text = "Или введите своё:", Font = new Font("Segoe UI Semibold", 10F), ForeColor = DarkTheme.AccentPurpleLight, Location = new Point(20, 160), AutoSize = true });

            NumericUpDown nudHours = new NumericUpDown { Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 185), Size = new Size(100, 34), Minimum = 0, Maximum = 12, Value = 1, BackColor = DarkTheme.BgInput, ForeColor = DarkTheme.TextPrimary };
            NumericUpDown nudMinutes = new NumericUpDown { Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(200, 185), Size = new Size(100, 34), Minimum = 0, Maximum = 59, Value = 0, Increment = 5, BackColor = DarkTheme.BgInput, ForeColor = DarkTheme.TextPrimary };

            dlg.Controls.Add(new Label { Text = "часы", Font = new Font("Segoe UI", 9F), ForeColor = DarkTheme.TextDim, Location = new Point(20, 222), AutoSize = true });
            dlg.Controls.Add(new Label { Text = "минуты", Font = new Font("Segoe UI", 9F), ForeColor = DarkTheme.TextDim, Location = new Point(200, 222), AutoSize = true });
            dlg.Controls.Add(new Label { Text = "Стоимость:", Font = new Font("Segoe UI", 10F), ForeColor = DarkTheme.TextDim, Location = new Point(20, 255), AutoSize = true });

            Label lblCost = new Label { Text = priceH.ToString("N0") + " руб", Font = new Font("Segoe UI", 28F, FontStyle.Bold), ForeColor = DarkTheme.AccentNeonGreen, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(20, 278), Size = new Size(355, 55) };

            Action recalcCost = () =>
            {
                int totalMin = (int)nudHours.Value * 60 + (int)nudMinutes.Value;
                if (totalMin < 15) totalMin = 15;
                lblCost.Text = Math.Ceiling(priceM * totalMin).ToString("N0") + " руб";
            };

            nudHours.ValueChanged += (s, e) => recalcCost();
            nudMinutes.ValueChanged += (s, e) => recalcCost();

            var presets = new[] { (Text: "30м", Minutes: 30), (Text: "1ч", Minutes: 60), (Text: "2ч", Minutes: 120), (Text: "3ч", Minutes: 180), (Text: "5ч", Minutes: 300) };
            Button[] presetButtons = new Button[presets.Length];

            Action<int> highlightPreset = activeMinutes =>
            {
                for (int i = 0; i < presets.Length; i++)
                {
                    bool isActive = presets[i].Minutes == activeMinutes;
                    presetButtons[i].BackColor = isActive ? DarkTheme.AccentPurple : DarkTheme.BgCard;
                    presetButtons[i].ForeColor = isActive ? Color.White : DarkTheme.TextPrimary;
                    presetButtons[i].FlatAppearance.BorderColor = isActive ? DarkTheme.AccentNeonGreen : DarkTheme.BorderColor;
                }
            };

            for (int i = 0; i < presets.Length; i++)
            {
                int presetMinutes = presets[i].Minutes;
                Button btn = new Button { Text = presets[i].Text, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Size = new Size(63, 45), Location = new Point(20 + i * 72, 105), FlatStyle = FlatStyle.Flat, BackColor = DarkTheme.BgCard, ForeColor = DarkTheme.TextPrimary, Cursor = Cursors.Hand, TabStop = false };
                btn.FlatAppearance.BorderColor = DarkTheme.BorderColor;
                btn.FlatAppearance.BorderSize = 2;
                btn.Click += (s, e) => { nudHours.Value = presetMinutes / 60; nudMinutes.Value = presetMinutes % 60; highlightPreset(presetMinutes); };
                presetButtons[i] = btn;
                dlg.Controls.Add(btn);
            }

            nudHours.ValueChanged += (s, e) => highlightPreset((int)nudHours.Value * 60 + (int)nudMinutes.Value);
            nudMinutes.ValueChanged += (s, e) => highlightPreset((int)nudHours.Value * 60 + (int)nudMinutes.Value);
            highlightPreset(60);

            Button btnStart = new Button { Text = "Начать сеанс", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 350), Size = new Size(355, 52), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Cursor = Cursors.Hand, TabStop = false };
            DarkTheme.ApplyGradientButton(btnStart, DarkTheme.AccentPurple, DarkTheme.AccentNeonGreen);

            Button btnCancel = new Button { Text = "Отмена", Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(20, 425), Size = new Size(355, 42), FlatStyle = FlatStyle.Flat, BackColor = DarkTheme.BgCard, ForeColor = DarkTheme.TextPrimary, Cursor = Cursors.Hand, TabStop = false, UseVisualStyleBackColor = false };
            btnCancel.FlatAppearance.BorderColor = DarkTheme.BorderColor;
            btnCancel.FlatAppearance.BorderSize = 1;

            bool confirmed = false;
            btnStart.Click += (s, e) =>
            {
                int total = (int)nudHours.Value * 60 + (int)nudMinutes.Value;
                if (total < 15)
                {
                    MessageBox.Show("Минимальное время — 15 минут!", "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                confirmed = true;
                dlg.Close();
            };
            btnCancel.Click += (s, e) => dlg.Close();

            dlg.Controls.AddRange(new Control[] { headerPanel, nudHours, nudMinutes, lblCost, btnStart, btnCancel });
            dlg.ShowDialog();

            return confirmed ? (int)nudHours.Value * 60 + (int)nudMinutes.Value : 0;
        }

        private void SaveBooking(int pcId, string pcName, int minutes, decimal pricePerMinute)
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    conn.Open();

                    DatabaseHelper.ExecuteNonQuery(conn,
                        @"INSERT INTO Bookings (UserID, ComputerID, StartTime, [Status]) VALUES (?, ?, Now(), 'Active')",
                        new OleDbParameter("@uid", CurrentUser.UserID),
                        new OleDbParameter("@pc", pcId));

                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Computers SET [Status]='Occupied' WHERE ComputerID=?",
                        new OleDbParameter("@pc", pcId));

                    conn.Close();

                    decimal cost = Math.Ceiling(pricePerMinute * minutes);
                    MessageBox.Show($"Забронировано!\n\n{pcName}\n{minutes / 60}ч {minutes % 60}мин\n~{cost:N0} руб\nДо: {DateTime.Now.AddMinutes(minutes):HH:mm}",
                        "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadComputers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка бронирования:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
