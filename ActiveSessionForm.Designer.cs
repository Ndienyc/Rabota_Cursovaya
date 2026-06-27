namespace CyberClub
{
    partial class ActiveSessionForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblComputer;
        private System.Windows.Forms.Label lblZone;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblPlannedEnd;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExtend;
        private System.Windows.Forms.Button btnEnd;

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
            this.lblComputer = new System.Windows.Forms.Label();
            this.lblZone = new System.Windows.Forms.Label();
            this.lblStart = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblPlannedEnd = new System.Windows.Forms.Label();
            this.lblCost = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExtend = new System.Windows.Forms.Button();
            this.btnEnd = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 75;

            // lblTitle
            this.lblTitle.Text = "Активный сеанс";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);

            // lblSubtitle
            this.lblSubtitle.Text = "Текущий сеанс, продление и завершение";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(167, 243, 208);
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(22, 44);

            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);

            System.Drawing.Font infoFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            System.Drawing.Color infoColor = System.Drawing.Color.FromArgb(226, 232, 240);

            this.lblComputer.Font = infoFont;
            this.lblComputer.ForeColor = infoColor;
            this.lblComputer.AutoSize = true;
            this.lblComputer.Location = new System.Drawing.Point(30, 100);

            this.lblZone.Font = infoFont;
            this.lblZone.ForeColor = infoColor;
            this.lblZone.AutoSize = true;
            this.lblZone.Location = new System.Drawing.Point(30, 135);

            this.lblStart.Font = infoFont;
            this.lblStart.ForeColor = infoColor;
            this.lblStart.AutoSize = true;
            this.lblStart.Location = new System.Drawing.Point(30, 170);

            this.lblTime.Font = infoFont;
            this.lblTime.ForeColor = infoColor;
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(30, 205);

            this.lblPlannedEnd.Font = infoFont;
            this.lblPlannedEnd.ForeColor = infoColor;
            this.lblPlannedEnd.AutoSize = true;
            this.lblPlannedEnd.Location = new System.Drawing.Point(30, 240);

            this.lblCost.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblCost.ForeColor = System.Drawing.Color.FromArgb(6, 255, 165);
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(30, 285);

            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Location = new System.Drawing.Point(30, 340);
            this.btnRefresh.Size = new System.Drawing.Size(135, 42);
            this.btnRefresh.TabStop = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnExtend.Text = "Продлить сеанс";
            this.btnExtend.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnExtend.Location = new System.Drawing.Point(175, 340);
            this.btnExtend.Size = new System.Drawing.Size(165, 42);
            this.btnExtend.TabStop = false;
            this.btnExtend.Click += new System.EventHandler(this.btnExtend_Click);

            this.btnEnd.Text = "Завершить";
            this.btnEnd.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnEnd.Location = new System.Drawing.Point(350, 340);
            this.btnEnd.Size = new System.Drawing.Size(120, 42);
            this.btnEnd.TabStop = false;
            this.btnEnd.Click += new System.EventHandler(this.btnEnd_Click);

            // ActiveSessionForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize = new System.Drawing.Size(500, 405);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.lblComputer);
            this.Controls.Add(this.lblZone);
            this.Controls.Add(this.lblStart);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblPlannedEnd);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnExtend);
            this.Controls.Add(this.btnEnd);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Активный сеанс";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

