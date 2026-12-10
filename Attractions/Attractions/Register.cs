using System;
using System.Data.SqlClient;
using System.Linq;
using System.Text.RegularExpressions; // Нужно для проверки Email
using System.Windows.Forms;
using System.Linq;

namespace Attractions
{
    public partial class Register : Form // Имя класса изменено на Register
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";

        public Register() // Имя конструктора тоже изменено на Register
        {
            InitializeComponent();

            // Запрещаем вводить в телефон всё, кроме цифр и плюса
            txtPhone.KeyPress += txtPhone_KeyPress;
        }

        // Ограничение ввода для телефона (только цифры и +)
        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '+' && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        // Главный метод проверки всех полей
        private bool ValidateForm()
        {
            // 1. Проверка логина
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                lblError.Text = "Введите логин.";
                return false;
            }

            // 2. Проверка телефона (начинается с + и содержит от 10 символов)
            if (string.IsNullOrWhiteSpace(txtPhone.Text) || !txtPhone.Text.StartsWith("+") || txtPhone.Text.Length < 10)
            {
                lblError.Text = "Телефон должен начинаться с '+' и содержать не менее 10 символов.";
                return false;
            }

            // 3. Проверка Email (заканчивается на @gmail.com или @mail.com)
            string email = txtEmail.Text.Trim();
            string emailPattern = @"^[^@\s]+@(gmail\.com|mail\.com)$"; // Регулярное выражение
            if (!Regex.IsMatch(email, emailPattern))
            {
                lblError.Text = "Email должен заканчиваться на @gmail.com или @mail.com";
                return false;
            }

            // 4. Проверка пароля
            if (txtPassword.Text.Length < 8)
            {
                lblError.Text = "Пароль должен состоять минимум из 8 символов.";
                return false;
            }

            // 5. Проверка подтверждения пароля
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                lblError.Text = "Пароли не совпадают.";
                return false;
            }

            // Если все проверки пройдены
            lblError.Text = ""; // Очищаем ошибки
            return true;
        }

        // Кнопка "Зарегистрироваться"
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Сначала проверяем все данные
            if (!ValidateForm())
            {
                return; // Если есть ошибки, дальше не идем
            }

            // Если всё верно — сохраняем в БД
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Проверяем, нет ли уже такого логина
                    string checkQuery = "SELECT COUNT(1) FROM customers WHERE Login = @login";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@login", txtLogin.Text);
                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            lblError.Text = "Пользователь с таким логином уже существует.";
                            return;
                        }
                    }

                    // Добавляем нового пользователя
                    string query = "INSERT INTO customers (Login, Password, Email, Phone) VALUES (@login, @pass, @email, @phone)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Регистрация успешна! Теперь вы можете войти.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // === ИСПРАВЛЕНИЕ: Явно показываем Form1 перед закрытием ===
                    Form1 loginForm = Application.OpenForms.OfType<Form1>().FirstOrDefault();
                    if (loginForm != null)
                    {
                        loginForm.Show(); // Выводим окно входа на передний план
                    }

                    this.Close(); // Закрываем форму регистрации
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка БД: " + ex.Message;
            }
        }

        // Кнопка "Назад"
        private void btnBack_Click(object sender, EventArgs e)
        {
            // Проходим по всем открытым формам в программе
            foreach (Form openForm in Application.OpenForms)
            {
                // Если среди них есть Form1 (окно входа)
                if (openForm is Form1)
                {
                    openForm.Show(); // Показываем её
                    break;           // Останавливаем поиск, так как нашли
                }
            }

            // Закрываем текущее окно регистрации. 
            // Программа НЕ завершится, так как Form1 осталась открытой.
            this.Close();
        }
    }
}