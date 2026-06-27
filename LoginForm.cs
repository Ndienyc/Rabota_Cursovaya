using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace CyberClub
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            LoadClubImage();

            DarkTheme.ApplyGradient(btnLogin, DarkTheme.Purple, DarkTheme.Cyan);
            // Enter-кнопка отключена, чтобы не появлялась стандартная рамка фокуса.
        }

        private void LoadClubImage()
        {
            try
            {
                string imagePath = Path.Combine(AppContext.BaseDirectory, "Assets", "club.png");

                if (File.Exists(imagePath))
                {
                    panelLeft.BackgroundImage = Image.FromFile(imagePath);
                    panelLeft.BackgroundImageLayout = ImageLayout.Stretch;

                    picClub.Visible = false;
                }
            }
            catch
            {
                // Если картинка не загрузилась, форма входа всё равно должна открыться.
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
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            try
            {
                using (OleDbConnection conn = DatabaseHelper.GetAuthConnection())
                {
                    DataTable dt = DatabaseHelper.ExecuteQuery(conn,
                        "SELECT * FROM Users WHERE [Login]=? AND [Password]=?",
                        new OleDbParameter("@l", login),
                        new OleDbParameter("@p", password));

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Неверный логин или пароль!");
                        return;
                    }

                    DataRow user = dt.Rows[0];

                    if (Convert.ToBoolean(user["IsBlocked"]))
                    {
                        MessageBox.Show("Аккаунт заблокирован!");
                        return;
                    }

                    CurrentUser.UserID = Convert.ToInt32(user["UserID"]);
                    CurrentUser.Login = user["Login"].ToString();
                    CurrentUser.FullName = user["FullName"].ToString();
                    CurrentUser.Phone = user["Phone"]?.ToString() ?? "";
                    CurrentUser.Email = user["Email"]?.ToString() ?? "";
                    CurrentUser.Role = user["Role"].ToString();

                    Hide();

                    MainForm main = new MainForm();

                    main.FormClosed += (s, a) =>
                    {
                        CurrentUser.Clear();
                        txtPassword.Clear();
                        Show();
                    };

                    main.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД:\n" + ex.Message);
            }
        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Hide();

            RegisterForm reg = new RegisterForm();
            reg.FormClosed += (s, a) => Show();
            reg.Show();
        }
    }
}


