using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class AdminActiveSessionsForm : Form
    {
        public AdminActiveSessionsForm()
        {
            InitializeComponent();

            DarkTheme.StyleDataGridView(dgvSessions);
            DarkTheme.ApplyGradientButton(btnComplete, DarkTheme.AccentRed, Color.FromArgb(185, 28, 28));
            DarkTheme.ApplyGradientButton(btnExtend, DarkTheme.AccentNeonGreen, DarkTheme.AccentCyan);
            DarkTheme.ApplyGradientButton(btnRefresh, DarkTheme.AccentCyan, Color.FromArgb(8, 145, 178));

            Load += (s, e) => LoadSessions();
        }

        /// <summary>
        /// Загружает все активные сеансы всех пользователей.
        /// Данные берутся из сохранённого запроса Access qryAdminActiveSessions.
        /// </summary>
        private void LoadSessions()
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    DataTable sessions = DatabaseHelper.ExecuteQueryByName(conn, "qryAdminActiveSessions");
                    dgvSessions.DataSource = sessions;
                    RenameColumns();
                    lblCount.Text = "Активных сеансов: " + sessions.Rows.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки активных сеансов:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenameColumns()
        {
            if (dgvSessions.Columns.Contains("BookingID")) dgvSessions.Columns["BookingID"].Visible = false;
            if (dgvSessions.Columns.Contains("ComputerID")) dgvSessions.Columns["ComputerID"].Visible = false;
            if (dgvSessions.Columns.Contains("PricePerHour")) dgvSessions.Columns["PricePerHour"].Visible = false;

            if (dgvSessions.Columns.Contains("UserID")) dgvSessions.Columns["UserID"].HeaderText = "UserID";
            if (dgvSessions.Columns.Contains("ComputerName")) dgvSessions.Columns["ComputerName"].HeaderText = "ПК";
            if (dgvSessions.Columns.Contains("ZoneName")) dgvSessions.Columns["ZoneName"].HeaderText = "Зона";
            if (dgvSessions.Columns.Contains("StartTime")) dgvSessions.Columns["StartTime"].HeaderText = "Начало";
            if (dgvSessions.Columns.Contains("EndTime")) dgvSessions.Columns["EndTime"].HeaderText = "Плановое окончание";
            if (dgvSessions.Columns.Contains("Status")) dgvSessions.Columns["Status"].HeaderText = "Статус";
        }

        private DataGridViewRow GetSelectedSession()
        {
            if (dgvSessions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите активный сеанс.",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return dgvSessions.SelectedRows[0];
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSessions();
        }

        /// <summary>
        /// Завершает выбранный активный сеанс.
        /// При завершении создаётся платёж и компьютер становится свободным.
        /// </summary>
        private void btnComplete_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GetSelectedSession();
            if (row == null) return;

            int bookingId = Convert.ToInt32(row.Cells["BookingID"].Value);
            int computerId = Convert.ToInt32(row.Cells["ComputerID"].Value);
            DateTime startTime = Convert.ToDateTime(row.Cells["StartTime"].Value);
            decimal pricePerHour = Convert.ToDecimal(row.Cells["PricePerHour"].Value);

            int minutes = Math.Max((int)Math.Ceiling((DateTime.Now - startTime).TotalMinutes), 15);
            decimal totalCost = Math.Ceiling(pricePerHour / 60m * minutes);

            DialogResult answer = MessageBox.Show(
                "Завершить выбранный сеанс?\n\n" +
                "Время: " + (minutes / 60) + "ч " + (minutes % 60) + "мин\n" +
                "Итого: " + totalCost.ToString("N0") + " руб",
                "CyberZone", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    conn.Open();

                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Bookings SET EndTime=Now(), TotalCost=?, [Status]='Completed' WHERE BookingID=?",
                        new OleDbParameter("@cost", totalCost),
                        new OleDbParameter("@booking", bookingId));

                    DatabaseHelper.ExecuteNonQuery(conn,
                        "INSERT INTO Payments (BookingID, Amount, PaymentDate, PaymentMethod) VALUES (?, ?, Now(), 'Карта')",
                        new OleDbParameter("@booking", bookingId),
                        new OleDbParameter("@amount", totalCost));

                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Computers SET [Status]='Available' WHERE ComputerID=?",
                        new OleDbParameter("@pc", computerId));

                    conn.Close();
                }

                MessageBox.Show("Сеанс завершён.\nОплачено: " + totalCost.ToString("N0") + " руб",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadSessions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка завершения сеанса:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Продлевает выбранный активный сеанс на время, которое выберет администратор.
        /// </summary>
        private void btnExtend_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GetSelectedSession();
            if (row == null) return;

            int bookingId = Convert.ToInt32(row.Cells["BookingID"].Value);
            DateTime? oldEndTime = null;

            if (row.Cells["EndTime"].Value != null && row.Cells["EndTime"].Value != DBNull.Value)
                oldEndTime = Convert.ToDateTime(row.Cells["EndTime"].Value);

            int minutesToAdd = ShowExtendDialog();
            if (minutesToAdd <= 0) return;

            try
            {
                DateTime baseTime = oldEndTime.HasValue && oldEndTime.Value > DateTime.Now
                    ? oldEndTime.Value
                    : DateTime.Now;

                DateTime newEndTime = baseTime.AddMinutes(minutesToAdd);
                string accessDate = newEndTime.ToString("MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Bookings SET EndTime=#" + accessDate + "# WHERE BookingID=?",
                        new OleDbParameter("@booking", bookingId));
                }

                MessageBox.Show(
                    "Сеанс продлён.\n\n" +
                    "Добавлено: " + (minutesToAdd / 60) + "ч " + (minutesToAdd % 60) + "мин\n" +
                    "Новое окончание: " + newEndTime.ToString("HH:mm"),
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadSessions();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка продления сеанса:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int ShowExtendDialog()
        {
            Form dialog = new Form
            {
                Text = "Продление сеанса",
                Size = new Size(360, 340),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = DarkTheme.BgDark
            };

            Label lblTitle = new Label
            {
                Text = "На сколько продлить?",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = DarkTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(25, 20)
            };

            Label lblHours = new Label
            {
                Text = "Часы",
                ForeColor = DarkTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(25, 70)
            };

            NumericUpDown numHours = new NumericUpDown
            {
                Location = new Point(25, 95),
                Size = new Size(120, 28),
                Minimum = 0,
                Maximum = 12,
                Value = 0,
                Font = new Font("Segoe UI", 11F)
            };

            Label lblMinutes = new Label
            {
                Text = "Минуты",
                ForeColor = DarkTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(185, 70)
            };

            NumericUpDown numMinutes = new NumericUpDown
            {
                Location = new Point(185, 95),
                Size = new Size(120, 28),
                Minimum = 0,
                Maximum = 59,
                Value = 30,
                Increment = 5,
                Font = new Font("Segoe UI", 11F)
            };

            Button btnOk = new Button
            {
                Text = "Продлить",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(25, 160),
                Size = new Size(280, 42),
                TabStop = false
            };

            Button btnCancel = new Button
            {
                Text = "Отмена",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(25, 215),
                Size = new Size(280, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = DarkTheme.BgCard,
                ForeColor = DarkTheme.TextPrimary,
                Cursor = Cursors.Hand,
                TabStop = false,
                UseVisualStyleBackColor = false
            };

            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = DarkTheme.BorderColor;

            DarkTheme.ApplyGradientButton(btnOk, DarkTheme.AccentNeonGreen, DarkTheme.AccentCyan);

            int result = 0;

            btnOk.Click += (s, e) =>
            {
                int total = (int)numHours.Value * 60 + (int)numMinutes.Value;

                if (total < 5)
                {
                    MessageBox.Show("Минимальное продление — 5 минут.");
                    return;
                }

                result = total;
                dialog.Close();
            };

            btnCancel.Click += (s, e) => dialog.Close();

            dialog.Controls.Add(lblTitle);
            dialog.Controls.Add(lblHours);
            dialog.Controls.Add(numHours);
            dialog.Controls.Add(lblMinutes);
            dialog.Controls.Add(numMinutes);
            dialog.Controls.Add(btnOk);
            dialog.Controls.Add(btnCancel);
            dialog.ShowDialog(this);

            return result;
        }
    }
}
