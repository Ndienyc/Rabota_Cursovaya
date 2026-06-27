namespace CyberClubV2
{
    partial class ManageComputersForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.DataGridView dgvComputers;
        private System.Windows.Forms.Button btnSetAvailable;
        private System.Windows.Forms.Button btnSetRepair;
        private System.Windows.Forms.Button btnSetOccupied;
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
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.dgvComputers = new System.Windows.Forms.DataGridView();
            this.btnSetAvailable = new System.Windows.Forms.Button();
            this.btnSetRepair = new System.Windows.Forms.Button();
            this.btnSetOccupied = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComputers)).BeginInit();
            this.SuspendLayout();

            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(6, 182, 212);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 82;

            this.lblTitle.Text = "Управление ПК";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(24, 12);

            this.lblSubtitle.Text = "Смена статуса компьютеров";
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(186, 230, 253);
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Location = new System.Drawing.Point(27, 50);

            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);

            this.dgvComputers.Location = new System.Drawing.Point(24, 105);
            this.dgvComputers.Size = new System.Drawing.Size(1010, 385);

            int y = 505;
            int w = 320;
            int h = 48;
            int gap = 17;

            this.btnSetAvailable.Text = "Освободить";
            this.btnSetAvailable.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSetAvailable.Location = new System.Drawing.Point(24, y);
            this.btnSetAvailable.Size = new System.Drawing.Size(w, h);
            this.btnSetAvailable.Click += new System.EventHandler(this.btnSetAvailable_Click);

            this.btnSetRepair.Text = "На ремонт";
            this.btnSetRepair.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSetRepair.Location = new System.Drawing.Point(24 + w + gap, y);
            this.btnSetRepair.Size = new System.Drawing.Size(w, h);
            this.btnSetRepair.Click += new System.EventHandler(this.btnSetRepair_Click);

            this.btnSetOccupied.Text = "Занять";
            this.btnSetOccupied.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSetOccupied.Location = new System.Drawing.Point(24 + (w + gap) * 2, y);
            this.btnSetOccupied.Size = new System.Drawing.Size(w, h);
            this.btnSetOccupied.Click += new System.EventHandler(this.btnSetOccupied_Click);

            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.Location = new System.Drawing.Point(24, 568);
            this.btnRefresh.Size = new System.Drawing.Size(1010, 40);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize = new System.Drawing.Size(1060, 625);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.dgvComputers);
            this.Controls.Add(this.btnSetAvailable);
            this.Controls.Add(this.btnSetRepair);
            this.Controls.Add(this.btnSetOccupied);
            this.Controls.Add(this.btnRefresh);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Управление ПК";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComputers)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
