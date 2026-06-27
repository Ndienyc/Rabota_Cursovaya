using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class MyBookingsForm : Form
    {
        public MyBookingsForm()
        {
            InitializeComponent();
            DarkTheme.StyleDataGridView(dgvBookings);
            DarkTheme.ApplyGradientButton(btnEndSession,
                DarkTheme.AccentRed, System.Drawing.Color.FromArgb(185, 28, 28));

            this.Load += (s, e) => LoadBookings();
        }

        // Загружает все бронирования текущего пользователя
        private void LoadBookings()
        {
            try
            {
                using (var conn = DatabaseHelper.GetMainConnection())
                {
                    // Получаем бронирования с именем ПК и зоны через JOIN
                    DataTable bookings = DatabaseHelper.ExecuteQuery(conn,
                        @"SELECT b.BookingID, b.ComputerID,
                                 co.ComputerName, z.ZoneName,
                                 b.StartTime, b.EndTime,
                                 b.TotalCost, b.[Status]
                          FROM (Bookings b
                                INNER JOIN Computers co ON b.ComputerID = co.ComputerID)
                                INNER JOIN Zones z ON co.ZoneID = z.ZoneID
                          WHERE b.UserID = ?
                          ORDER BY b.StartTime DESC",
                        new OleDbParameter("@uid", CurrentUser.UserID));

                    dgvBookings.DataSource = bookings;

                    // Скрываем технические столбцы
                    if (dgvBookings.Columns.Contains("BookingID"))
                        dgvBookings.Columns["BookingID"].Visible = false;
                    if (dgvBookings.Columns.Contains("ComputerID"))
                        dgvBookings.Columns["ComputerID"].Visible = false;

                    // Переименовываем заголовки
                    if (dgvBookings.Columns.Contains("ComputerName"))
                        dgvBookings.Columns["ComputerName"].HeaderText = "🖥️ ПК";
                    if (dgvBookings.Columns.Contains("ZoneName"))
                        dgvBookings.Columns["ZoneName"].HeaderText = "🌐 Зона";
                    if (dgvBookings.Columns.Contains("StartTime"))
                        dgvBookings.Columns["StartTime"].HeaderText = "▶ Начало";
                    if (dgvBookings.Columns.Contains("EndTime"))
                        dgvBookings.Columns["EndTime"].HeaderText = "⏹ Конец";
                    if (dgvBookings.Columns.Contains("TotalCost"))
                        dgvBookings.Columns["TotalCost"].HeaderText = "💰 Сумма";
                    if (dgvBookings.Columns.Contains("Status"))
                        dgvBookings.Columns["Status"].HeaderText = "📊 Статус";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сеансов:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Обработчик кнопки "Завершить сеанс"
        private void btnEndSession_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("⚠️ Выберите сеанс из списка!",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selected = dgvBookings.SelectedRows[0];
            string status = selected.Cells["Status"].Value.ToString().Trim();

            // Завершить можно только активный сеанс
            if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"⚠️ Можно завершить только активный сеанс!\nСтатус: {status}",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int      bookingId  = Convert.ToInt32(selected.Cells["BookingID"].Value);
            int      computerId = Convert.ToInt32(selected.Cells["ComputerID"].Value);
            DateTime startTime  = Convert.ToDateTime(selected.Cells["StartTime"].Value);

            // Считаем длительность в минутах (минимум 15)
            int minutesElapsed = Math.Max(
                (int)Math.Ceiling((DateTime.Now - startTime).TotalMinutes), 15);

            EndSession(bookingId, computerId, startTime, minutesElapsed);
        }

        // Завершает сеанс: рассчитывает стоимость, обновляет БД
        private void EndSession(int bookingId, int computerId, DateTime startTime, int minutes)
        {
            try
            {
                using (var conn = DatabaseHelper.GetMainConnection())
                {
                    conn.Open();

                    // Получаем цену зоны для расчёта стоимости
                    decimal pricePerHour = Convert.ToDecimal(
                        DatabaseHelper.ExecuteScalar(conn,
                            @"SELECT z.PricePerHour
                              FROM Computers co
                              INNER JOIN Zones z ON co.ZoneID = z.ZoneID
                              WHERE co.ComputerID = ?",
                            new OleDbParameter("@pc", computerId)));

                    // Стоимость = цена в минуту × количество минут, округляем вверх
                    decimal totalCost = Math.Ceiling(pricePerHour / 60m * minutes);

                    // Подтверждение от пользователя
                    var answer = MessageBox.Show(
                        $"Завершить сеанс?\n\n" +
                        $"⏱️ {minutes / 60}ч {minutes % 60}мин\n" +
                        $"💰 Итого: {totalCost:N0} руб",
                        "CyberZone", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (answer != DialogResult.Yes)
                    {
                        conn.Close();
                        return;
                    }

                    // Закрываем бронирование: ставим время конца, стоимость, статус
                    DatabaseHelper.ExecuteNonQuery(conn,
                        @"UPDATE Bookings
                          SET EndTime = Now(), TotalCost = ?, [Status] = 'Completed'
                          WHERE BookingID = ?",
                        new OleDbParameter("@cost",      totalCost),
                        new OleDbParameter("@bookingId", bookingId));

                    // Создаём запись об оплате
                    DatabaseHelper.ExecuteNonQuery(conn,
                        @"INSERT INTO Payments
                            (BookingID, Amount, PaymentDate, PaymentMethod)
                          VALUES (?, ?, Now(), 'Карта')",
                        new OleDbParameter("@bookingId", bookingId),
                        new OleDbParameter("@amount",    totalCost));

                    // Освобождаем ПК
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Computers SET [Status]='Available' WHERE ComputerID=?",
                        new OleDbParameter("@pc", computerId));

                    conn.Close();

                    MessageBox.Show(
                        $"✅ Сеанс завершён!\n\n" +
                        $"⏱️ {minutes / 60}ч {minutes % 60}мин\n" +
                        $"💰 Оплачено: {totalCost:N0} руб",
                        "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Обновляем таблицу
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
