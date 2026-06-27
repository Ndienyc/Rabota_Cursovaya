using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class AdminMainForm : Form
    {
        public AdminMainForm()
        {
            InitializeComponent();
            ApplyButtonStyles();

            Load += (s, e) =>
            {
                lblWelcome.Text = "Админ: " + CurrentUser.FullName;
                UpdateStatus();
            };
        }

        private void ApplyButtonStyles()
        {
            DarkTheme.ApplyGradientButton(btnUsers,
                DarkTheme.AccentPurple, Color.FromArgb(79, 70, 229));

            DarkTheme.ApplyGradientButton(btnComputers,
                DarkTheme.AccentCyan, Color.FromArgb(8, 145, 178));

            DarkTheme.ApplyGradientButton(btnActiveSessions,
                DarkTheme.AccentNeonGreen, Color.FromArgb(16, 185, 129));

            DarkTheme.ApplyGradientButton(btnStats,
                DarkTheme.AccentPink, Color.FromArgb(190, 24, 93));

            DarkTheme.ApplyGradientButton(btnBook,
                DarkTheme.AccentOrange, Color.FromArgb(217, 119, 6));

            DarkTheme.ApplyGradientButton(btnLogout,
                DarkTheme.AccentRed, Color.FromArgb(185, 28, 28));
        }

        private void UpdateStatus()
        {
            try
            {
                using (OleDbConnection mainConn = DatabaseHelper.GetMainConnection())
                using (OleDbConnection authConn = DatabaseHelper.GetAuthConnection())
                {
                    string totalUsers = DatabaseHelper.ExecuteScalar(authConn,
                        "SELECT COUNT(*) FROM Users")?.ToString() ?? "0";

                    string totalPC = DatabaseHelper.ExecuteScalar(mainConn,
                        "SELECT COUNT(*) FROM Computers")?.ToString() ?? "0";

                    string freePC = DatabaseHelper.ExecuteScalar(mainConn,
                        "SELECT COUNT(*) FROM Computers WHERE [Status]='Available'")?.ToString() ?? "0";

                    string activeSessions = DatabaseHelper.ExecuteScalar(mainConn,
                        "SELECT COUNT(*) FROM Bookings WHERE [Status]='Active'")?.ToString() ?? "0";

                    lblStatus.Text =
                        $"Пользователей: {totalUsers}  |  " +
                        $"ПК: {freePC}/{totalPC}  |  " +
                        $"Активных сеансов: {activeSessions}";
                }
            }
            catch
            {
                lblStatus.Text = "";
            }
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            new ManageUsersForm().ShowDialog();
            UpdateStatus();
        }

        private void btnComputers_Click(object sender, EventArgs e)
        {
            new ManageComputersForm().ShowDialog();
            UpdateStatus();
        }

        private void btnActiveSessions_Click(object sender, EventArgs e)
        {
            new AdminActiveSessionsForm().ShowDialog();
            UpdateStatus();
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            new StatsForm().ShowDialog();
        }

        private void btnBook_Click(object sender, EventArgs e)
        {
            new BookComputerForm("").ShowDialog();
            UpdateStatus();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Выйти из панели администратора?",
                "CyberZone",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
