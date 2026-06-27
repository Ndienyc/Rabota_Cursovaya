namespace CyberClub
{
    partial class MyBookingsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.DataGridView gridBookings;
        private System.Windows.Forms.Button btnEnd;

        protected override void Dispose(bool disposing)
        { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            gridBookings = new DataGridView();
            btnEnd = new Button();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridBookings).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(6, 182, 212);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(830, 75);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(177, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📋 Мои сеансы";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(186, 230, 253);
            lblSubtitle.Location = new Point(22, 44);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(280, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Выберите активный сеанс для завершения";
            // 
            // gridBookings
            // 
            gridBookings.Location = new Point(20, 90);
            gridBookings.Name = "gridBookings";
            gridBookings.Size = new Size(790, 350);
            gridBookings.TabIndex = 1;
            // 
            // btnEnd
            // 
            btnEnd.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnEnd.Location = new Point(20, 455);
            btnEnd.Name = "btnEnd";
            btnEnd.Size = new Size(790, 55);
            btnEnd.TabIndex = 2;
            btnEnd.Text = "\U0001f6d1  Завершить сеанс";
            btnEnd.Click += btnEnd_Click;
            // 
            // MyBookingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 15, 26);
            ClientSize = new Size(830, 548);
            Controls.Add(panelHeader);
            Controls.Add(gridBookings);
            Controls.Add(btnEnd);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MyBookingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Мои сеансы";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)gridBookings).EndInit();
            ResumeLayout(false);
        }
    }
}
