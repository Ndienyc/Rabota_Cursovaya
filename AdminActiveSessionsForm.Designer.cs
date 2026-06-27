namespace CyberClubV2
{
    partial class AdminActiveSessionsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.DataGridView dgvSessions;
        private System.Windows.Forms.Button btnComplete;
        private System.Windows.Forms.Button btnExtend;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvSessions = new System.Windows.Forms.DataGridView();
            this.btnComplete = new System.Windows.Forms.Button();
            this.btnExtend = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).BeginInit();
            this.SuspendLayout();

            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 82;

            this.lblTitle.Text = "Активные сеансы";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 12);

            this.lblCount.Text = "Активных сеансов: 0";
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(167, 243, 208);
            this.lblCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(27, 50);

            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblCount);

            this.dgvSessions.Location = new System.Drawing.Point(24, 105);
            this.dgvSessions.Size = new System.Drawing.Size(1010, 385);

            this.btnComplete.Text = "Завершить сеанс";
            this.btnComplete.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnComplete.Location = new System.Drawing.Point(24, 510);
            this.btnComplete.Size = new System.Drawing.Size(320, 45);
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);

            this.btnExtend.Text = "Продлить сеанс";
            this.btnExtend.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnExtend.Location = new System.Drawing.Point(367, 510);
            this.btnExtend.Size = new System.Drawing.Size(320, 45);
            this.btnExtend.Click += new System.EventHandler(this.btnExtend_Click);

            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Location = new System.Drawing.Point(710, 510);
            this.btnRefresh.Size = new System.Drawing.Size(320, 45);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize = new System.Drawing.Size(1060, 575);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.dgvSessions);
            this.Controls.Add(this.btnComplete);
            this.Controls.Add(this.btnExtend);
            this.Controls.Add(this.btnRefresh);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Активные сеансы";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSessions)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
