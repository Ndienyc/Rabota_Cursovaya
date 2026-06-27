using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class ProfileForm : Form
    {
        public ProfileForm()
        {
            InitializeComponent();

            // Применяем градиенты к кнопкам
            DarkTheme.ApplyGradientButton(btnSave,
                DarkTheme.AccentOrange, System.Drawing.Color.FromArgb(217, 119, 6));
            DarkTheme.ApplyGradientButton(btnChangePassword,
                DarkTheme.AccentPurple, DarkTheme.AccentCyan);

            // Заполняем поля данными из текущей сессии
            this.Load += (s, e) => FillFields();
        }

        // Заполняет поля формы данными текущего пользователя
        private void FillFields()
        {
            txtLogin.Text    = CurrentUser.Login;
            txtFullName.Text = CurrentUser.FullName;
            txtPhone.Text    = CurrentUser.Phone;
            txtEmail.Text    = CurrentUser.Email;
        }

        // Сохраняет изменённые данные профиля
        private void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();

            // ФИО обязательно
            if (string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("⚠️ ФИО не может быть пустым!",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetAuthConnection())
                {
                    // Обновляем данные пользователя в БД
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Users SET FullName=?, Phone=?, Email=? WHERE UserID=?",
                        new OleDbParameter("@fullName", fullName),
                        new OleDbParameter("@phone",    txtPhone.Text.Trim()),
                        new OleDbParameter("@email",    txtEmail.Text.Trim()),
                        new OleDbParameter("@uid",      CurrentUser.UserID));

                    // Обновляем данные в оперативной памяти (CurrentUser)
                    // чтобы приветствие в MainForm тоже обновилось
                    CurrentUser.FullName = fullName;
                    CurrentUser.Phone    = txtPhone.Text.Trim();
                    CurrentUser.Email    = txtEmail.Text.Trim();

                    MessageBox.Show("✅ Данные сохранены!",
                        "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Меняет пароль пользователя
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string oldPassword = txtOldPassword.Text;
            string newPassword = txtNewPassword.Text;

            // Проверяем, что оба поля заполнены
            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("⚠️ Заполните оба поля пароля!",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Новый пароль минимум 4 символа
            if (newPassword.Length < 4)
            {
                MessageBox.Show("⚠️ Новый пароль должен быть минимум 4 символа!",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var conn = DatabaseHelper.GetAuthConnection())
                {
                    // Проверяем, верен ли текущий пароль
                    int match = Convert.ToInt32(DatabaseHelper.ExecuteScalar(conn,
                        "SELECT COUNT(*) FROM Users WHERE UserID=? AND [Password]=?",
                        new OleDbParameter("@uid", CurrentUser.UserID),
                        new OleDbParameter("@pw",  oldPassword)));

                    if (match == 0)
                    {
                        MessageBox.Show("❌ Неверный текущий пароль!",
                            "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Устанавливаем новый пароль
                    DatabaseHelper.ExecuteNonQuery(conn,
                        "UPDATE Users SET [Password]=? WHERE UserID=?",
                        new OleDbParameter("@pw",  newPassword),
                        new OleDbParameter("@uid", CurrentUser.UserID));

                    MessageBox.Show("✅ Пароль успешно изменён!",
                        "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Очищаем поля пароля
                    txtOldPassword.Clear();
                    txtNewPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка смены пароля:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
