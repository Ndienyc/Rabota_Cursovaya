namespace CyberClub
{
    partial class ProfileForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;

        private System.Windows.Forms.Label lblLoginLabel;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblNameLabel;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPhoneLabel;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmailLabel;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnSave;

        private System.Windows.Forms.Label lblPwSection;
        private System.Windows.Forms.Label lblOldPwLabel;
        private System.Windows.Forms.TextBox txtOldPw;
        private System.Windows.Forms.Label lblNewPwLabel;
        private System.Windows.Forms.TextBox txtNewPw;
        private System.Windows.Forms.Button btnChangePw;

        protected override void Dispose(bool disposing)
        { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.lblLoginLabel = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblNameLabel = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhoneLabel = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmailLabel = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblPwSection = new System.Windows.Forms.Label();
            this.lblOldPwLabel = new System.Windows.Forms.Label();
            this.txtOldPw = new System.Windows.Forms.TextBox();
            this.lblNewPwLabel = new System.Windows.Forms.Label();
            this.txtNewPw = new System.Windows.Forms.TextBox();
            this.btnChangePw = new System.Windows.Forms.Button();
            this.SuspendLayout();

            System.Drawing.Color lc = System.Drawing.Color.FromArgb(167, 139, 250);
            System.Drawing.Font lf = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            System.Drawing.Font inf = new System.Drawing.Font("Segoe UI", 10F);
            System.Drawing.Color ibg = System.Drawing.Color.FromArgb(35, 35, 60);
            System.Drawing.Color ifg = System.Drawing.Color.FromArgb(226, 232, 240);
            int x = 30, w = 420, y = 95, g = 58;

            // Шапка
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(251, 146, 60);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 75;
            this.lblHeaderTitle.Text = "👤 Профиль";
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Location = new System.Drawing.Point(20, 10);
            this.lblHeaderSub.Text = "Управление аккаунтом";
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(254, 243, 199);
            this.lblHeaderSub.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderSub.AutoSize = true;
            this.lblHeaderSub.Location = new System.Drawing.Point(22, 44);
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Controls.Add(this.lblHeaderSub);

            // Логин (только чтение)
            this.lblLoginLabel.Text = "🔒 Логин (нельзя изменить)"; this.lblLoginLabel.Font = lf;
            this.lblLoginLabel.ForeColor = System.Drawing.Color.FromArgb(100,116,139); this.lblLoginLabel.AutoSize = true;
            this.lblLoginLabel.Location = new System.Drawing.Point(x, y);
            this.txtLogin.Location = new System.Drawing.Point(x, y+22); this.txtLogin.Size = new System.Drawing.Size(w, 28);
            this.txtLogin.Font = inf; this.txtLogin.BackColor = System.Drawing.Color.FromArgb(25,25,45); this.txtLogin.ForeColor = ifg;
            this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.txtLogin.ReadOnly = true;
            y += g;

            // ФИО
            this.lblNameLabel.Text = "👤 ФИО"; this.lblNameLabel.Font = lf;
            this.lblNameLabel.ForeColor = lc; this.lblNameLabel.AutoSize = true;
            this.lblNameLabel.Location = new System.Drawing.Point(x, y);
            this.txtName.Location = new System.Drawing.Point(x, y+22); this.txtName.Size = new System.Drawing.Size(w, 28);
            this.txtName.Font = inf; this.txtName.BackColor = ibg; this.txtName.ForeColor = ifg;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += g;

            // Телефон
            this.lblPhoneLabel.Text = "📱 Телефон"; this.lblPhoneLabel.Font = lf;
            this.lblPhoneLabel.ForeColor = lc; this.lblPhoneLabel.AutoSize = true;
            this.lblPhoneLabel.Location = new System.Drawing.Point(x, y);
            this.txtPhone.Location = new System.Drawing.Point(x, y+22); this.txtPhone.Size = new System.Drawing.Size(w, 28);
            this.txtPhone.Font = inf; this.txtPhone.BackColor = ibg; this.txtPhone.ForeColor = ifg;
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += g;

            // Email
            this.lblEmailLabel.Text = "📧 Email"; this.lblEmailLabel.Font = lf;
            this.lblEmailLabel.ForeColor = lc; this.lblEmailLabel.AutoSize = true;
            this.lblEmailLabel.Location = new System.Drawing.Point(x, y);
            this.txtEmail.Location = new System.Drawing.Point(x, y+22); this.txtEmail.Size = new System.Drawing.Size(w, 28);
            this.txtEmail.Font = inf; this.txtEmail.BackColor = ibg; this.txtEmail.ForeColor = ifg;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            y += g;

            // Кнопка "Сохранить"
            this.btnSave.Text = "💾  Сохранить";
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(x, y);
            this.btnSave.Size = new System.Drawing.Size(w, 45);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            y += 62;

            // Раздел: Смена пароля
            this.lblPwSection.Text = "🔐 Смена пароля";
            this.lblPwSection.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPwSection.ForeColor = lc; this.lblPwSection.AutoSize = true;
            this.lblPwSection.Location = new System.Drawing.Point(x, y); y += 30;

            this.lblOldPwLabel.Text = "🔑 Текущий"; this.lblOldPwLabel.Font = lf;
            this.lblOldPwLabel.ForeColor = lc; this.lblOldPwLabel.AutoSize = true;
            this.lblOldPwLabel.Location = new System.Drawing.Point(x, y);
            this.txtOldPw.Location = new System.Drawing.Point(x, y+22); this.txtOldPw.Size = new System.Drawing.Size(195, 28);
            this.txtOldPw.Font = inf; this.txtOldPw.BackColor = ibg; this.txtOldPw.ForeColor = ifg;
            this.txtOldPw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOldPw.UseSystemPasswordChar = true;

            this.lblNewPwLabel.Text = "🔑 Новый"; this.lblNewPwLabel.Font = lf;
            this.lblNewPwLabel.ForeColor = lc; this.lblNewPwLabel.AutoSize = true;
            this.lblNewPwLabel.Location = new System.Drawing.Point(x+215, y);
            this.txtNewPw.Location = new System.Drawing.Point(x+215, y+22); this.txtNewPw.Size = new System.Drawing.Size(205, 28);
            this.txtNewPw.Font = inf; this.txtNewPw.BackColor = ibg; this.txtNewPw.ForeColor = ifg;
            this.txtNewPw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewPw.UseSystemPasswordChar = true;
            y += 58;

            // Кнопка "Сменить пароль"
            this.btnChangePw.Text = "🔐  Сменить пароль";
            this.btnChangePw.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChangePw.Location = new System.Drawing.Point(x, y);
            this.btnChangePw.Size = new System.Drawing.Size(w, 42);
            this.btnChangePw.Click += new System.EventHandler(this.btnChangePw_Click);

            // Форма
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize = new System.Drawing.Size(480, 600);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblLoginLabel); this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblNameLabel); this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblPhoneLabel); this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblEmailLabel); this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblPwSection);
            this.Controls.Add(this.lblOldPwLabel); this.Controls.Add(this.txtOldPw);
            this.Controls.Add(this.lblNewPwLabel); this.Controls.Add(this.txtNewPw);
            this.Controls.Add(this.btnChangePw);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Профиль";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
