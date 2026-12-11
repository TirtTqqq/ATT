using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Attractions
{
    public partial class Register : Form
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        public Register()
        {
            InitializeComponent();
            txtPhone.KeyPress += txtPhone_KeyPress;
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '+' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                lblError.Text = "Введите логин.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text) || !txtPhone.Text.StartsWith("+") || txtPhone.Text.Length < 10)
            {
                lblError.Text = "Телефон должен начинаться с '+' и содержать не менее 10 символов.";
                return false;
            }

            string email = txtEmail.Text.Trim();
            string emailPattern = @"^[^@\s]+@(gmail\.com|mail\.com)$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                lblError.Text = "Email должен заканчиваться на @gmail.com или @mail.com";
                return false;
            }

            if (txtPassword.Text.Length < 8)
            {
                lblError.Text = "Пароль должен состоять минимум из 8 символов.";
                return false;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                lblError.Text = "Пароли не совпадают.";
                return false;
            }

            lblError.Text = "";
            return true;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // === НОВАЯ ПРОВЕРКА: ЛОГИН, ПОЧТА ИЛИ ТЕЛЕФОН УЖЕ ЗАНЯТЫ ===
                    string checkQuery = "SELECT Login, Email, Phone FROM customers WHERE Login = @login OR Email = @email OR Phone = @phone";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@login", txtLogin.Text);
                        checkCmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                        checkCmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());

                        using (SqlDataReader reader = checkCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string existingLogin = reader["Login"].ToString();
                                string existingEmail = reader["Email"].ToString();
                                string existingPhone = reader["Phone"].ToString();

                                // Проверяем, что именно совпало, и выдаем конкретную ошибку
                                if (existingLogin.Equals(txtLogin.Text, StringComparison.OrdinalIgnoreCase))
                                {
                                    lblError.Text = "Пользователь с таким логином уже существует.";
                                }
                                else if (existingEmail.Equals(txtEmail.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                                {
                                    lblError.Text = "Эта почта уже зарегистрирована на другого пользователя.";
                                }
                                else if (existingPhone.Equals(txtPhone.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                                {
                                    lblError.Text = "Этот номер телефона уже зарегистрирован.";
                                }
                                return; // Прерываем регистрацию
                            }
                        }
                    }

                    // Если проверки пройдены — добавляем пользователя
                    string query = "INSERT INTO customers (Login, Password, Email, Phone) VALUES (@login, @pass, @email, @phone)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка БД: " + ex.Message;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}