namespace CyberClubV2
{
    partial class ProfileForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── Шапка ──────────────────────────────────
        private System.Windows.Forms.Panel  panelHeader;
        private System.Windows.Forms.Label  lblHeaderTitle;
        private System.Windows.Forms.Label  lblHeaderSubtitle;

        // ── Раздел: основные данные ─────────────────
        private System.Windows.Forms.Label   lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label   lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label   lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label   lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button  btnSave;

        // ── Раздел: смена пароля ────────────────────
        private System.Windows.Forms.Label   lblPasswordSection;
        private System.Windows.Forms.Label   lblOldPassword;
        private System.Windows.Forms.TextBox txtOldPassword;
        private System.Windows.Forms.Label   lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Button  btnChangePassword;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader       = new System.Windows.Forms.Panel();
            this.lblHeaderTitle    = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.lblLogin          = new System.Windows.Forms.Label();
            this.txtLogin          = new System.Windows.Forms.TextBox();
            this.lblFullName       = new System.Windows.Forms.Label();
            this.txtFullName       = new System.Windows.Forms.TextBox();
            this.lblPhone          = new System.Windows.Forms.Label();
            this.txtPhone          = new System.Windows.Forms.TextBox();
            this.lblEmail          = new System.Windows.Forms.Label();
            this.txtEmail          = new System.Windows.Forms.TextBox();
            this.btnSave           = new System.Windows.Forms.Button();
            this.lblPasswordSection= new System.Windows.Forms.Label();
            this.lblOldPassword    = new System.Windows.Forms.Label();
            this.txtOldPassword    = new System.Windows.Forms.TextBox();
            this.lblNewPassword    = new System.Windows.Forms.Label();
            this.txtNewPassword    = new System.Windows.Forms.TextBox();
            this.btnChangePassword = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            // ── Шапка ───────────────────────────────────────────────────
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(251, 146, 60);
            this.panelHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height    = 75;

            this.lblHeaderTitle.Text      = "👤 Профиль";
            this.lblHeaderTitle.Font      = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderTitle.AutoSize  = true;
            this.lblHeaderTitle.Location  = new System.Drawing.Point(20, 10);

            this.lblHeaderSubtitle.Text      = "Управление аккаунтом";
            this.lblHeaderSubtitle.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHeaderSubtitle.ForeColor = System.Drawing.Color.FromArgb(254, 243, 199);
            this.lblHeaderSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderSubtitle.AutoSize  = true;
            this.lblHeaderSubtitle.Location  = new System.Drawing.Point(22, 44);

            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Controls.Add(this.lblHeaderSubtitle);

            // ── Общие настройки полей ────────────────────────────────────
            int x = 30, y = 95, w = 420, gap = 58;
            System.Drawing.Color labelColor  = System.Drawing.Color.FromArgb(167, 139, 250);
            System.Drawing.Font  labelFont   = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            System.Drawing.Font  inputFont   = new System.Drawing.Font("Segoe UI", 10F);
            System.Drawing.Color inputBg     = System.Drawing.Color.FromArgb(35, 35, 60);
            System.Drawing.Color inputBgRO   = System.Drawing.Color.FromArgb(25, 25, 45);
            System.Drawing.Color inputFg     = System.Drawing.Color.FromArgb(226, 232, 240);

            // ── Логин (только для чтения) ────────────────────────────────
            this.lblLogin.Text      = "🔒 Логин (нельзя изменить)";
            this.lblLogin.Font      = labelFont;
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLogin.AutoSize  = true;
            this.lblLogin.Location  = new System.Drawing.Point(x, y);

            this.txtLogin.Location    = new System.Drawing.Point(x, y + 22);
            this.txtLogin.Size        = new System.Drawing.Size(w, 28);
            this.txtLogin.Font        = inputFont;
            this.txtLogin.BackColor   = inputBgRO;
            this.txtLogin.ForeColor   = inputFg;
            this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLogin.ReadOnly    = true;
            this.txtLogin.Name        = "txtLogin";
            y += gap;

            // ── ФИО ──────────────────────────────────────────────────────
            this.lblFullName.Text      = "👤 ФИО";
            this.lblFullName.Font      = labelFont;
            this.lblFullName.ForeColor = labelColor;
            this.lblFullName.AutoSize  = true;
            this.lblFullName.Location  = new System.Drawing.Point(x, y);

            this.txtFullName.Location    = new System.Drawing.Point(x, y + 22);
            this.txtFullName.Size        = new System.Drawing.Size(w, 28);
            this.txtFullName.Font        = inputFont;
            this.txtFullName.BackColor   = inputBg;
            this.txtFullName.ForeColor   = inputFg;
            this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFullName.Name        = "txtFullName";
            y += gap;

