using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CyberClub
{
    public partial class BookComputerForm : Form
    {
        private readonly string _zone;

        public BookComputerForm(string zoneName)
        {
            InitializeComponent();
            _zone = zoneName;
            DarkTheme.StyleGrid(gridComputers);
            DarkTheme.ApplyGradient(btnBook, DarkTheme.Purple, DarkTheme.NeonGreen);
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
                          WHERE [Status]='Available'
                          ORDER BY ComputerName");

                    gridComputers.DataSource = computers;
                    RenameColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ПК:\n" + ex.Message);
            }
        }

        private void RenameColumns()
        {
            if (gridComputers.Columns.Contains("ComputerID")) gridComputers.Columns["ComputerID"].Visible = false;
            if (gridComputers.Columns.Contains("ComputerName")) gridComputers.Columns["ComputerName"].HeaderText = "ПК";
            if (gridComputers.Columns.Contains("Specs")) gridComputers.Columns["Specs"].HeaderText = "Характеристики";
            if (gridComputers.Columns.Contains("PricePerHour")) gridComputers.Columns["PricePerHour"].HeaderText = "Руб/ч";
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            if (gridComputers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите ПК!");
                return;
            }

            DataGridViewRow row = gridComputers.SelectedRows[0];
            int pcId = Convert.ToInt32(row.Cells["ComputerID"].Value);
            string pcName = row.Cells["ComputerName"].Value.ToString();
            decimal priceH = Convert.ToDecimal(row.Cells["PricePerHour"].Value);
            decimal priceM = priceH / 60m;

            int minutes = ShowTimeDialog(pcName, priceH, priceM);
            if (minutes <= 0) return;

            SaveBooking(pcId, pcName, minutes, priceM);
        }

        private int ShowTimeDialog(string pcName, decimal priceH, decimal priceM)
        {
            Form dlg = new Form
            {
                Text = "Время сеанса",
                Size = new Size(420, 535),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = DarkTheme.BgDark
            };

            Panel header = new Panel { Dock = DockStyle.Top, Height = 60 };
            header.Paint += (s, e) =>
            {
                using (LinearGradientBrush br = new LinearGradientBrush(header.ClientRectangle, DarkTheme.Purple, Color.FromArgb(30, 20, 80), LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(br, header.ClientRectangle);
            };
            header.Controls.Add(new Label { Text = pcName, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent, Location = new Point(15, 8), AutoSize = true });
            header.Controls.Add(new Label { Text = priceH.ToString("N0") + " руб/ч", Font = new Font("Segoe UI", 10F), ForeColor = DarkTheme.NeonGreen, BackColor = Color.Transparent, Location = new Point(17, 34), AutoSize = true });

            NumericUpDown nH = new NumericUpDown { Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 185), Size = new Size(100, 34), Minimum = 0, Maximum = 12, Value = 1, BackColor = DarkTheme.BgInput, ForeColor = DarkTheme.TextMain };
            NumericUpDown nM = new NumericUpDown { Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(200, 185), Size = new Size(100, 34), Minimum = 0, Maximum = 59, Value = 0, Increment = 5, BackColor = DarkTheme.BgInput, ForeColor = DarkTheme.TextMain };
            Label lblCost = new Label { Text = priceH.ToString("N0") + " руб", Font = new Font("Segoe UI", 28F, FontStyle.Bold), ForeColor = DarkTheme.NeonGreen, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(20, 295), Size = new Size(345, 50) };

            Action recalc = () => { int m = Math.Max((int)nH.Value * 60 + (int)nM.Value, 15); lblCost.Text = Math.Ceiling(priceM * m).ToString("N0") + " руб"; };
            nH.ValueChanged += (s, e) => recalc();
            nM.ValueChanged += (s, e) => recalc();

            var presets = new[] { new { T = "30м", M = 30 }, new { T = "1ч", M = 60 }, new { T = "2ч", M = 120 }, new { T = "3ч", M = 180 }, new { T = "5ч", M = 300 } };
            for (int i = 0; i < presets.Length; i++)
            {
                int mins = presets[i].M;
                Button b = new Button { Text = presets[i].T, Font = new Font("Segoe UI", 11F, FontStyle.Bold), Size = new Size(63, 45), Location = new Point(20 + i * 71, 105), FlatStyle = FlatStyle.Flat, BackColor = DarkTheme.BgCard, ForeColor = DarkTheme.TextMain, Cursor = Cursors.Hand, TabStop = false };
                b.FlatAppearance.BorderColor = DarkTheme.Border;
                b.FlatAppearance.BorderSize = 2;
                b.Click += (s, e) => { nH.Value = mins / 60; nM.Value = mins % 60; };
                dlg.Controls.Add(b);
            }

            dlg.Controls.Add(new Label { Text = "Быстрый выбор:", Font = new Font("Segoe UI Semibold", 10F), ForeColor = DarkTheme.PurpleLight, Location = new Point(20, 75), AutoSize = true });
            dlg.Controls.Add(new Label { Text = "Или введите:", Font = new Font("Segoe UI Semibold", 10F), ForeColor = DarkTheme.PurpleLight, Location = new Point(20, 162), AutoSize = true });
            dlg.Controls.Add(new Label { Text = "часы", Font = new Font("Segoe UI", 9F), ForeColor = DarkTheme.TextDim, Location = new Point(20, 220), AutoSize = true });
            dlg.Controls.Add(new Label { Text = "минуты", Font = new Font("Segoe UI", 9F), ForeColor = DarkTheme.TextDim, Location = new Point(200, 220), AutoSize = true });
            dlg.Controls.Add(new Label { Text = "Стоимость:", Font = new Font("Segoe UI", 10F), ForeColor = DarkTheme.TextDim, Location = new Point(20, 260), AutoSize = true });

            Button btnStart = new Button { Text = "Начать сеанс", Font = new Font("Segoe UI", 14F, FontStyle.Bold), Location = new Point(20, 365), Size = new Size(345, 52), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Cursor = Cursors.Hand, TabStop = false };
            DarkTheme.ApplyGradient(btnStart, DarkTheme.Purple, DarkTheme.NeonGreen);
            Button btnCancel = new Button { Text = "Отмена", Font = new Font("Segoe UI", 11F, FontStyle.Bold), Location = new Point(20, 425), Size = new Size(345, 40), FlatStyle = FlatStyle.Flat, BackColor = DarkTheme.BgCard, ForeColor = DarkTheme.TextMain, Cursor = Cursors.Hand, TabStop = false, UseVisualStyleBackColor = false };
            btnCancel.FlatAppearance.BorderColor = DarkTheme.Border;
            bool ok = false;
            btnStart.Click += delegate { int t = (int)nH.Value * 60 + (int)nM.Value; if (t < 15) { MessageBox.Show("Минимум 15 минут!"); return; } ok = true; dlg.Close(); };
            btnCancel.Click += delegate { dlg.Close(); };

            dlg.Controls.AddRange(new Control[] { header, nH, nM, lblCost, btnStart, btnCancel });
            dlg.ShowDialog();
            return ok ? (int)nH.Value * 60 + (int)nM.Value : 0;
        }

        private void SaveBooking(int pcId, string pcName, int minutes, decimal pricePerMinute)
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    conn.Open();
                    DatabaseHelper.ExecuteNonQuery(conn, "INSERT INTO Bookings (UserID,ComputerID,StartTime,[Status]) VALUES (?,?,Now(),'Active')", new OleDbParameter("@u", CurrentUser.UserID), new OleDbParameter("@c", pcId));
                    DatabaseHelper.ExecuteNonQuery(conn, "UPDATE Computers SET [Status]='Occupied' WHERE ComputerID=?", new OleDbParameter("@id", pcId));
                    conn.Close();
                    decimal cost = Math.Ceiling(pricePerMinute * minutes);
                    MessageBox.Show("Забронировано!\n\n" + pcName + "\n" + (minutes / 60) + "ч " + (minutes % 60) + "мин\n~" + cost.ToString("N0") + " руб\nДо: " + DateTime.Now.AddMinutes(minutes).ToString("HH:mm"), "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadComputers();
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка:\n" + ex.Message); }
        }
    }
}
