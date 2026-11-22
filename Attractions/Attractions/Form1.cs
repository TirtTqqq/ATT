using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Attractions
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbRole.Items.Add("Сотрудник");
            cbRole.Items.Add("Посетитель");
            cbRole.SelectedIndex = 0;
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Проверка на пустые поля
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Пожалуйста, заполните логин и пароль.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbRole.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите роль.", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Определяем таблицу и имя колонки логина по роли
            string tableName;
            string loginColumn = "Login";

            string role = cbRole.SelectedItem.ToString();

            if (role == "Сотрудник")
            {
                tableName = "Users";
                loginColumn = "Login";
            }
            else // "Посетитель"
            {
                tableName = "customers";
                loginColumn = "Login"; // при необходимости замените на "Email"
            }

            // 3. Выполняем запрос к базе
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = $"SELECT COUNT(1) FROM {tableName} " +
                                   $"WHERE {loginColumn} = @login AND Password = @password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count == 1)
                        {

                            // === ПЕРЕХОД ПО РОЛИ ===
                            if (role == "Сотрудник")
                            {
                                // Открываем AdminPanel — только для сотрудников
                                AdminPanel adminForm = new AdminPanel();
                                adminForm.Show();
                            }
                            else // "Посетитель"
                            {
                                // Открываем UserPanel — только для посетителей
                                UserPanel userForm = new UserPanel();
                                userForm.Show();
                            }

                            this.Hide(); // скрываем форму логина
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных: " + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void llRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Здесь будет переход на форму регистрации.", "Информация");
        }
    }
}