using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace CyberClub
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            DarkTheme.ApplyGradient(btnBook, DarkTheme.Purple, Color.FromArgb(79, 70, 229));
            DarkTheme.ApplyGradient(btnActiveSession, DarkTheme.NeonGreen, Color.FromArgb(16, 185, 129));
            DarkTheme.ApplyGradient(btnSessions, DarkTheme.Cyan, Color.FromArgb(8, 145, 178));
            DarkTheme.ApplyGradient(btnPayments, DarkTheme.PurpleLight, DarkTheme.Purple);
            DarkTheme.ApplyGradient(btnProfile, DarkTheme.Orange, Color.FromArgb(217, 119, 6));
            DarkTheme.ApplyGradient(btnLogout, DarkTheme.Red, Color.FromArgb(185, 28, 28));

            Load += (s, e) =>
            {
                lblWelcome.Text = "Привет, " + CurrentUser.FullName + "!";
                UpdateStatus();
            };
        }

        private void UpdateStatus()
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    string free = DatabaseHelper.ExecuteScalar(conn,
                        "SELECT COUNT(*) FROM Computers WHERE [Status]='Available'")?.ToString() ?? "0";

                    string active = DatabaseHelper.ExecuteScalar(conn,
                        "SELECT COUNT(*) FROM Bookings WHERE UserID=? AND [Status]='Active'",
                        new OleDbParameter("@u", CurrentUser.UserID))?.ToString() ?? "0";

                    lblStatus.Text = "Свободно: " + free + "  |  Активных: " + active;
                }
            }
            catch { lblStatus.Text = ""; }
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            new BookComputerForm("").ShowDialog();
            UpdateStatus();
        }

        private void btnActiveSession_Click(object sender, EventArgs e)
        {
            new ActiveSessionForm().ShowDialog();
            UpdateStatus();
        }

        private void btnSessions_Click(object sender, EventArgs e)
        {
            new MyBookingsForm().ShowDialog();
            UpdateStatus();
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            new MyPaymentsForm().ShowDialog();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            new ProfileForm().ShowDialog();
            lblWelcome.Text = "Привет, " + CurrentUser.FullName + "!";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Выйти?", "CyberZone", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Close();
        }
    }
}
