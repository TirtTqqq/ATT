using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Attractions
{
    public partial class Form1 : Form
    {
        // Строка подключения к вашей базе данных
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
            // Фиксируем размер окна (по вашему прошлому запросу)
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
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

            // 2. Определяем таблицу по роли
            string tableName;
            string role = cbRole.SelectedItem.ToString();

            if (role == "Сотрудник")
            {
                tableName = "Users";
            }
            else // "Посетитель"
            {
                tableName = "customers";
            }

            // 3. Выполняем запрос к базе
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Для сотрудников мы дополнительно запрашиваем AttractionId
                    string query;
                    if (role == "Сотрудник")
                    {
                        query = "SELECT Id, Login, AttractionId FROM Users WHERE Login = @login AND Password = @password";
                    }
                    else
                    {
                        query = "SELECT Id, Login FROM customers WHERE Login = @login AND Password = @password";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Если пользователь найден
                            {
                                int userId = Convert.ToInt32(reader["Id"]);

                                // === ПЕРЕХОД ПО РОЛИ ===
                                if (role == "Сотрудник")
                                {
                                    // Получаем AttractionId (если там NULL, значит это админ)
                                    int? attractionId = null;
                                    if (reader["AttractionId"] != DBNull.Value)
                                    {
                                        attractionId = Convert.ToInt32(reader["AttractionId"]);
                                    }

                                    // Передаем ID в панель (или null, если это админ)
                                    AdminPanel adminForm = new AdminPanel(attractionId);
                                    adminForm.Show();
                                }
                                else // "Посетитель"
                                {
                                    UserPanel userForm = new UserPanel();
                                    userForm.UserId = userId;
                                    userForm.Show();
                                }

                                this.Close(); // Закрываем форму входа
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

        private void llRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register regForm = new Register();
            regForm.ShowDialog();
        }
    }
}