            // ── Телефон ───────────────────────────────────────────────────
            this.lblPhone.Text      = "📱 Телефон";
            this.lblPhone.Font      = labelFont;
            this.lblPhone.ForeColor = labelColor;
            this.lblPhone.AutoSize  = true;
            this.lblPhone.Location  = new System.Drawing.Point(x, y);

            this.txtPhone.Location    = new System.Drawing.Point(x, y + 22);
            this.txtPhone.Size        = new System.Drawing.Size(w, 28);
            this.txtPhone.Font        = inputFont;
            this.txtPhone.BackColor   = inputBg;
            this.txtPhone.ForeColor   = inputFg;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Name        = "txtPhone";
            y += gap;

            // ── Email ─────────────────────────────────────────────────────
            this.lblEmail.Text      = "📧 Email";
            this.lblEmail.Font      = labelFont;
            this.lblEmail.ForeColor = labelColor;
            this.lblEmail.AutoSize  = true;
            this.lblEmail.Location  = new System.Drawing.Point(x, y);

            this.txtEmail.Location    = new System.Drawing.Point(x, y + 22);
            this.txtEmail.Size        = new System.Drawing.Size(w, 28);
            this.txtEmail.Font        = inputFont;
            this.txtEmail.BackColor   = inputBg;
            this.txtEmail.ForeColor   = inputFg;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Name        = "txtEmail";
            y += gap;

            // ── Кнопка сохранить ─────────────────────────────────────────
            this.btnSave.Text     = "💾  Сохранить";
            this.btnSave.Font     = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(x, y);
            this.btnSave.Size     = new System.Drawing.Size(w, 45);
            this.btnSave.Name     = "btnSave";
            this.btnSave.Click   += new System.EventHandler(this.btnSave_Click);
            y += 62;

            // ── Раздел смены пароля ───────────────────────────────────────
            this.lblPasswordSection.Text      = "🔐 Смена пароля";
            this.lblPasswordSection.Font      = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPasswordSection.ForeColor = labelColor;
            this.lblPasswordSection.AutoSize  = true;
            this.lblPasswordSection.Location  = new System.Drawing.Point(x, y);
            y += 30;

            // Два поля в одной строке: текущий и новый пароль
            this.lblOldPassword.Text      = "🔑 Текущий";
            this.lblOldPassword.Font      = labelFont;
            this.lblOldPassword.ForeColor = labelColor;
            this.lblOldPassword.AutoSize  = true;
            this.lblOldPassword.Location  = new System.Drawing.Point(x, y);

            this.txtOldPassword.Location              = new System.Drawing.Point(x, y + 22);
            this.txtOldPassword.Size                  = new System.Drawing.Size(195, 28);
            this.txtOldPassword.Font                  = inputFont;
            this.txtOldPassword.BackColor             = inputBg;
            this.txtOldPassword.ForeColor             = inputFg;
            this.txtOldPassword.BorderStyle           = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldPassword.UseSystemPasswordChar = true;
            this.txtOldPassword.Name                  = "txtOldPassword";

            this.lblNewPassword.Text      = "🔑 Новый";
            this.lblNewPassword.Font      = labelFont;
            this.lblNewPassword.ForeColor = labelColor;
            this.lblNewPassword.AutoSize  = true;
            this.lblNewPassword.Location  = new System.Drawing.Point(x + 215, y);

            this.txtNewPassword.Location              = new System.Drawing.Point(x + 215, y + 22);
            this.txtNewPassword.Size                  = new System.Drawing.Size(205, 28);
            this.txtNewPassword.Font                  = inputFont;
            this.txtNewPassword.BackColor             = inputBg;
            this.txtNewPassword.ForeColor             = inputFg;
            this.txtNewPassword.BorderStyle           = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewPassword.UseSystemPasswordChar = true;
            this.txtNewPassword.Name                  = "txtNewPassword";
            y += 58;

            // ── Кнопка сменить пароль ─────────────────────────────────────
            this.btnChangePassword.Text     = "🔐  Сменить пароль";
            this.btnChangePassword.Font     = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.Location = new System.Drawing.Point(x, y);
            this.btnChangePassword.Size     = new System.Drawing.Size(w, 42);
            this.btnChangePassword.Name     = "btnChangePassword";
            this.btnChangePassword.Click   += new System.EventHandler(this.btnChangePassword_Click);

            // ── Настройки формы ──────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize          = new System.Drawing.Size(480, 610);
            this.DoubleBuffered      = true;
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text                = "Профиль";

            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblPasswordSection);
            this.Controls.Add(this.lblOldPassword);
            this.Controls.Add(this.txtOldPassword);
            this.Controls.Add(this.lblNewPassword);
            this.Controls.Add(this.txtNewPassword);
            this.Controls.Add(this.btnChangePassword);

            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
