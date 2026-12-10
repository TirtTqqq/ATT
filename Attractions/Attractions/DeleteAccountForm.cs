using System;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Attractions
{
    public partial class DeleteAccountForm : Form
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=Attraction;Integrated Security=True;TrustServerCertificate=True;";
        private int _userId;
        private string _userLogin;

        // Конструктор принимает ID и Логин пользователя, чтобы знать, кого удалять
        public DeleteAccountForm(int userId, string login)
        {
            InitializeComponent();
            _userId = userId;
            _userLogin = login;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // 1. Проверка на пустоту
            if (string.IsNullOrWhiteSpace(txtPass1.Text) || string.IsNullOrWhiteSpace(txtPass2.Text))
            {
                lblError.Text = "Пожалуйста, заполните оба поля.";
                return;
            }

            // 2. Проверка совпадения паролей
            if (txtPass1.Text != txtPass2.Text)
            {
                lblError.Text = "Пароли не совпадают.";
                return;
            }

            // 3. Проверка правильности пароля в базе данных
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Проверяем, верный ли пароль
                    string checkQuery = "SELECT COUNT(1) FROM customers WHERE Id = @id AND Password = @pass";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@id", _userId);
                        checkCmd.Parameters.AddWithValue("@pass", txtPass1.Text);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count == 0)
                        {
                            lblError.Text = "Неверный пароль.";
                            return;
                        }
                    }

                    // Если пароль верный — удаляем билеты пользователя (чтобы не было ошибки внешнего ключа)
                    string deleteTicketsQuery = "DELETE FROM tickets WHERE customerid = @id";
                    using (SqlCommand delTicketsCmd = new SqlCommand(deleteTicketsQuery, con))
                    {
                        delTicketsCmd.Parameters.AddWithValue("@id", _userId);
                        delTicketsCmd.ExecuteNonQuery();
                    }

                    // Теперь удаляем самого пользователя
                    string deleteUserQuery = "DELETE FROM customers WHERE Id = @id";
                    using (SqlCommand delUserCmd = new SqlCommand(deleteUserQuery, con))
                    {
                        delUserCmd.Parameters.AddWithValue("@id", _userId);
                        delUserCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Ваш аккаунт был успешно удален. Все ваши билеты аннулированы.",
                                    "Аккаунт удален", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // === ИСПРАВЛЕННЫЙ ВОЗВРАТ НА FORM1 ===
                    // Сначала находим и показываем Form1
                    Form1 loginForm = null;
                    foreach (Form form in Application.OpenForms)
                    {
                        if (form is Form1)
                        {
                            loginForm = (Form1)form;
                            break;
                        }
                    }

                    if (loginForm == null)
                    {
                        loginForm = new Form1();
                    }

                    loginForm.Show();

                    // Теперь закрываем ВСЕ остальные формы (Профиль, Панель, Удаление)
                    foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
                    {
                        if (form != loginForm) // Если это не форма входа
                        {
                            form.Close(); // ПОЛНОСТЬЮ закрываем её, а не скрываем
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка БД: " + ex.Message;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); // Просто закрываем форму удаления, возвращаясь в профиль
        }
    }
}