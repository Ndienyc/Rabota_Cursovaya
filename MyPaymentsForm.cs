using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CyberClub
{
    public partial class MyPaymentsForm : Form
    {
        public MyPaymentsForm()
        {
            InitializeComponent();

            DarkTheme.StyleGrid(gridPayments);
            Load += (s, e) => LoadPayments();
        }

        private void LoadPayments()
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    DataTable payments = DatabaseHelper.ExecuteQueryByName(
                        conn,
                        "qryUserPayments",
                        new OleDbParameter("@pUserID", CurrentUser.UserID));

                    gridPayments.DataSource = payments;

                    if (gridPayments.Columns.Contains("PaymentID"))
                        gridPayments.Columns["PaymentID"].Visible = false;

                    if (gridPayments.Columns.Contains("BookingID"))
                        gridPayments.Columns["BookingID"].HeaderText = "Сеанс";

                    if (gridPayments.Columns.Contains("ComputerName"))
                        gridPayments.Columns["ComputerName"].HeaderText = "ПК";

                    if (gridPayments.Columns.Contains("ZoneName"))
                        gridPayments.Columns["ZoneName"].HeaderText = "Зона";

                    if (gridPayments.Columns.Contains("Amount"))
                        gridPayments.Columns["Amount"].HeaderText = "Сумма";

                    if (gridPayments.Columns.Contains("PaymentDate"))
                        gridPayments.Columns["PaymentDate"].HeaderText = "Дата оплаты";

                    if (gridPayments.Columns.Contains("PaymentMethod"))
                        gridPayments.Columns["PaymentMethod"].HeaderText = "Способ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки платежей:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
