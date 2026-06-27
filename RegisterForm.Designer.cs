namespace CyberClubV2
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox picClub;

        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;

        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.LinkLabel lnkBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picClub = new System.Windows.Forms.PictureBox();

            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();

            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirm = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lnkBack = new System.Windows.Forms.LinkLabel();

            ((System.ComponentModel.ISupportInitialize)(this.picClub)).BeginInit();
            this.SuspendLayout();

            // picClub — баннер сверху
            this.picClub.BackColor = System.Drawing.Color.FromArgb(20, 20, 35);
            this.picClub.Location = new System.Drawing.Point(0, 0);
            this.picClub.Size = new System.Drawing.Size(520, 190);
            this.picClub.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;

            // lblHeaderTitle
            this.lblHeaderTitle.Text = "CYBERZONE";
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI Black", 26F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Location = new System.Drawing.Point(135, 55);
            this.lblHeaderTitle.Visible = true;

            // lblHeaderSubtitle
            this.lblHeaderSubtitle.Text = "Создание аккаунта";
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 255, 245);
            this.lblHeaderSubtitle.AutoSize = true;
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(185, 105);
            this.lblHeaderSubtitle.Visible = true;

            int x = 35;
            int y = 220;
            int fieldW = 450;
            int gap = 58;

            System.Drawing.Color labelColor = System.Drawing.Color.FromArgb(167, 139, 250);
            System.Drawing.Font labelFont = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            System.Drawing.Font inputFont = new System.Drawing.Font("Segoe UI", 11F);
            System.Drawing.Color inputBg = System.Drawing.Color.FromArgb(35, 35, 60);
            System.Drawing.Color inputFg = System.Drawing.Color.FromArgb(226, 232, 240);

            this.lblFullName.Text = "ФИО *";
            this.lblFullName.Font = labelFont;
            this.lblFullName.ForeColor = labelColor;
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(x, y);

            this.txtFullName.Location = new System.Drawing.Point(x, y + 22);
            this.txtFullName.Size = new System.Drawing.Size(fieldW, 28);
            this.txtFullName.Font = inputFont;
            this.txtFullName.BackColor = inputBg;
            this.txtFullName.ForeColor = inputFg;
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += gap;

            this.lblLogin.Text = "Логин *";
            this.lblLogin.Font = labelFont;
            this.lblLogin.ForeColor = labelColor;
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(x, y);

            this.txtLogin.Location = new System.Drawing.Point(x, y + 22);
            this.txtLogin.Size = new System.Drawing.Size(fieldW, 28);
            this.txtLogin.Font = inputFont;
            this.txtLogin.BackColor = inputBg;
            this.txtLogin.ForeColor = inputFg;
            this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += gap;

            this.lblPassword.Text = "Пароль *";
            this.lblPassword.Font = labelFont;
            this.lblPassword.ForeColor = labelColor;
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(x, y);

            this.txtPassword.Location = new System.Drawing.Point(x, y + 22);
            this.txtPassword.Size = new System.Drawing.Size(215, 28);
            this.txtPassword.Font = inputFont;
            this.txtPassword.BackColor = inputBg;
            this.txtPassword.ForeColor = inputFg;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblConfirm.Text = "Повтор *";
            this.lblConfirm.Font = labelFont;
            this.lblConfirm.ForeColor = labelColor;
            this.lblConfirm.AutoSize = true;
            this.lblConfirm.Location = new System.Drawing.Point(x + 235, y);

            this.txtConfirm.Location = new System.Drawing.Point(x + 235, y + 22);
            this.txtConfirm.Size = new System.Drawing.Size(215, 28);
            this.txtConfirm.Font = inputFont;
            this.txtConfirm.BackColor = inputBg;
            this.txtConfirm.ForeColor = inputFg;
            this.txtConfirm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirm.UseSystemPasswordChar = true;
            y += gap;

            this.lblPhone.Text = "Телефон";
            this.lblPhone.Font = labelFont;
            this.lblPhone.ForeColor = labelColor;
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(x, y);

            this.txtPhone.Location = new System.Drawing.Point(x, y + 22);
            this.txtPhone.Size = new System.Drawing.Size(fieldW, 28);
            this.txtPhone.Font = inputFont;
            this.txtPhone.BackColor = inputBg;
            this.txtPhone.ForeColor = inputFg;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += gap;

            this.lblEmail.Text = "Email";
            this.lblEmail.Font = labelFont;
            this.lblEmail.ForeColor = labelColor;
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(x, y);

            this.txtEmail.Location = new System.Drawing.Point(x, y + 22);
            this.txtEmail.Size = new System.Drawing.Size(fieldW, 28);
            this.txtEmail.Font = inputFont;
            this.txtEmail.BackColor = inputBg;
            this.txtEmail.ForeColor = inputFg;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += gap;

            this.btnRegister.Text = "СОЗДАТЬ АККАУНТ";
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnRegister.Location = new System.Drawing.Point(x, y + 5);
            this.btnRegister.Size = new System.Drawing.Size(fieldW, 52);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            y += 65;

            this.lnkBack.Text = "Уже есть аккаунт? Войти";
            this.lnkBack.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lnkBack.LinkColor = System.Drawing.Color.FromArgb(6, 182, 212);
            this.lnkBack.AutoSize = true;
            this.lnkBack.Location = new System.Drawing.Point(x, y + 5);
            this.lnkBack.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBack_LinkClicked);

            // RegisterForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize = new System.Drawing.Size(520, 770);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CyberZone v2 — Регистрация";

            this.Controls.Add(this.picClub);
            this.Controls.Add(this.lblHeaderTitle);
            this.Controls.Add(this.lblHeaderSubtitle);
            this.lblHeaderTitle.BringToFront();
            this.lblHeaderSubtitle.BringToFront();
            this.lblHeaderTitle.BringToFront();
            this.lblHeaderSubtitle.BringToFront();
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirm);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.lnkBack);

            ((System.ComponentModel.ISupportInitialize)(this.picClub)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}




