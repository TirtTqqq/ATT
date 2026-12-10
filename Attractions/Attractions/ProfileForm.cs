using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Attractions
{
    public partial class ProfileForm : Form
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        private int _currentUserId;

        public ProfileForm(int userId)
        {
            InitializeComponent();
            _currentUserId = userId;

            // ПРИНУДИТЕЛЬНАЯ ПРИВЯЗКА СОБЫТИЙ
            // Это гарантирует, что методы вызовутся при открытии формы
            this.Load += ProfileForm_Load;
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            LoadUserInfo();
            LoadTickets();
        }

        // 1. ЗАГРУЗКА ДАННЫХ (Логин, Телефон, Почта)
        private void LoadUserInfo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT Login, Phone, Email FROM customers WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", _currentUserId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblLogin.Text = "Логин: " + reader["Login"].ToString();
                                lblPhone.Text = "Телефон: " + reader["Phone"].ToString();
                                lblEmail.Text = "Почта: " + reader["Email"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки профиля: " + ex.Message);
            }
        }

        // 2. ЗАГРУЗКА БИЛЕТОВ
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
                            t.mesto AS [Место],
                            t.price AS [Цена],
                            t.visitdata AS [Дата]
                        FROM tickets t
                        JOIN attractions a ON t.attractionsid = a.Id
                        WHERE t.customerid = @id
                        ORDER BY t.Id DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@id", _currentUserId);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewTickets.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                // Временно меняем сообщение, чтобы вы увидели, если запрос падает
                MessageBox.Show("Ошибка загрузки билетов: " + ex.Message);
            }
        }

        // 3. СМЕНА ТЕЛЕФОНА
        private void btnChangePhone_Click(object sender, EventArgs e)
        {
            string currentPhone = lblPhone.Text.Replace("Телефон: ", "");

            string newPhone = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите новый номер телефона (начиная с +):",
                "Изменение телефона",
                currentPhone);

            if (!string.IsNullOrWhiteSpace(newPhone) && newPhone.StartsWith("+") && newPhone != currentPhone)
            {
                UpdateContactInfo("Phone", newPhone);
                LoadUserInfo();
            }
            else if (!string.IsNullOrWhiteSpace(newPhone) && !newPhone.StartsWith("+"))
            {
                MessageBox.Show("Номер должен начинаться с '+'", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // 4. СМЕНА ПОЧТЫ
        private void btnChangeEmail_Click(object sender, EventArgs e)
        {
            string currentEmail = lblEmail.Text.Replace("Почта: ", "");

            string newEmail = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите новую почту (@gmail.com или @mail.com):",
                "Изменение почты",
                currentEmail);

            if (!string.IsNullOrWhiteSpace(newEmail) &&
               (newEmail.EndsWith("@gmail.com") || newEmail.EndsWith("@mail.com")) &&
               newEmail != currentEmail)
            {
                UpdateContactInfo("Email", newEmail);
                LoadUserInfo();
            }
            else if (!string.IsNullOrWhiteSpace(newEmail))
            {
                MessageBox.Show("Почта должна заканчиваться на @gmail.com или @mail.com", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Вспомогательный метод
        private void UpdateContactInfo(string columnName, string newValue)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = $"UPDATE customers SET {columnName} = @value WHERE Id = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@value", newValue);
                        cmd.Parameters.AddWithValue("@id", _currentUserId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления данных: " + ex.Message);
            }
        }

        // 5. УДАЛЕНИЕ БИЛЕТА
        private void btnCancelTicket_Click(object sender, EventArgs e)
        {
            if (dataGridViewTickets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, выберите билет в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ticketId = Convert.ToInt32(dataGridViewTickets.SelectedRows[0].Cells["Код билета"].Value);
            string attractionName = dataGridViewTickets.SelectedRows[0].Cells["Аттракцион"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите отменить билет на «{attractionName}»?",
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
                        string query = "DELETE FROM tickets WHERE Id = @ticketId AND customerid = @userId";
                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@ticketId", ticketId);
                            cmd.Parameters.AddWithValue("@userId", _currentUserId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Билет успешно отменен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTickets();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при отмене билета: " + ex.Message);
                }
            }
        }

        // 6. КНОПКА "НАЗАД"
        private void btnExit_Click(object sender, EventArgs e)
        {
            var userPanel = Application.OpenForms.OfType<UserPanel>().FirstOrDefault();

            if (userPanel != null)
            {
                userPanel.Show();
            }
            else
            {
                UserPanel newPanel = new UserPanel();
                newPanel.UserId = _currentUserId;
                newPanel.Show();
            }

            this.Close();
        }

        private void btnDelAc_Click(object sender, EventArgs e)
        {
            // 1. Достаем логин из метки (убираем приставку "Логин: ")
            string currentLogin = lblLogin.Text.Replace("Логин: ", "").Trim();

            // 2. Спрашиваем подтверждение перед открытием формы
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить свой аккаунт? Это действие необратимо.",
                "Удаление аккаунта",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            // 3. Если пользователь нажал "Да" — открываем форму удаления
            if (result == DialogResult.Yes)
            {
                // Передаем ID и Логин в конструктор формы
                DeleteAccountForm delForm = new DeleteAccountForm(_currentUserId, currentLogin);
                delForm.ShowDialog(); // ShowDialog блокирует профиль, пока мы не закроем окно удаления
            }
        }
    }
}