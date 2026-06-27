using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class ManageUsersForm : Form
    {
        public ManageUsersForm()
        {
            InitializeComponent();

            DarkTheme.StyleDataGridView(dgvUsers);
            ApplyButtonStyles();

            Load += (s, e) => LoadUsers();
        }

        private void ApplyButtonStyles()
        {
            DarkTheme.ApplyGradientButton(btnChangeRole,
                DarkTheme.AccentPurple, Color.FromArgb(79, 70, 229));

            DarkTheme.ApplyGradientButton(btnToggleBlock,
                DarkTheme.AccentRed, Color.FromArgb(185, 28, 28));

            DarkTheme.ApplyGradientButton(btnResetPassword,
                DarkTheme.AccentOrange, Color.FromArgb(217, 119, 6));

            DarkTheme.ApplyGradientButton(btnEditCredentials,
                DarkTheme.AccentNeonGreen, DarkTheme.AccentCyan);

            DarkTheme.ApplyGradientButton(btnDeleteUser,
                Color.FromArgb(120, 30, 30), Color.FromArgb(80, 20, 20));

            DarkTheme.ApplyGradientButton(btnRefresh,
                DarkTheme.AccentCyan, Color.FromArgb(8, 145, 178));
        }

        private void LoadUsers()
        {
            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetAuthConnection())
                {
                    DataTable users = DatabaseHelper.ExecuteQuery(conn,
                        @"SELECT UserID, [Login], FullName, Phone,
                                 Email, [Role], RegisterDate, IsBlocked
                          FROM Users
                          ORDER BY UserID");

                    dgvUsers.DataSource = users;

                    RenameColumns();
                    SetUserColumnWidths();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenameColumns()
        {
            if (dgvUsers.Columns.Contains("UserID"))
                dgvUsers.Columns["UserID"].HeaderText = "ID";

            if (dgvUsers.Columns.Contains("Login"))
                dgvUsers.Columns["Login"].HeaderText = "Логин";

            if (dgvUsers.Columns.Contains("FullName"))
                dgvUsers.Columns["FullName"].HeaderText = "ФИО";

            if (dgvUsers.Columns.Contains("Phone"))
                dgvUsers.Columns["Phone"].HeaderText = "Телефон";

            if (dgvUsers.Columns.Contains("Email"))
                dgvUsers.Columns["Email"].HeaderText = "Email";

            if (dgvUsers.Columns.Contains("Role"))
                dgvUsers.Columns["Role"].HeaderText = "Роль";

            if (dgvUsers.Columns.Contains("RegisterDate"))
                dgvUsers.Columns["RegisterDate"].HeaderText = "Дата";

            if (dgvUsers.Columns.Contains("IsBlocked"))
                dgvUsers.Columns["IsBlocked"].HeaderText = "Бан";
        }

        private void SetUserColumnWidths()
        {
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvUsers.ScrollBars = ScrollBars.Both;

            if (dgvUsers.Columns.Contains("UserID"))
                dgvUsers.Columns["UserID"].Width = 50;

            if (dgvUsers.Columns.Contains("Login"))
                dgvUsers.Columns["Login"].Width = 130;

            if (dgvUsers.Columns.Contains("FullName"))
                dgvUsers.Columns["FullName"].Width = 220;

            if (dgvUsers.Columns.Contains("Phone"))
                dgvUsers.Columns["Phone"].Width = 155;

            if (dgvUsers.Columns.Contains("Email"))
                dgvUsers.Columns["Email"].Width = 210;

            if (dgvUsers.Columns.Contains("Role"))
                dgvUsers.Columns["Role"].Width = 120;

            if (dgvUsers.Columns.Contains("RegisterDate"))
                dgvUsers.Columns["RegisterDate"].Width = 170;

            if (dgvUsers.Columns.Contains("IsBlocked"))
                dgvUsers.Columns["IsBlocked"].Width = 95;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvUsers.DataSource is DataTable table)
            {
                string query = txtSearch.Text.Trim().Replace("'", "''");

                table.DefaultView.RowFilter = string.IsNullOrEmpty(query)
                    ? ""
                    : $"Login LIKE '%{query}%' OR FullName LIKE '%{query}%'";
            }
        }

        private DataGridViewRow GetSelectedUser()
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пользователя из списка!",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return dgvUsers.SelectedRows[0];
        }

        private int GetSelectedUserId()
        {
            DataGridViewRow row = GetSelectedUser();
            if (row == null)
                return -1;

            int userId = Convert.ToInt32(row.Cells["UserID"].Value);

            if (userId == CurrentUser.UserID)
            {
                MessageBox.Show("Нельзя изменять собственную учётную запись.",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1;
            }

            return userId;
        }

        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GetSelectedUser();
            if (row == null) return;

            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            string login = row.Cells["Login"].Value.ToString();
            string currentRole = row.Cells["Role"].Value.ToString();

            if (userId == CurrentUser.UserID)
            {
                MessageBox.Show("Нельзя изменить свою роль.",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newRole = currentRole == "Admin" ? "User" : "Admin";

            if (MessageBox.Show($"Сменить роль пользователя {login}?\n{currentRole} → {newRole}",
                "CyberZone", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetAuthConnection())
                {
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Users SET [Role]=? WHERE UserID=?",
                        new OleDbParameter("@role", newRole),
                        new OleDbParameter("@uid", userId));
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка смены роли:\n" + ex.Message);
            }
        }

        private void btnToggleBlock_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GetSelectedUser();
            if (row == null) return;

            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            string login = row.Cells["Login"].Value.ToString();
            bool isBlocked = Convert.ToBoolean(row.Cells["IsBlocked"].Value);

            if (userId == CurrentUser.UserID)
            {
                MessageBox.Show("Нельзя заблокировать себя.",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string action = isBlocked ? "Разблокировать" : "Заблокировать";

            if (MessageBox.Show($"{action} пользователя {login}?",
                "CyberZone", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetAuthConnection())
                {
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Users SET IsBlocked=? WHERE UserID=?",
                        new OleDbParameter("@blocked", !isBlocked),
                        new OleDbParameter("@uid", userId));
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка блокировки:\n" + ex.Message);
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GetSelectedUser();
            if (row == null) return;

            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            string login = row.Cells["Login"].Value.ToString();

            string newPassword = ShowPasswordDialog(login);
            if (newPassword == null) return;

            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetAuthConnection())
                {
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Users SET [Password]=? WHERE UserID=?",
                        new OleDbParameter("@pw", newPassword),
                        new OleDbParameter("@uid", userId));
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сброса пароля:\n" + ex.Message);
            }
        }

        private string ShowPasswordDialog(string login)
        {
            Form dlg = new Form
            {
                Text = "Сброс пароля",
                Size = new Size(380, 210),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                BackColor = DarkTheme.BgDark
            };

            Label lblUser = new Label
            {
                Text = login,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = DarkTheme.TextPrimary,
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblPassword = new Label
            {
                Text = "Новый пароль:",
                Font = new Font("Segoe UI", 10F),
                ForeColor = DarkTheme.AccentPurpleLight,
                Location = new Point(20, 50),
                AutoSize = true
            };

            TextBox txtPassword = new TextBox
            {
                Location = new Point(20, 73),
                Size = new Size(320, 28),
                Text = "pass1234"
            };

            DarkTheme.StyleTextBox(txtPassword);

            Button btnOk = new Button
            {
                Text = "Установить",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Location = new Point(20, 118),
                Size = new Size(320, 45)
            };

            DarkTheme.ApplyGradientButton(btnOk,
                DarkTheme.AccentPurple, DarkTheme.AccentNeonGreen);

            string result = null;

            btnOk.Click += (s, e) =>
            {
                if (txtPassword.Text.Length < 4)
                {
                    MessageBox.Show("Минимум 4 символа.");
                    return;
                }

                result = txtPassword.Text;
                dlg.Close();
            };

            dlg.Controls.Add(lblUser);
            dlg.Controls.Add(lblPassword);
            dlg.Controls.Add(txtPassword);
            dlg.Controls.Add(btnOk);

            dlg.ShowDialog();

            return result;
        }

        private void btnEditCredentials_Click(object sender, EventArgs e)
        {
            int userId = GetSelectedUserId();
            if (userId < 0) return;

            string login = dgvUsers.SelectedRows[0].Cells["Login"].Value?.ToString() ?? "";

            using (EditUserCredentialsForm form = new EditUserCredentialsForm(userId, login))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadUsers();
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = GetSelectedUser();
            if (row == null) return;

            int userId = Convert.ToInt32(row.Cells["UserID"].Value);
            string login = row.Cells["Login"].Value.ToString();

            if (userId == CurrentUser.UserID)
            {
                MessageBox.Show("Нельзя удалить себя.",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection mainConn = DatabaseHelper.GetMainConnection())
                {
                    int activeSessions = Convert.ToInt32(DatabaseHelper.ExecuteScalar(mainConn,
                        "SELECT COUNT(*) FROM Bookings WHERE UserID=? AND [Status]='Active'",
                        new OleDbParameter("@uid", userId)));

                    if (activeSessions > 0)
                    {
                        MessageBox.Show("У пользователя есть активные сеансы. Сначала завершите их.");
                        return;
                    }
                }

                if (MessageBox.Show($"Удалить пользователя {login}?",
                    "CyberZone", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                using (OleDbConnection conn = DatabaseHelper.GetAuthConnection())
                {
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "DELETE FROM Users WHERE UserID=?",
                        new OleDbParameter("@uid", userId));
                }

                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления:\n" + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadUsers();
        }
    }
}
