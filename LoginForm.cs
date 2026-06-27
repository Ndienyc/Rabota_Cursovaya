using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CyberClubV2
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            LoadClubImage();

            DarkTheme.ApplyGradientButton(btnLogin,
                DarkTheme.AccentPurple, DarkTheme.AccentCyan);

            AcceptButton = btnLogin;
        }

        /// <summary>
        /// Загружает тематическую картинку компьютерного клуба.
        /// Файл должен лежать рядом с exe по пути Assets\club.png.
        /// </summary>
        private void LoadClubImage()
        {
            try
            {
                string imagePath = Path.Combine(AppContext.BaseDirectory, "Assets", "club.png");

                if (File.Exists(imagePath))
                {
                    // Используем картинку как вертикальный баннер всей левой панели.
                    panelLeft.BackgroundImage = Image.FromFile(imagePath);
                    panelLeft.BackgroundImageLayout = ImageLayout.Stretch;

                    // Старый PictureBox больше не нужен, чтобы не дублировать изображение.
                    picClub.Visible = false;
                }
            }
            catch
            {
                // Если картинка не загрузилась, форма всё равно должна открыться.
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!",
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetAuthConnection())
                {
                    DataTable table = DatabaseHelper.ExecuteQuery(conn,
                        "SELECT * FROM Users WHERE [Login]=? AND [Password]=?",
                        new OleDbParameter("@login", login),
                        new OleDbParameter("@password", password));

                    if (table.Rows.Count == 0)
                    {
                        MessageBox.Show("Неверный логин или пароль!",
                            "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    DataRow user = table.Rows[0];

                    if (Convert.ToBoolean(user["IsBlocked"]))
                    {
                        MessageBox.Show("Аккаунт заблокирован. Обратитесь к администратору.",
                            "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    CurrentUser.UserID = Convert.ToInt32(user["UserID"]);
                    CurrentUser.Login = user["Login"].ToString();
                    CurrentUser.FullName = user["FullName"].ToString();
                    CurrentUser.Phone = user["Phone"]?.ToString() ?? "";
                    CurrentUser.Email = user["Email"]?.ToString() ?? "";
                    CurrentUser.Role = user["Role"].ToString();

                    Hide();

                    Form mainForm = CurrentUser.IsAdmin
                        ? (Form)new AdminMainForm()
                        : new MainForm();

                    mainForm.FormClosed += (s, args) =>
                    {
                        CurrentUser.Clear();
                        txtPassword.Clear();
                        Show();
                    };

                    mainForm.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных:\n" + ex.Message,
                    "CyberZone", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Hide();

            RegisterForm registerForm = new RegisterForm();
            registerForm.FormClosed += (s, args) => Show();
            registerForm.Show();
        }
    }
}

