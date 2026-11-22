using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Attractions
{
    public partial class AdminPanel : Form
    {
        // Ваша строка подключения
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        public AdminPanel()
        {
            InitializeComponent();
        }

        // При загрузке формы сразу показываем билеты
        private void AdminPanel_Load(object sender, EventArgs e)
        {
            LoadTickets();
        }

        // МЕТОД 1: Загрузка проданных билетов
        private void LoadTickets()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Сложный запрос: соединяем 3 таблицы
                    string query = @"
                        SELECT 
                            t.Id AS [Код билета],
                            a.name AS [Аттракцион],
                            c.Login AS [Пользователь],
                            c.Phone AS [Телефон],
                            t.mesto AS [Место],
                            t.price AS [Цена (руб.)],
                            t.visitdata AS [Дата покупки]
                        FROM tickets t
                        JOIN attractions a ON t.attractionsid = a.Id
                        JOIN customers c ON t.customerid = c.Id
                        ORDER BY t.Id DESC"; // Сначала новые билеты

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt; // Привязываем данные к таблице
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки билетов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // МЕТОД 2: Загрузка списка пользователей
        private void LoadUsers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Простой запрос к одной таблице
                    string query = "SELECT Id AS [Код], Login AS [Логин], Email AS [Почта], Phone AS [Телефон] FROM customers ORDER BY Id DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Кнопка "Проданные билеты"
        private void btnShowTickets_Click(object sender, EventArgs e)
        {
            LoadTickets();
        }

        // Кнопка "Пользователи"
        private void btnShowUsers_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnBack_Click_1(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }
    }
}