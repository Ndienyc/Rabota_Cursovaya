using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class ManageComputersForm : Form
    {
        public ManageComputersForm()
        {
            InitializeComponent();
            DarkTheme.StyleDataGridView(dgvComputers);
            ApplyButtonStyles();
            Load += (s, e) => LoadComputers();
        }

        private void ApplyButtonStyles()
        {
            DarkTheme.ApplyGradientButton(btnSetAvailable,
                Color.FromArgb(5, 150, 105), Color.FromArgb(16, 185, 129));
            btnSetAvailable.ForeColor = DarkTheme.BgDark;

            DarkTheme.ApplyGradientButton(btnSetRepair,
                DarkTheme.AccentOrange, Color.FromArgb(217, 119, 6));

            DarkTheme.ApplyGradientButton(btnSetOccupied,
                DarkTheme.AccentRed, Color.FromArgb(185, 28, 28));

            DarkTheme.ApplyGradientButton(btnRefresh,
                DarkTheme.AccentCyan, Color.FromArgb(8, 145, 178));
        }

        private void LoadComputers()
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    // Запрос в Access без Zones: qryAdminComputers.
                    DataTable computers = DatabaseHelper.ExecuteQueryByName(conn, "qryAdminComputers");
                    dgvComputers.DataSource = computers;
                    RenameColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ПК:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenameColumns()
        {
            if (dgvComputers.Columns.Contains("ComputerID"))
            {
                dgvComputers.Columns["ComputerID"].HeaderText = "ID";
                dgvComputers.Columns["ComputerID"].Width = 45;
            }

            if (dgvComputers.Columns.Contains("ComputerName"))
                dgvComputers.Columns["ComputerName"].HeaderText = "ПК";

            if (dgvComputers.Columns.Contains("Specs"))
                dgvComputers.Columns["Specs"].HeaderText = "Характеристики";

            if (dgvComputers.Columns.Contains("Status"))
                dgvComputers.Columns["Status"].HeaderText = "Статус";

            if (dgvComputers.Columns.Contains("PricePerHour"))
                dgvComputers.Columns["PricePerHour"].HeaderText = "Руб/ч";
        }

        private void ChangeStatus(string newStatus)
        {
            if (dgvComputers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите ПК из списка!",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int computerId = Convert.ToInt32(dgvComputers.SelectedRows[0].Cells["ComputerID"].Value);
            string pcName = dgvComputers.SelectedRows[0].Cells["ComputerName"].Value.ToString();

            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetMainConnection())
                {
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Computers SET [Status]=? WHERE ComputerID=?",
                        new OleDbParameter("@status", newStatus),
                        new OleDbParameter("@pc", computerId));

                    MessageBox.Show($"{pcName} → {newStatus}",
                        "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadComputers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка смены статуса:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSetAvailable_Click(object sender, EventArgs e) => ChangeStatus("Available");
        private void btnSetRepair_Click(object sender, EventArgs e) => ChangeStatus("Repair");
        private void btnSetOccupied_Click(object sender, EventArgs e) => ChangeStatus("Occupied");
        private void btnRefresh_Click(object sender, EventArgs e) => LoadComputers();
    }
}
