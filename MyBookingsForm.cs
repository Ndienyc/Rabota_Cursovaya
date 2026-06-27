using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CyberClub
{
    public partial class MyBookingsForm : Form
    {
        public MyBookingsForm()
        {
            InitializeComponent();

            DarkTheme.StyleGrid(gridBookings);
            DarkTheme.ApplyGradient(btnEnd, DarkTheme.Red, System.Drawing.Color.FromArgb(185, 28, 28));

            this.Load += (s, e) => LoadBookings();
        }

        /// <summary>
        /// Загружает бронирования текущего пользователя.
        /// Выборка вынесена в Access-запрос qryUserBookings.
        /// </summary>
        private void LoadBookings()
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    DataTable bookings = DatabaseHelper.ExecuteQueryByName(
                        conn,
                        "qryUserBookings",
                        new OleDbParameter("@pUserID", CurrentUser.UserID));

                    gridBookings.DataSource = bookings;
                    RenameColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сеансов:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenameColumns()
        {
            if (gridBookings.Columns.Contains("BookingID")) gridBookings.Columns["BookingID"].Visible = false;
            if (gridBookings.Columns.Contains("ComputerID")) gridBookings.Columns["ComputerID"].Visible = false;
            if (gridBookings.Columns.Contains("ComputerName")) gridBookings.Columns["ComputerName"].HeaderText = "ПК";
            if (gridBookings.Columns.Contains("ZoneName")) gridBookings.Columns["ZoneName"].HeaderText = "Зона";
            if (gridBookings.Columns.Contains("StartTime")) gridBookings.Columns["StartTime"].HeaderText = "Начало";
            if (gridBookings.Columns.Contains("EndTime")) gridBookings.Columns["EndTime"].HeaderText = "Конец";
            if (gridBookings.Columns.Contains("TotalCost")) gridBookings.Columns["TotalCost"].HeaderText = "Сумма";
            if (gridBookings.Columns.Contains("Status")) gridBookings.Columns["Status"].HeaderText = "Статус";
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            if (gridBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сеанс!");
                return;
            }

            DataGridViewRow row = gridBookings.SelectedRows[0];
            string status = row.Cells["Status"].Value.ToString().Trim();

            if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Можно завершить только активный!\nСтатус: " + status);
                return;
            }

            int bookingId = Convert.ToInt32(row.Cells["BookingID"].Value);
            int computerId = Convert.ToInt32(row.Cells["ComputerID"].Value);
            DateTime startTime = Convert.ToDateTime(row.Cells["StartTime"].Value);
            int minutes = Math.Max((int)Math.Ceiling((DateTime.Now - startTime).TotalMinutes), 15);

            EndBooking(bookingId, computerId, minutes);
        }

        private void EndBooking(int bookingId, int computerId, int minutes)
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    conn.Open();

                    decimal pricePerHour = Convert.ToDecimal(DatabaseHelper.ExecuteScalar(conn,
                        @"SELECT z.PricePerHour
                          FROM Computers co INNER JOIN Zones z ON co.ZoneID = z.ZoneID
                          WHERE co.ComputerID = ?",
                        new OleDbParameter("@c", computerId)));

                    decimal cost = Math.Ceiling(pricePerHour / 60m * minutes);

                    if (MessageBox.Show(
                        "Завершить?\n\n" +
                        (minutes / 60) + "ч " + (minutes % 60) + "мин\n" +
                        cost.ToString("N0") + " руб",
                        "CyberZone", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        conn.Close();
                        return;
                    }

                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Bookings SET EndTime = Now(), TotalCost = ?, [Status] = 'Completed' WHERE BookingID = ?",
                        new OleDbParameter("@c", cost),
                        new OleDbParameter("@b", bookingId));

                    DatabaseHelper.ExecuteNonQuery(conn,
                        "INSERT INTO Payments (BookingID, Amount, PaymentDate, PaymentMethod) VALUES (?, ?, Now(), 'Карта')",
                        new OleDbParameter("@b", bookingId),
                        new OleDbParameter("@a", cost));

                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Computers SET [Status] = 'Available' WHERE ComputerID = ?",
                        new OleDbParameter("@c", computerId));

                    conn.Close();

                    MessageBox.Show("Сеанс завершён!\n" + cost.ToString("N0") + " руб",
                        "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadBookings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка завершения сеанса:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
