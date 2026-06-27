using System;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CyberClub
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            LoadClubImage();

            DarkTheme.ApplyGradient(btnRegister, DarkTheme.Purple, DarkTheme.NeonGreen);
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
                // Если картинка не загрузилась, регистрация всё равно работает.
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string login = txtLogin.Text.Trim();
            string pw = txtPassword.Text;
            string cf = txtConfirm.Text;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pw))
            {
                MessageBox.Show("Заполните обязательные поля!");
                return;
            }

            if (pw != cf)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            if (pw.Length < 4)
            {
                MessageBox.Show("Пароль минимум 4 символа!");
                return;
            }

            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetAuthConnection())
                {
                    int exists = Convert.ToInt32(DatabaseHelper.ExecuteScalar(conn,
                        "SELECT COUNT(*) FROM Users WHERE [Login]=?",
                        new OleDbParameter("@l", login)));

                    if (exists > 0)
                    {
                        MessageBox.Show("Логин занят!");
                        return;
                    }

                    DatabaseHelper.ExecuteNonQuery(conn,
                        @"INSERT INTO Users ([Login],[Password],FullName,Phone,Email,[Role],RegisterDate,IsBlocked)
                          VALUES (?,?,?,?,?,'User',Now(),False)",
                        new OleDbParameter("@l", login),
                        new OleDbParameter("@p", pw),
                        new OleDbParameter("@n", name),
                        new OleDbParameter("@ph", txtPhone.Text.Trim()),
                        new OleDbParameter("@em", txtEmail.Text.Trim()));

                    MessageBox.Show("Аккаунт создан! Теперь войдите.");
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка:\n" + ex.Message);
            }
        }

        private void lnkBack_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Close();
        }
    }
}
