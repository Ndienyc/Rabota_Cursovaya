using System;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            LoadClubImage();

            DarkTheme.ApplyGradientButton(btnRegister,
                DarkTheme.AccentPurple,
                DarkTheme.AccentNeonGreen);

            AcceptButton = btnRegister;
        }

        private void LoadClubImage()
        {
            try
            {
                string imagePath = Path.Combine(AppContext.BaseDirectory, "Assets", "club.png");

                if (File.Exists(imagePath))
                    picClub.Image = Image.FromFile(imagePath);
            }
            catch
            {
                // Если картинка не загрузилась, форма регистрации всё равно должна работать.
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(fullName) ||
                string.IsNullOrEmpty(login) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Заполните обязательные поля: ФИО, логин и пароль.",
                    "CyberZone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show(
                    "Пароль должен быть минимум 4 символа.",
                    "CyberZone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show(
                    "Пароли не совпадают.",
                    "CyberZone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetAuthConnection())
                {
                    int exists = Convert.ToInt32(DatabaseHelper.ExecuteScalar(conn,
                        "SELECT COUNT(*) FROM Users WHERE [Login]=?",
                        new OleDbParameter("@login", login)));

                    if (exists > 0)
                    {
                        MessageBox.Show(
                            "Логин уже занят. Выберите другой.",
                            "CyberZone",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                        return;
                    }

                    DatabaseHelper.ExecuteNonQuery(conn,
                        @"INSERT INTO Users
                            ([Login], [Password], FullName, Phone, Email,
                             [Role], RegisterDate, IsBlocked)
                          VALUES (?, ?, ?, ?, ?, 'User', Now(), False)",
                        new OleDbParameter("@login", login),
                        new OleDbParameter("@password", password),
                        new OleDbParameter("@fullName", fullName),
                        new OleDbParameter("@phone", phone),
                        new OleDbParameter("@email", email));

                    MessageBox.Show(
                        "Аккаунт успешно создан. Теперь войдите с новыми данными.",
                        "CyberZone",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при регистрации:\n" + ex.Message,
                    "CyberZone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void lnkBack_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }
    }
}
