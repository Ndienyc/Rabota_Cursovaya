using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CyberClub
{
    public partial class ActiveSessionForm : Form
    {
        private int _bookingId;
        private int _computerId;
        private decimal _pricePerHour;
        private DateTime _startTime;
        private DateTime? _plannedEndTime;

        public ActiveSessionForm()
        {
            InitializeComponent();

            DarkTheme.ApplyGradient(btnRefresh, DarkTheme.Cyan, DarkTheme.Purple);
            DarkTheme.ApplyGradient(btnExtend, DarkTheme.NeonGreen, DarkTheme.Cyan);
            DarkTheme.ApplyGradient(btnEnd, DarkTheme.Red, Color.FromArgb(185, 28, 28));

            Load += (s, e) => LoadActiveSession();
        }

        private void LoadActiveSession()
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    DataTable session = DatabaseHelper.ExecuteQueryByName(
                        conn,
                        "qryUserActiveSession",
                        new OleDbParameter("@pUserID", CurrentUser.UserID));

                    if (session.Rows.Count == 0)
                    {
                        ClearInfo();
                        return;
                    }

                    DataRow row = session.Rows[0];

                    _bookingId = Convert.ToInt32(row["BookingID"]);
                    _computerId = Convert.ToInt32(row["ComputerID"]);
                    _pricePerHour = Convert.ToDecimal(row["PricePerHour"]);
                    _startTime = Convert.ToDateTime(row["StartTime"]);
                    _plannedEndTime = GetPlannedEndTime(conn, _bookingId);

                    int minutes = Math.Max((int)Math.Ceiling((DateTime.Now - _startTime).TotalMinutes), 1);
                    decimal currentCost = Math.Ceiling(_pricePerHour / 60m * minutes);

                    lblComputer.Text = "ПК: " + row["ComputerName"];
                    lblZone.Text = "Зона: " + row["ZoneName"];
                    lblStart.Text = "Начало: " + _startTime.ToString("dd.MM.yyyy HH:mm");
                    lblTime.Text = "Прошло: " + (minutes / 60) + "ч " + (minutes % 60) + "мин";

                    lblPlannedEnd.Text = _plannedEndTime.HasValue
                        ? "Плановое окончание: " + _plannedEndTime.Value.ToString("dd.MM.yyyy HH:mm")
                        : "Плановое окончание: не задано";

                    lblCost.Text = "Примерно сейчас: " + currentCost.ToString("N0") + " руб";

                    btnExtend.Enabled = true;
                    btnEnd.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки активного сеанса:\n" + ex.Message,
                    "CyberZone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private DateTime? GetPlannedEndTime(OleDbConnection conn, int bookingId)
        {
            object value = DatabaseHelper.ExecuteScalar(conn,
                "SELECT EndTime FROM Bookings WHERE BookingID=?",
                new OleDbParameter("@b", bookingId));

            if (value == null || value == DBNull.Value)
                return null;

            return Convert.ToDateTime(value);
        }

        private void ClearInfo()
        {
            _bookingId = 0;
            _computerId = 0;
            _plannedEndTime = null;

            lblComputer.Text = "Активного сеанса нет";
            lblZone.Text = "";
            lblStart.Text = "";
            lblTime.Text = "";
            lblPlannedEnd.Text = "";
            lblCost.Text = "";

            btnExtend.Enabled = false;
            btnEnd.Enabled = false;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadActiveSession();
        }

        private void btnExtend_Click(object sender, EventArgs e)
        {
            if (_bookingId <= 0)
                return;

            int minutesToAdd = ShowExtendDialog();

            if (minutesToAdd <= 0)
                return;

            try
            {
                DateTime baseTime = _plannedEndTime.HasValue && _plannedEndTime.Value > DateTime.Now
                    ? _plannedEndTime.Value
                    : DateTime.Now;

                DateTime newEndTime = baseTime.AddMinutes(minutesToAdd);

                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    string accessDate = newEndTime.ToString("MM/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Bookings SET EndTime=#" + accessDate + "# WHERE BookingID=?",
                        new OleDbParameter("@b", _bookingId));
                }

                MessageBox.Show(
                    "Сеанс продлён.\n\n" +
                    "Добавлено: " + (minutesToAdd / 60) + "ч " + (minutesToAdd % 60) + "мин\n" +
                    "Новое окончание: " + newEndTime.ToString("HH:mm"),
                    "CyberZone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadActiveSession();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка продления сеанса:\n" + ex.Message,
                    "CyberZone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
                ForeColor = DarkTheme.TextMain,
                AutoSize = true,
                Location = new Point(25, 20)
            };

            Label lblHours = new Label
            {
                Text = "Часы",
                ForeColor = DarkTheme.TextSub,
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
                ForeColor = DarkTheme.TextSub,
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
                ForeColor = DarkTheme.TextMain,
                Cursor = Cursors.Hand,
                TabStop = false,
                UseVisualStyleBackColor = false
            };

            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = DarkTheme.Border;

            DarkTheme.ApplyGradient(btnOk, DarkTheme.NeonGreen, DarkTheme.Cyan);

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

        private void btnEnd_Click(object sender, EventArgs e)
        {
            if (_bookingId <= 0)
                return;

            int minutes = Math.Max((int)Math.Ceiling((DateTime.Now - _startTime).TotalMinutes), 15);
            decimal totalCost = Math.Ceiling(_pricePerHour / 60m * minutes);

            DialogResult answer = MessageBox.Show(
                "Завершить активный сеанс?\n\n" +
                "Время: " + (minutes / 60) + "ч " + (minutes % 60) + "мин\n" +
                "Итого: " + totalCost.ToString("N0") + " руб",
                "CyberZone",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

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
                        new OleDbParameter("@b", _bookingId));

                    DatabaseHelper.ExecuteNonQuery(conn,
                        "INSERT INTO Payments (BookingID, Amount, PaymentDate, PaymentMethod) VALUES (?, ?, Now(), 'Карта')",
                        new OleDbParameter("@b", _bookingId),
                        new OleDbParameter("@a", totalCost));

                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Computers SET [Status]='Available' WHERE ComputerID=?",
                        new OleDbParameter("@c", _computerId));

                    conn.Close();
                }

                MessageBox.Show(
                    "Сеанс завершён.\nОплачено: " + totalCost.ToString("N0") + " руб",
                    "CyberZone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadActiveSession();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка завершения сеанса:\n" + ex.Message,
                    "CyberZone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
