namespace CyberClubV2
{
    partial class ZonesInfoForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── Шапка ──────────────────────────────────
        private System.Windows.Forms.Panel  panelHeader;
        private System.Windows.Forms.Label  lblTitle;
        private System.Windows.Forms.Label  lblSubtitle;

        // ── Панель карточек зон ─────────────────────
        // Карточки добавляются динамически в ZonesInfoForm.cs
        private System.Windows.Forms.Panel  panelCards;

        // ── Кнопка внизу ───────────────────────────
        private System.Windows.Forms.Button btnAllComputers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader     = new System.Windows.Forms.Panel();
            this.lblTitle        = new System.Windows.Forms.Label();
            this.lblSubtitle     = new System.Windows.Forms.Label();
            this.panelCards      = new System.Windows.Forms.Panel();
            this.btnAllComputers = new System.Windows.Forms.Button();

            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            // ── Шапка ───────────────────────────────────────────────────
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.panelHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height    = 75;

            this.lblTitle.Text      = "🌐 Зоны и тарифы";
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Location  = new System.Drawing.Point(20, 10);

            this.lblSubtitle.Text      = "Нажмите на зону для бронирования";
            this.lblSubtitle.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(167, 243, 208);
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.AutoSize  = true;
            this.lblSubtitle.Location  = new System.Drawing.Point(22, 44);

            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblSubtitle);

            // ── Панель для карточек зон ──────────────────────────────────
            // Карточки будут добавлены в LoadZones() после загрузки из БД
            this.panelCards.Location  = new System.Drawing.Point(15, 85);
            this.panelCards.Size      = new System.Drawing.Size(750, 220);
            this.panelCards.BackColor = System.Drawing.Color.Transparent;
            this.panelCards.Name      = "panelCards";

            // ── Кнопка "Все свободные ПК" ────────────────────────────────
            this.btnAllComputers.Text     = "🔍  Все свободные ПК";
            this.btnAllComputers.Font     = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAllComputers.Location = new System.Drawing.Point(15, 315);
            this.btnAllComputers.Size     = new System.Drawing.Size(750, 48);
            this.btnAllComputers.Name     = "btnAllComputers";
            this.btnAllComputers.Click   += new System.EventHandler(this.btnAllComputers_Click);

            // ── Настройки формы ──────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(15, 15, 26);
            this.ClientSize          = new System.Drawing.Size(780, 380);
            this.DoubleBuffered      = true;
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text                = "Зоны и тарифы";

            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelCards);
            this.Controls.Add(this.btnAllComputers);

            this.panelHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
