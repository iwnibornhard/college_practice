
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class LoginForm : Form
    {
        public string ConnectionString { get; private set; }
        public string UserLogin { get; private set; }
        private int attempts = 3;

        public LoginForm()
        {
            InitializeComponent();
            textBoxPassword.UseSystemPasswordChar = true;

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.Text = "Авторизация";
        }

        private async void buttonAuth_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.");
                textBoxLogin.Focus();
                return;
            }

            var builder = new SqlConnectionStringBuilder
            {
                DataSource = "(local)",
                InitialCatalog = "practiceBrokerageFirmDB",
                UserID = login,
                Password = password,
                TrustServerCertificate = true
            };

            try
            {
                buttonAuth.Enabled = false;

                using (var connection = new SqlConnection(builder.ConnectionString))
                {
                    await connection.OpenAsync();
                }
                UserLogin = login;
                ConnectionString = builder.ConnectionString;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 18456)
                {
                    attempts--;

                    MessageBox.Show(
                        "Неверный логин или пароль.",
                        "Ошибка авторизации",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    if (attempts <= 0)
                    {
                        MessageBox.Show("Попытки исчерпаны.");
                        DialogResult = DialogResult.Cancel;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show($"Осталось попыток: {attempts}.");
                    }
                }
                else
                {
                    MessageBox.Show(
                        $"Ошибка подключения к SQL Server.\nКод: {ex.Number}\n{ex.Message}",
                        "Ошибка подключения",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                buttonAuth.Enabled = true;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBoxPassword.UseSystemPasswordChar = false;

            }
            else textBoxPassword.UseSystemPasswordChar = true;

        }
    }
}
