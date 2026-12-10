using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Attractions
{
    public partial class AdminPanel : Form
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        private int? _attractionId;

        public AdminPanel(int? attractionId = null)
        {
            InitializeComponent();
            _attractionId = attractionId;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void AdminPanel_Load(object sender, EventArgs e)
        {
            if (_attractionId.HasValue)
            {
                if (Controls.Find("btnRab", true).Length > 0) btnRab.Visible = false;
                if (Controls.Find("btnShowUsers", true).Length > 0) btnShowUsers.Visible = false;
                this.Text = "Панель сотрудника аттракциона";
            }

            // При загрузке сразу показываем билеты (и кнопку погашения)
            LoadTickets();
        }

        // 1. ЗАГРУЗКА БИЛЕТОВ
        private void LoadTickets()
        {
            // Показываем кнопку "Погасить билет", так как мы в разделе билетов
            btnUseTicket.Visible = true;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    string query = @"
                        SELECT 
                            t.Id AS [Код билета],
                            a.name AS [Аттракцион],
                            c.Login AS [Пользователь],
                            c.Phone AS [Телефон],
                            t.mesto AS [Место],
                            t.price AS [Цена]
                        FROM tickets t
                        JOIN attractions a ON t.attractionsid = a.Id
                        JOIN customers c ON t.customerid = c.Id
                        WHERE 1=1";

                    if (_attractionId.HasValue)
                    {
                        query += " AND t.attractionsid = @attrId";
                    }

                    query += " ORDER BY t.Id DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (_attractionId.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@attrId", _attractionId.Value);
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки билетов: " + ex.Message);
            }
        }

        // 2. ПОГАШЕНИЕ (УДАЛЕНИЕ) БИЛЕТА
        private void btnUseTicket_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите билет в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ticketId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Код билета"].Value);

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите погасить (удалить) билет №{ticketId}?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM tickets WHERE Id = @id";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", ticketId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Билет успешно погашен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTickets(); // Обновляем таблицу
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении билета: " + ex.Message);
                }
            }
        }

        // 3. ЗАГРУЗКА КЛИЕНТОВ
        private void LoadUsers()
        {
            // Скрываем кнопку "Погасить билет", так как мы не в разделе билетов
            btnUseTicket.Visible = false;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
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
                MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message);
            }
        }

        // 4. ЗАГРУЗКА РАБОТНИКОВ
        private void btnRab_Click(object sender, EventArgs e)
        {
            // Скрываем кнопку "Погасить билет", так как мы не в разделе билетов
            btnUseTicket.Visible = false;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = @"
                        SELECT 
                            u.Id AS [Код],
                            u.Login AS [Логин],
                            ISNULL(a.name, 'Не назначен') AS [Аттракцион]
                        FROM Users u
                        LEFT JOIN attractions a ON u.AttractionId = a.Id
                        ORDER BY u.Id DESC";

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
                MessageBox.Show("Ошибка загрузки сотрудников: " + ex.Message);
            }
        }

        // Кнопка "Билеты"
        private void btnShowTickets_Click(object sender, EventArgs e)
        {
            LoadTickets();
        }

        // Кнопка "Пользователи"
        private void btnShowUsers_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        // Кнопка "Назад"
        private void btnBack_Click_1(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }
    }
}