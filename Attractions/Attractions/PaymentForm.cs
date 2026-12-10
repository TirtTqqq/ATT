using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Attractions
{
    public partial class PaymentForm : Form
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        private int _attractionId;
        private int _price;
        private int _currentUserId; // <--- ДОБАВЛЕНО: объявление переменной

        // <--- ИЗМЕНЕНО: конструктор теперь принимает userId
        public PaymentForm(int attractionId, int price, int userId)
        {
            InitializeComponent();
            _attractionId = attractionId;
            _price = price;
            _currentUserId = userId; // <--- СОХРАНЯЕМ ID
            lblPrice.Text = $"К оплате: {_price} руб.";

            // Привязываем события для автоформатирования и валидации
            txtCardNumber.TextChanged += txtCardNumber_TextChanged;
            txtCardNumber.KeyPress += txtCardNumber_KeyPress;

            txtExpiry.TextChanged += txtExpiry_TextChanged;
            txtExpiry.KeyPress += txtExpiry_KeyPress;

            txtCVV.KeyPress += txtCVV_KeyPress;
            txtCVV.TextChanged += txtCVV_TextChanged; // <--- ДОБАВЛЕНО: для ограничения 3 цифр
        }

        private void txtCardNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtCardNumber_TextChanged(object sender, EventArgs e)
        {
            string rawText = txtCardNumber.Text.Replace(" ", "");

            if (rawText.Length > 16)
            {
                rawText = rawText.Substring(0, 16);
            }

            string formattedText = "";
            for (int i = 0; i < rawText.Length; i++)
            {
                if (i > 0 && i % 4 == 0)
                {
                    formattedText += " ";
                }
                formattedText += rawText[i];
            }

            if (txtCardNumber.Text != formattedText)
            {
                int cursorPosition = txtCardNumber.SelectionStart;
                if (formattedText.Length > txtCardNumber.Text.Length) cursorPosition++;
                txtCardNumber.Text = formattedText;
                txtCardNumber.SelectionStart = cursorPosition;
            }
        }

        private void txtExpiry_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void txtExpiry_TextChanged(object sender, EventArgs e)
        {
            string rawText = txtExpiry.Text.Replace("/", "");

            if (rawText.Length > 4)
            {
                rawText = rawText.Substring(0, 4);
            }

            if (rawText.Length >= 1)
            {
                char firstDigit = rawText[0];
                if (firstDigit > '1')
                {
                    rawText = rawText.Substring(0, rawText.Length - 1);
                }
            }
            if (rawText.Length >= 2)
            {
                int month = int.Parse(rawText.Substring(0, 2));
                if (month == 0 || month > 12)
                {
                    rawText = rawText.Substring(0, 1);
                }
            }

            string formattedText = rawText;
            if (rawText.Length >= 3)
            {
                formattedText = rawText.Substring(0, 2) + "/" + rawText.Substring(2);
            }

            if (txtExpiry.Text != formattedText)
            {
                int cursorPosition = txtExpiry.SelectionStart;
                if (formattedText.Length > txtExpiry.Text.Length) cursorPosition++;

                txtExpiry.Text = formattedText;
                txtExpiry.SelectionStart = cursorPosition;
            }
        }

        private void txtCVV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        // <--- ДОБАВЛЕНО: метод для ограничения длины CVV
        private void txtCVV_TextChanged(object sender, EventArgs e)
        {
            if (txtCVV.Text.Length > 3)
            {
                txtCVV.Text = txtCVV.Text.Substring(0, 3);
                txtCVV.SelectionStart = txtCVV.Text.Length;
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            string cardDigits = txtCardNumber.Text.Replace(" ", "");
            if (cardDigits.Length != 16)
            {
                MessageBox.Show("Номер карты должен состоять ровно из 16 цифр.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtExpiry.Text.Length != 5)
            {
                MessageBox.Show("Введите срок действия полностью (ММ/ГГ).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int year = int.Parse(txtExpiry.Text.Substring(3, 2));
            if (year < 27 || year > 99)
            {
                MessageBox.Show("Неверный год. Допустимые значения: от 27 до 99.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtCVV.Text.Length != 3)
            {
                MessageBox.Show("CVV-код должен состоять ровно из 3 цифр.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveTicket();
        }

        private void SaveTicket()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    int currentUserId = _currentUserId;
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
            int maxSeats = 0;

            string capacityQuery = "SELECT mesto FROM attractions WHERE Id = @attrId";
            using (SqlCommand cmd = new SqlCommand(capacityQuery, con))
            {
                cmd.Parameters.AddWithValue("@attrId", attractionId);
                object result = cmd.ExecuteScalar();
                if (result != null) maxSeats = Convert.ToInt32(result);
            }

            if (maxSeats == 0) return -1;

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
                            return i;
                    }
                }
            }
            return -1;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}