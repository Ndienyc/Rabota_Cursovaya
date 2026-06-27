namespace CyberClubV2
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.PictureBox picClub;
        private System.Windows.Forms.Label lblCyber;
        private System.Windows.Forms.Label lblZone;
        private System.Windows.Forms.Label lblSlogan;

        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblLoginLabel;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPasswordLabel;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.LinkLabel lnkRegister;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelLeft = new System.Windows.Forms.Panel();
            this.picClub = new System.Windows.Forms.PictureBox();
            this.lblCyber = new System.Windows.Forms.Label();
            this.lblZone = new System.Windows.Forms.Label();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblLoginLabel = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPasswordLabel = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lnkRegister = new System.Windows.Forms.LinkLabel();
            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picClub)).BeginInit();
            this.panelRight.SuspendLayout();
            this.SuspendLayout();

            // panelLeft
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(30, 20, 80);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Width = 300;
            this.panelLeft.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;

            // picClub
            this.picClub.BackColor = System.Drawing.Color.Transparent;
            this.picClub.Location = new System.Drawing.Point(0, 0);
            this.picClub.Size = new System.Drawing.Size(300, 175);
            this.picClub.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picClub.Visible = false;
            this.picClub.BorderStyle = System.Windows.Forms.BorderStyle.None;

            // lblCyber
            this.lblCyber.Text = "CYBER";
            this.lblCyber.Font = new System.Drawing.Font("Segoe UI Black", 30F);
            this.lblCyber.ForeColor = System.Drawing.Color.White;
            this.lblCyber.BackColor = System.Drawing.Color.Transparent;
            this.lblCyber.AutoSize = true;
            this.lblCyber.Location = new System.Drawing.Point(35, 115);

            // lblZone
            this.lblZone.Text = "ZONE";
            this.lblZone.Font = new System.Drawing.Font("Segoe UI Black", 30F);
            this.lblZone.ForeColor = System.Drawing.Color.FromArgb(6, 255, 165);
            this.lblZone.BackColor = System.Drawing.Color.Transparent;
            this.lblZone.AutoSize = true;
            this.lblZone.Location = new System.Drawing.Point(35, 165);

            // lblSlogan
            this.lblSlogan.Text = "Компьютерный клуб\nдля игр и отдыха";
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSlogan.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.lblSlogan.BackColor = System.Drawing.Color.Transparent;
            this.lblSlogan.AutoSize = true;
            this.lblSlogan.Location = new System.Drawing.Point(38, 240);

            this.panelLeft.Controls.Add(this.picClub);
            this.panelLeft.Controls.Add(this.lblCyber);
            this.panelLeft.Controls.Add(this.lblZone);
            this.panelLeft.Controls.Add(this.lblSlogan);

            // panelRight
            this.panelRight.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;

            // lblTitle
            this.lblTitle.Text = "Вход в аккаунт";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(45, 55);

            // lblSubtitle
            this.lblSubtitle.Text = "Введите логин и пароль";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(47, 95);

            // lblLoginLabel
            this.lblLoginLabel.Text = "ЛОГИН";
            this.lblLoginLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblLoginLabel.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.lblLoginLabel.AutoSize = true;
            this.lblLoginLabel.Location = new System.Drawing.Point(45, 145);

            // txtLogin
            this.txtLogin.Location = new System.Drawing.Point(45, 168);
            this.txtLogin.Size = new System.Drawing.Size(340, 34);
            this.txtLogin.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLogin.BackColor = System.Drawing.Color.FromArgb(35, 35, 60);
            this.txtLogin.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblPasswordLabel
            this.lblPasswordLabel.Text = "ПАРОЛЬ";
            this.lblPasswordLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblPasswordLabel.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.lblPasswordLabel.AutoSize = true;
            this.lblPasswordLabel.Location = new System.Drawing.Point(45, 222);

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(45, 245);
            this.txtPassword.Size = new System.Drawing.Size(340, 34);
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(35, 35, 60);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.UseSystemPasswordChar = true;

            // chkShowPassword
            this.chkShowPassword.Text = "Показать пароль";
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.chkShowPassword.BackColor = System.Drawing.Color.Transparent;
            this.chkShowPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new System.Drawing.Point(45, 290);
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);

            // btnLogin
            this.btnLogin.Text = "ВОЙТИ";
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnLogin.Location = new System.Drawing.Point(45, 330);
            this.btnLogin.Size = new System.Drawing.Size(340, 58);
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // lnkRegister
            this.lnkRegister.Text = "Создать аккаунт";
            this.lnkRegister.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lnkRegister.LinkColor = System.Drawing.Color.FromArgb(6, 255, 165);
            this.lnkRegister.AutoSize = true;
            this.lnkRegister.Location = new System.Drawing.Point(45, 410);
            this.lnkRegister.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkRegister_LinkClicked);

            this.panelRight.Controls.Add(this.lblTitle);
            this.panelRight.Controls.Add(this.lblSubtitle);
            this.panelRight.Controls.Add(this.lblLoginLabel);
            this.panelRight.Controls.Add(this.txtLogin);
            this.panelRight.Controls.Add(this.lblPasswordLabel);
            this.panelRight.Controls.Add(this.txtPassword);
            this.panelRight.Controls.Add(this.chkShowPassword);
            this.panelRight.Controls.Add(this.btnLogin);
            this.panelRight.Controls.Add(this.lnkRegister);

            // LoginForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize = new System.Drawing.Size(750, 500);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CyberZone v2";

            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picClub)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}









