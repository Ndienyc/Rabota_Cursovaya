using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace StudyAdmin
{
    public partial class UsersForm : Form
    {
        public UsersForm() { InitializeComponent(); }
        private void UsersForm_Load(object sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            try
            {
                using (var c = DatabaseHelper.GetAuthConnection())
                {
                    dgv.DataSource = DatabaseHelper.ExecuteQuery(c, "SELECT UserID, Login, FullName, Role, IsBlocked FROM Users ORDER BY UserID");
                    lblCount.Text = $"Всего: {dgv.Rows.Count}";
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["UserID"].Value);
            var f = new EditUserForm(id);
            if (f.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnBlock_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["UserID"].Value);
            bool blocked = Convert.ToBoolean(dgv.CurrentRow.Cells["IsBlocked"].Value);
            string action = blocked ? "разблокировать" : "заблокировать";
            if (MessageBox.Show($"Вы хотите {action} пользователя?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (var c = DatabaseHelper.GetAuthConnection())
                    DatabaseHelper.ExecuteNonQuery(c, "UPDATE Users SET IsBlocked=? WHERE UserID=?",
                        new OleDbParameter("@b", !blocked), new OleDbParameter("@id", id));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["UserID"].Value);
            string currentRole = dgv.CurrentRow.Cells["Role"].Value.ToString()!;
            string newRole = currentRole == "Admin" ? "Teacher" : "Admin";
            if (MessageBox.Show($"Сменить роль на \"{newRole}\"?", "Подтверждение", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                using (var c = DatabaseHelper.GetAuthConnection())
                    DatabaseHelper.ExecuteNonQuery(c, "UPDATE Users SET Role=? WHERE UserID=?",
                        new OleDbParameter("@r", newRole), new OleDbParameter("@id", id));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["UserID"].Value);
            if (MessageBox.Show("Удалить пользователя?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                using (var c = DatabaseHelper.GetAuthConnection())
                    DatabaseHelper.ExecuteNonQuery(c, "DELETE FROM Users WHERE UserID=?", new OleDbParameter("@id", id));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadData();
    }
}
