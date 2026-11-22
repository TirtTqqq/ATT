using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Attractions
{
    public partial class PaymentForm : Form
    {
        // Строка подключения (возьмите вашу из Form1)
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        private int _attractionId;
        private int _price;

        // Конструктор, который принимает данные от формы аттракциона
        public PaymentForm(int attractionId, int price)
        {
            InitializeComponent();
            _attractionId = attractionId;
            _price = price;
            lblPrice.Text = $"К оплате: {_price} руб.";
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            // Простая валидация (для курсовой достаточно)
            if (string.IsNullOrWhiteSpace(txtCardNumber.Text) || txtCardNumber.Text.Length < 16)
            {
                MessageBox.Show("Введите корректный номер карты (16 цифр).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Тут должна быть логика сохранения билета в БД
            SaveTicket();
        }

        private void SaveTicket()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    int currentUserId = 1; 

                    int freeSeat = GetFreeSeat(con, _attractionId);

                    if (freeSeat == -1)
                    {
                        MessageBox.Show("Свободных мест на этот аттракцион нет.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string query = @"INSERT INTO tickets (attractionsid, customerid, visitdata, price, mesto) 
                                     VALUES (@attrId, @userId, @visitDate, @price, @seat)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@attrId", _attractionId);
                        cmd.Parameters.AddWithValue("@userId", currentUserId);
                        cmd.Parameters.AddWithValue("@visitDate", DateTime.Now); 
                        cmd.Parameters.AddWithValue("@price", _price);
                        cmd.Parameters.AddWithValue("@seat", freeSeat);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show($"Оплата прошла успешно! Ваше место: {freeSeat}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении билета: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetFreeSeat(SqlConnection con, int attractionId)
        {
            int maxSeats = 30;

            // Получаем уже занятые места
            string query = "SELECT mesto FROM tickets WHERE attractionsid = @attrId";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@attrId", attractionId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    var takenSeats = new System.Collections.Generic.HashSet<int>();
                    while (reader.Read())
                    {
                        takenSeats.Add(Convert.ToInt32(reader["mesto"]));
                    }
                    reader.Close();

                    for (int i = 1; i <= maxSeats; i++)
                    {
                        if (!takenSeats.Contains(i))
                            return i; // Нашли свободное место
                    }
                }
            }
            return -1; // Мест нет
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}