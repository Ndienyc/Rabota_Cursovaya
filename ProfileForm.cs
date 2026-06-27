using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CyberClub
{
    public partial class ProfileForm : Form
    {
        public ProfileForm()
        {
            InitializeComponent();
            DarkTheme.ApplyGradient(btnSave, DarkTheme.Orange, System.Drawing.Color.FromArgb(217, 119, 6));
            DarkTheme.ApplyGradient(btnChangePw, DarkTheme.Purple, DarkTheme.Cyan);

            // Заполняем поля данными текущего пользователя
            this.Load += (s, e) =>
            {
                txtLogin.Text = CurrentUser.Login;
                txtName.Text = CurrentUser.FullName;
                txtPhone.Text = CurrentUser.Phone;
                txtEmail.Text = CurrentUser.Email;
            };
        }

        // Кнопка "Сохранить" (обновляет ФИО, телефон, email)
        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name)) { MessageBox.Show("ФИО обязательно!"); return; }

            try
            {
                using (var conn = DatabaseHelper.GetAuthConnection())
                {
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Users SET FullName=?, Phone=?, Email=? WHERE UserID=?",
                        new OleDbParameter("@n", name),
                        new OleDbParameter("@p", txtPhone.Text.Trim()),
                        new OleDbParameter("@e", txtEmail.Text.Trim()),
                        new OleDbParameter("@id", CurrentUser.UserID));

                    // Обновляем данные в памяти, чтобы они сразу отобразились на главной
                    CurrentUser.FullName = name;
                    CurrentUser.Phone = txtPhone.Text.Trim();
                    CurrentUser.Email = txtEmail.Text.Trim();

                    MessageBox.Show("Сохранено!");
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка:\n" + ex.Message); }
        }

        // Кнопка "Сменить пароль"
        private void btnChangePw_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOldPw.Text) || string.IsNullOrEmpty(txtNewPw.Text))
            { MessageBox.Show("Заполните оба поля!"); return; }
            if (txtNewPw.Text.Length < 4) { MessageBox.Show("Минимум 4 символа!"); return; }

            try
            {
                using (var conn = DatabaseHelper.GetAuthConnection())
                {
                    // Проверяем, верен ли текущий пароль
                    int cnt = Convert.ToInt32(DatabaseHelper.ExecuteScalar(conn,
                        "SELECT COUNT(*) FROM Users WHERE UserID=? AND [Password]=?",
                        new OleDbParameter("@id", CurrentUser.UserID),
                        new OleDbParameter("@p", txtOldPw.Text)));
                    if (cnt == 0) { MessageBox.Show("Неверный текущий пароль!"); return; }

                    // Устанавливаем новый
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Users SET [Password]=? WHERE UserID=?",
                        new OleDbParameter("@p", txtNewPw.Text),
                        new OleDbParameter("@id", CurrentUser.UserID));

                    MessageBox.Show("Пароль изменён!");
                    txtOldPw.Clear(); txtNewPw.Clear();
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка:\n" + ex.Message); }
        }
    }
}
