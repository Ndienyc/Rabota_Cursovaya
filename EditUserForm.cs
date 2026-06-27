using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace StudyAdmin
{
    public partial class EditUserForm : Form
    {
        private int _userId;

        public EditUserForm(int userId)
        {
            _userId = userId;
            InitializeComponent();
        }

        private void EditUserForm_Load(object sender, EventArgs e)
        {
            try
            {
                using (var c = DatabaseHelper.GetAuthConnection())
                {
                    var dt = DatabaseHelper.ExecuteQuery(c,
                        "SELECT Login, [Password], FullName FROM Users WHERE UserID=?",
                        new OleDbParameter("@id", _userId));
                    if (dt.Rows.Count > 0)
                    {
                        txtLogin.Text = dt.Rows[0]["Login"].ToString();
                        txtPassword.Text = dt.Rows[0]["Password"].ToString();
                        txtFullName.Text = dt.Rows[0]["FullName"].ToString();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();
            string fullName = txtFullName.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Заполните все поля.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var c = DatabaseHelper.GetAuthConnection())
                {
                    // Проверяем что логин не занят другим пользователем
                    var cnt = DatabaseHelper.ExecuteScalar(c,
                        "SELECT COUNT(*) FROM Users WHERE Login=? AND UserID<>?",
                        new OleDbParameter("@l", login),
                        new OleDbParameter("@id", _userId));
                    if (Convert.ToInt32(cnt) > 0)
                    {
                        MessageBox.Show("Этот логин уже занят другим пользователем.", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DatabaseHelper.ExecuteNonQuery(c,
                        "UPDATE Users SET Login=?, [Password]=?, FullName=? WHERE UserID=?",
                        new OleDbParameter("@l", login),
                        new OleDbParameter("@p", password),
                        new OleDbParameter("@f", fullName),
                        new OleDbParameter("@id", _userId));

                    MessageBox.Show("Данные обновлены.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
