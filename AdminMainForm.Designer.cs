namespace CyberClubV2
{
    partial class AdminMainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblStatus;

        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnComputers;
        private System.Windows.Forms.Button btnActiveSessions;
        private System.Windows.Forms.Button btnStats;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();

            this.btnUsers = new System.Windows.Forms.Button();
            this.btnComputers = new System.Windows.Forms.Button();
            this.btnActiveSessions = new System.Windows.Forms.Button();
            this.btnStats = new System.Windows.Forms.Button();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(60, 20, 30);
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Size = new System.Drawing.Size(650, 115);

            // lblLogo
            this.lblLogo.Text = "CYBERZONE ADMIN";
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI Black", 22F);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(25, 12);

            // lblWelcome
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(251, 146, 60);
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(27, 55);

            // lblStatus
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(220, 180, 180);
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(27, 82);

            this.panelHeader.Controls.Add(this.lblLogo);
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.lblStatus);

            int btnX = 35;
            int btnW = 580;
            int btnH = 56;
            int btnGap = 10;
            int btnY = 132;

            // btnUsers
            this.btnUsers.Text = "Управление пользователями";
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnUsers.Location = new System.Drawing.Point(btnX, btnY);
            this.btnUsers.Size = new System.Drawing.Size(btnW, btnH);
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            btnY += btnH + btnGap;

            // btnComputers
            this.btnComputers.Text = "Управление ПК";
            this.btnComputers.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnComputers.Location = new System.Drawing.Point(btnX, btnY);
            this.btnComputers.Size = new System.Drawing.Size(btnW, btnH);
            this.btnComputers.Click += new System.EventHandler(this.btnComputers_Click);
            btnY += btnH + btnGap;

            // btnActiveSessions
            this.btnActiveSessions.Text = "Активные сеансы";
            this.btnActiveSessions.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnActiveSessions.Location = new System.Drawing.Point(btnX, btnY);
            this.btnActiveSessions.Size = new System.Drawing.Size(btnW, btnH);
            this.btnActiveSessions.Click += new System.EventHandler(this.btnActiveSessions_Click);
            btnY += btnH + btnGap;

            // btnStats
            this.btnStats.Text = "Статистика";
            this.btnStats.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnStats.Location = new System.Drawing.Point(btnX, btnY);
            this.btnStats.Size = new System.Drawing.Size(btnW, btnH);
            this.btnStats.Click += new System.EventHandler(this.btnStats_Click);
            btnY += btnH + btnGap;

            // btnBook
            this.btnBook.Text = "Забронировать ПК";
            this.btnBook.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnBook.Location = new System.Drawing.Point(btnX, btnY);
            this.btnBook.Size = new System.Drawing.Size(btnW, btnH);
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            btnY += btnH + btnGap;

            // btnLogout
            this.btnLogout.Text = "Выйти";
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Location = new System.Drawing.Point(btnX, btnY + 5);
            this.btnLogout.Size = new System.Drawing.Size(btnW, 50);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // AdminMainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize = new System.Drawing.Size(650, 610);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.btnUsers);
            this.Controls.Add(this.btnComputers);
            this.Controls.Add(this.btnActiveSessions);
            this.Controls.Add(this.btnStats);
            this.Controls.Add(this.btnBook);
            this.Controls.Add(this.btnLogout);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CyberZone v2 - Admin";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
