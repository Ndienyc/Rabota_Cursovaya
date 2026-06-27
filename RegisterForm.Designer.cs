namespace CyberClub
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox picClub;
        private System.Windows.Forms.Label lblBannerTitle;
        private System.Windows.Forms.Label lblBannerSubtitle;

        private System.Windows.Forms.Label lblNameLabel;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblLoginLabel;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPasswordLabel;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmLabel;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.Label lblPhoneLabel;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmailLabel;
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
            this.lblBannerTitle = new System.Windows.Forms.Label();
            this.lblBannerSubtitle = new System.Windows.Forms.Label();

            this.lblNameLabel = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblLoginLabel = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPasswordLabel = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmLabel = new System.Windows.Forms.Label();
            this.txtConfirm = new System.Windows.Forms.TextBox();
            this.lblPhoneLabel = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmailLabel = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lnkBack = new System.Windows.Forms.LinkLabel();

            ((System.ComponentModel.ISupportInitialize)(this.picClub)).BeginInit();
            this.SuspendLayout();

            // Баннер
            this.picClub.BackColor = System.Drawing.Color.FromArgb(20, 20, 35);
            this.picClub.Location = new System.Drawing.Point(0, 0);
            this.picClub.Size = new System.Drawing.Size(520, 190);
            this.picClub.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;

            // Текст поверх баннера
            this.lblBannerTitle.Text = "CYBERZONE";
            this.lblBannerTitle.Font = new System.Drawing.Font("Segoe UI Black", 26F, System.Drawing.FontStyle.Bold);
            this.lblBannerTitle.ForeColor = System.Drawing.Color.White;
            this.lblBannerTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBannerTitle.AutoSize = true;
            this.lblBannerTitle.Location = new System.Drawing.Point(135, 55);

            this.lblBannerSubtitle.Text = "Создание аккаунта";
            this.lblBannerSubtitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBannerSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 255, 245);
            this.lblBannerSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblBannerSubtitle.AutoSize = true;
            this.lblBannerSubtitle.Location = new System.Drawing.Point(185, 105);

            this.picClub.Controls.Add(this.lblBannerTitle);
            this.picClub.Controls.Add(this.lblBannerSubtitle);

            int x = 35;
            int y = 215;
            int fieldW = 450;
            int gap = 58;

            System.Drawing.Color lc = System.Drawing.Color.FromArgb(167, 139, 250);
            System.Drawing.Font lf = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            System.Drawing.Font inf = new System.Drawing.Font("Segoe UI", 11F);
            System.Drawing.Color ibg = System.Drawing.Color.FromArgb(35, 35, 60);
            System.Drawing.Color ifg = System.Drawing.Color.FromArgb(226, 232, 240);

            // ФИО
            this.lblNameLabel.Text = "ФИО *";
            this.lblNameLabel.Font = lf;
            this.lblNameLabel.ForeColor = lc;
            this.lblNameLabel.AutoSize = true;
            this.lblNameLabel.Location = new System.Drawing.Point(x, y);

            this.txtName.Location = new System.Drawing.Point(x, y + 22);
            this.txtName.Size = new System.Drawing.Size(fieldW, 27);
            this.txtName.Font = inf;
            this.txtName.BackColor = ibg;
            this.txtName.ForeColor = ifg;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += gap;

            // Логин
            this.lblLoginLabel.Text = "Логин *";
            this.lblLoginLabel.Font = lf;
            this.lblLoginLabel.ForeColor = lc;
            this.lblLoginLabel.AutoSize = true;
            this.lblLoginLabel.Location = new System.Drawing.Point(x, y);

            this.txtLogin.Location = new System.Drawing.Point(x, y + 22);
            this.txtLogin.Size = new System.Drawing.Size(fieldW, 27);
            this.txtLogin.Font = inf;
            this.txtLogin.BackColor = ibg;
            this.txtLogin.ForeColor = ifg;
            this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += gap;

            // Пароль
            this.lblPasswordLabel.Text = "Пароль *";
            this.lblPasswordLabel.Font = lf;
            this.lblPasswordLabel.ForeColor = lc;
            this.lblPasswordLabel.AutoSize = true;
            this.lblPasswordLabel.Location = new System.Drawing.Point(x, y);

            this.txtPassword.Location = new System.Drawing.Point(x, y + 22);
            this.txtPassword.Size = new System.Drawing.Size(215, 27);
            this.txtPassword.Font = inf;
            this.txtPassword.BackColor = ibg;
            this.txtPassword.ForeColor = ifg;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.UseSystemPasswordChar = true;

            // Повтор
            this.lblConfirmLabel.Text = "Повтор *";
            this.lblConfirmLabel.Font = lf;
            this.lblConfirmLabel.ForeColor = lc;
            this.lblConfirmLabel.AutoSize = true;
            this.lblConfirmLabel.Location = new System.Drawing.Point(x + 235, y);

            this.txtConfirm.Location = new System.Drawing.Point(x + 235, y + 22);
            this.txtConfirm.Size = new System.Drawing.Size(215, 27);
            this.txtConfirm.Font = inf;
            this.txtConfirm.BackColor = ibg;
            this.txtConfirm.ForeColor = ifg;
            this.txtConfirm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConfirm.UseSystemPasswordChar = true;
            y += gap;

            // Телефон
            this.lblPhoneLabel.Text = "Телефон";
            this.lblPhoneLabel.Font = lf;
            this.lblPhoneLabel.ForeColor = lc;
            this.lblPhoneLabel.AutoSize = true;
            this.lblPhoneLabel.Location = new System.Drawing.Point(x, y);

            this.txtPhone.Location = new System.Drawing.Point(x, y + 22);
            this.txtPhone.Size = new System.Drawing.Size(fieldW, 27);
            this.txtPhone.Font = inf;
            this.txtPhone.BackColor = ibg;
            this.txtPhone.ForeColor = ifg;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += gap;

            // Email
            this.lblEmailLabel.Text = "Email";
            this.lblEmailLabel.Font = lf;
            this.lblEmailLabel.ForeColor = lc;
            this.lblEmailLabel.AutoSize = true;
            this.lblEmailLabel.Location = new System.Drawing.Point(x, y);

            this.txtEmail.Location = new System.Drawing.Point(x, y + 22);
            this.txtEmail.Size = new System.Drawing.Size(fieldW, 27);
            this.txtEmail.Font = inf;
            this.txtEmail.BackColor = ibg;
            this.txtEmail.ForeColor = ifg;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += gap;

            // Кнопка регистрации
            this.btnRegister.Text = "СОЗДАТЬ АККАУНТ";
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnRegister.Location = new System.Drawing.Point(x, y);
            this.btnRegister.Size = new System.Drawing.Size(fieldW, 50);
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            y += 65;

            // Назад
            this.lnkBack.Text = "Уже есть аккаунт? Войти";
            this.lnkBack.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lnkBack.LinkColor = System.Drawing.Color.FromArgb(6, 182, 212);
            this.lnkBack.AutoSize = true;
            this.lnkBack.Location = new System.Drawing.Point(x, y);
            this.lnkBack.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkBack_LinkClicked);

            // Форма
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize = new System.Drawing.Size(520, 770);
            this.Controls.Add(this.picClub);
            this.Controls.Add(this.lblNameLabel);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblLoginLabel);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblPasswordLabel);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirmLabel);
            this.Controls.Add(this.txtConfirm);
            this.Controls.Add(this.lblPhoneLabel);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblEmailLabel);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnRegister);
            this.Controls.Add(this.lnkBack);

            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CyberZone - Регистрация";

            ((System.ComponentModel.ISupportInitialize)(this.picClub)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
