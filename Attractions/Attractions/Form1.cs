using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Attractions
{
    public partial class Form1 : Form
    {
        // Строка подключения к базе данных
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Заполняем выпадающий список ролями
            cbRole.Items.Add("Сотрудник");
            cbRole.Items.Add("Посетитель");
            cbRole.SelectedIndex = 0; // По умолчанию выбран Сотрудник

            // Скрываем символы пароля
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

            // 2. Определяем роль
            string role = cbRole.SelectedItem.ToString();

            // 3. Выполняем запрос к базе данных
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query;

                    // Формируем запрос в зависимости от роли
                    if (role == "Посетитель")
                    {
                        // Для посетителей запрашиваем колонку is_banned
                        query = "SELECT Id, Login, is_banned FROM customers WHERE Login = @login AND Password = @password";
                    }
                    else
                    {
                        // Для сотрудников колонки is_banned нет, поэтому не запрашиваем её
                        query = "SELECT Id, Login FROM Users WHERE Login = @login AND Password = @password";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // === ПРОВЕРКА НА БАН (только для посетителей) ===
                                if (role == "Посетитель")
                                {
                                    bool isBanned = Convert.ToBoolean(reader["is_banned"]);
                                    if (isBanned)
                                    {
                                        MessageBox.Show("Ваш аккаунт заблокирован администратором!", "Доступ запрещен",
                                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                        return; // Прерываем вход
                                    }
                                }

                                int userId = Convert.ToInt32(reader["Id"]);
                                string userLogin = reader["Login"].ToString();

                                // Переход по ролям
                                if (role == "Сотрудник")
                                {
                                    AdminPanel adminForm = new AdminPanel();
                                    adminForm.Show();
                                }
                                else
                                {
                                    UserPanel userForm = new UserPanel();
                                    userForm.UserId = userId; // Передаем ID в панель пользователя
                                    userForm.Show();
                                }

                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль.", "Ошибка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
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

        // Метод для ссылки регистрации (добавлен _1, чтобы совпадало с дизайнером)
        private void llRegister_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register regForm = new Register();
            regForm.ShowDialog();
        }
    }
}