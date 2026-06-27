namespace CyberClubV2
{
    partial class ManageUsersForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvUsers;

        private System.Windows.Forms.Button btnChangeRole;
        private System.Windows.Forms.Button btnToggleBlock;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnEditCredentials;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dgvUsers = new System.Windows.Forms.DataGridView();

            this.btnChangeRole = new System.Windows.Forms.Button();
            this.btnToggleBlock = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnEditCredentials = new System.Windows.Forms.Button();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 82;

            this.lblTitle.Text = "Управление пользователями";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 12);

            this.lblSubtitle.Text = "Роли, блокировка, сброс паролей, изменение логина";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 210, 255);
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(27, 50);

            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);

            this.lblSearch.Text = "Поиск:";
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(24, 100);

            this.txtSearch.Location = new System.Drawing.Point(92, 98);
            this.txtSearch.Size = new System.Drawing.Size(360, 28);
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.BackColor = System.Drawing.Color.FromArgb(35, 35, 60);
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.dgvUsers.Location = new System.Drawing.Point(24, 140);
            this.dgvUsers.Size = new System.Drawing.Size(1180, 360);

            int x = 24;
            int y = 520;
            int w = 185;
            int h = 48;
            int gap = 12;

            this.btnChangeRole.Text = "Сменить роль";
            this.btnChangeRole.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnChangeRole.Location = new System.Drawing.Point(x, y);
            this.btnChangeRole.Size = new System.Drawing.Size(w, h);
            this.btnChangeRole.Click += new System.EventHandler(this.btnChangeRole_Click);

            this.btnToggleBlock.Text = "Блок/Разблок";
            this.btnToggleBlock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnToggleBlock.Location = new System.Drawing.Point(x + (w + gap), y);
            this.btnToggleBlock.Size = new System.Drawing.Size(w, h);
            this.btnToggleBlock.Click += new System.EventHandler(this.btnToggleBlock_Click);

            this.btnResetPassword.Text = "Сброс пароля";
            this.btnResetPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnResetPassword.Location = new System.Drawing.Point(x + (w + gap) * 2, y);
            this.btnResetPassword.Size = new System.Drawing.Size(w, h);
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);

            this.btnEditCredentials.Text = "Логин / Пароль";
            this.btnEditCredentials.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEditCredentials.Location = new System.Drawing.Point(x + (w + gap) * 3, y);
            this.btnEditCredentials.Size = new System.Drawing.Size(w, h);
            this.btnEditCredentials.Click += new System.EventHandler(this.btnEditCredentials_Click);

            this.btnDeleteUser.Text = "Удалить";
            this.btnDeleteUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeleteUser.Location = new System.Drawing.Point(x + (w + gap) * 4, y);
            this.btnDeleteUser.Size = new System.Drawing.Size(w, h);
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);

            this.btnRefresh.Text = "Обновить список";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Location = new System.Drawing.Point(24, 585);
            this.btnRefresh.Size = new System.Drawing.Size(1180, 42);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize = new System.Drawing.Size(1230, 645);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.btnChangeRole);
            this.Controls.Add(this.btnToggleBlock);
            this.Controls.Add(this.btnResetPassword);
            this.Controls.Add(this.btnEditCredentials);
            this.Controls.Add(this.btnDeleteUser);
            this.Controls.Add(this.btnRefresh);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Управление пользователями";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
