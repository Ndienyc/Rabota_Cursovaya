namespace CyberClubV2
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnActiveSession;
        private System.Windows.Forms.Button btnSessions;
        private System.Windows.Forms.Button btnZones;
        private System.Windows.Forms.Button btnProfile;
        private System.Windows.Forms.Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnActiveSession = new System.Windows.Forms.Button();
            this.btnSessions = new System.Windows.Forms.Button();
            this.btnZones = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(30, 20, 80);
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Size = new System.Drawing.Size(600, 105);

            this.lblLogo.Text = "CYBERZONE";
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI Black", 24F);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(25, 12);

            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(6, 255, 165);
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(27, 55);

            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(27, 80);

            this.panelHeader.Controls.Add(this.lblLogo);
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.lblStatus);

            int btnX = 30;
            int btnW = 540;
            int btnH = 55;
            int btnGap = 9;
            int btnY = 120;

            this.btnBook.Text = "Забронировать ПК";
            this.btnBook.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnBook.Location = new System.Drawing.Point(btnX, btnY);
            this.btnBook.Size = new System.Drawing.Size(btnW, btnH);
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            btnY += btnH + btnGap;

            this.btnActiveSession.Text = "Активный сеанс";
            this.btnActiveSession.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnActiveSession.Location = new System.Drawing.Point(btnX, btnY);
            this.btnActiveSession.Size = new System.Drawing.Size(btnW, btnH);
            this.btnActiveSession.Click += new System.EventHandler(this.btnActiveSession_Click);
            btnY += btnH + btnGap;

            this.btnSessions.Text = "Мои сеансы";
            this.btnSessions.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnSessions.Location = new System.Drawing.Point(btnX, btnY);
            this.btnSessions.Size = new System.Drawing.Size(btnW, btnH);
            this.btnSessions.Click += new System.EventHandler(this.btnSessions_Click);
            btnY += btnH + btnGap;

            this.btnZones.Text = "Зоны и тарифы";
            this.btnZones.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnZones.Location = new System.Drawing.Point(btnX, btnY);
            this.btnZones.Size = new System.Drawing.Size(btnW, btnH);
            this.btnZones.Click += new System.EventHandler(this.btnZones_Click);
            btnY += btnH + btnGap;

            this.btnProfile.Text = "Профиль";
            this.btnProfile.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnProfile.Location = new System.Drawing.Point(btnX, btnY);
            this.btnProfile.Size = new System.Drawing.Size(btnW, btnH);
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            btnY += btnH + btnGap;

            this.btnLogout.Text = "Выйти";
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Location = new System.Drawing.Point(btnX, btnY);
            this.btnLogout.Size = new System.Drawing.Size(btnW, 48);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize = new System.Drawing.Size(600, 535);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.btnBook);
            this.Controls.Add(this.btnActiveSession);
            this.Controls.Add(this.btnSessions);
            this.Controls.Add(this.btnZones);
            this.Controls.Add(this.btnProfile);
            this.Controls.Add(this.btnLogout);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CyberZone v2";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
