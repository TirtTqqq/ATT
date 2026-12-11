using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Attractions
{
    public partial class AdminPanel : Form
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        public AdminPanel()
        {
            InitializeComponent();
        }

        private void AdminPanel_Load(object sender, EventArgs e)
        {
            LoadTickets();
        }

        // Вспомогательный метод для скрытия/показа кнопок
        private void UpdateButtonsVisibility(bool showBanButton, bool showCancelButton)
        {
            foreach (Control control in this.Controls)
            {
                if (control is Button btn)
                {
                    if (btn.Text.ToLower().Contains("заблокировать")) btn.Visible = showBanButton;
                    if (btn.Text.ToLower().Contains("погасить")) btn.Visible = showCancelButton;
                }
            }
        }

        // ================== ЗАГРУЗКА БИЛЕТОВ ==================
        private void LoadTickets()
        {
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
                            t.mesto AS [Место],
                            t.price AS [Цена],
                            t.visitdata AS [Дата]
                        FROM tickets t
                        JOIN attractions a ON t.attractionsid = a.Id
                        JOIN customers c ON t.customerid = c.Id
                        ORDER BY t.Id DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                UpdateButtonsVisibility(showBanButton: false, showCancelButton: true);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки билетов: " + ex.Message); }
        }

        // ================== ЗАГРУЗКА ПОСЕТИТЕЛЕЙ ==================
        private void LoadUsers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT Id AS [Код], Login AS [Логин], Email AS [Почта], Phone AS [Телефон], is_banned AS [Забанен] FROM customers ORDER BY Id DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                UpdateButtonsVisibility(showBanButton: true, showCancelButton: false);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки пользователей: " + ex.Message); }
        }

        // ================== ЗАГРУЗКА СОТРУДНИКОВ (btnRab) ==================
        private void btnRab_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    // Загружаем список сотрудников
                    string query = "SELECT Id AS [Код], Login AS [Логин], role AS [Роль] FROM Users ORDER BY Id DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
                // На вкладке сотрудников кнопки бана и погашения не нужны
                UpdateButtonsVisibility(showBanButton: false, showCancelButton: false);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка загрузки сотрудников: " + ex.Message); }
        }

        // ================== КНОПКИ ВКЛАДОК ==================
        private void btnShowTickets_Click(object sender, EventArgs e) { LoadTickets(); }
        private void btnShowUsers_Click(object sender, EventArgs e) { LoadUsers(); }

        // ================== БЛОКИРОВКА ==================
        private void btnBanUser_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выделите пользователя в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Код"].Value);
            string userLogin = dataGridView1.SelectedRows[0].Cells["Логин"].Value.ToString();

            if (MessageBox.Show($"Заблокировать/разблокировать «{userLogin}»?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "UPDATE customers SET is_banned = ~is_banned WHERE Id = @id";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", userId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadUsers();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }

        // ================== ПОГАСИТЬ БИЛЕТ ==================
        private void btnCancelTicket_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выделите билет в таблице, который хотите погасить.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ticketId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Код билета"].Value);

            if (MessageBox.Show("Вы уверены, что хотите погасить этот билет?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = "DELETE FROM tickets WHERE Id = @ticketId";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ticketId", ticketId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Билет успешно погашен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTickets();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка при погашении билета: " + ex.Message); }
            }
        }

        // ================== КНОПКА НАЗАД (btnBack) ==================
        private void btnBack_Click(object sender, EventArgs e)
        {
            // Находим скрытую форму авторизации и показываем её
            var loginForm = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            if (loginForm != null)
            {
                loginForm.Show();
            }
            else
            {
                Form1 newLogin = new Form1();
                newLogin.Show();
            }
            this.Close();
        }
    }
}