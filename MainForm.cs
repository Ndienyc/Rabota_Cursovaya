using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            ApplyButtonStyles();

            Load += (s, e) =>
            {
                lblWelcome.Text = "Привет, " + CurrentUser.FullName + "!";
                UpdateStatus();
            };
        }

        private void ApplyButtonStyles()
        {
            DarkTheme.ApplyGradientButton(btnBook, DarkTheme.AccentPurple, Color.FromArgb(79, 70, 229));
            DarkTheme.ApplyGradientButton(btnActiveSession, DarkTheme.AccentNeonGreen, Color.FromArgb(16, 185, 129));
            DarkTheme.ApplyGradientButton(btnSessions, DarkTheme.AccentCyan, Color.FromArgb(8, 145, 178));
            DarkTheme.ApplyGradientButton(btnZones, DarkTheme.AccentPurpleLight, DarkTheme.AccentPurple);
            DarkTheme.ApplyGradientButton(btnProfile, DarkTheme.AccentOrange, Color.FromArgb(217, 119, 6));
            DarkTheme.ApplyGradientButton(btnLogout, DarkTheme.AccentRed, Color.FromArgb(185, 28, 28));
        }

        private void UpdateStatus()
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    string freePC = DatabaseHelper.ExecuteScalar(conn,
                        "SELECT COUNT(*) FROM Computers WHERE [Status]='Available'")?.ToString() ?? "0";

                    string activeSessions = DatabaseHelper.ExecuteScalar(conn,
                        "SELECT COUNT(*) FROM Bookings WHERE UserID=? AND [Status]='Active'",
                        new OleDbParameter("@uid", CurrentUser.UserID))?.ToString() ?? "0";

                    lblStatus.Text = $"Свободно ПК: {freePC}  |  Мои активные: {activeSessions}";
                }
            }
            catch
            {
                lblStatus.Text = "";
            }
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

        private void btnZones_Click(object sender, EventArgs e)
        {
            new ZonesInfoForm().ShowDialog();
            UpdateStatus();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            new ProfileForm().ShowDialog();
            lblWelcome.Text = "Привет, " + CurrentUser.FullName + "!";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Выйти из аккаунта?", "CyberZone",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
                Close();
        }
    }
}
