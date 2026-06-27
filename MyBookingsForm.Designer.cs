namespace CyberClubV2
{
    partial class MyBookingsForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── Шапка ──────────────────────────────────
        private System.Windows.Forms.Panel  panelHeader;
        private System.Windows.Forms.Label  lblTitle;
        private System.Windows.Forms.Label  lblSubtitle;

        // ── Таблица бронирований ────────────────────
        private System.Windows.Forms.DataGridView dgvBookings;

        // ── Кнопка завершения сеанса ────────────────
        private System.Windows.Forms.Button btnEndSession;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader  = new System.Windows.Forms.Panel();
            this.lblTitle     = new System.Windows.Forms.Label();
            this.lblSubtitle  = new System.Windows.Forms.Label();
            this.dgvBookings  = new System.Windows.Forms.DataGridView();
            this.btnEndSession= new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            // ── Шапка ───────────────────────────────────────────────────
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(6, 182, 212);
            this.panelHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height    = 75;

            this.lblTitle.Text      = "📋 Мои сеансы";
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Location  = new System.Drawing.Point(20, 10);

            this.lblSubtitle.Text      = "Выберите активный сеанс для завершения";
            this.lblSubtitle.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(186, 230, 253);
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.AutoSize  = true;
            this.lblSubtitle.Location  = new System.Drawing.Point(22, 44);

            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);

            // ── Таблица бронирований ─────────────────────────────────────
            this.dgvBookings.Location = new System.Drawing.Point(20, 90);
            this.dgvBookings.Size     = new System.Drawing.Size(790, 350);
            this.dgvBookings.Name     = "dgvBookings";

            // ── Кнопка завершения ────────────────────────────────────────
            this.btnEndSession.Text     = "🛑  Завершить сеанс";
            this.btnEndSession.Font     = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnEndSession.Location = new System.Drawing.Point(20, 455);
            this.btnEndSession.Size     = new System.Drawing.Size(790, 55);
            this.btnEndSession.Name     = "btnEndSession";
            this.btnEndSession.Click   += new System.EventHandler(this.btnEndSession_Click);

            // ── Настройки формы ──────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize          = new System.Drawing.Size(830, 530);
            this.DoubleBuffered      = true;
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text                = "Мои сеансы";

            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.dgvBookings);
            this.Controls.Add(this.btnEndSession);

            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
