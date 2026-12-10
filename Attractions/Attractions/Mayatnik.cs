using System;
using System.Linq;
using System.Windows.Forms;

namespace Attractions
{
    public partial class Mayatnik : Form
    {
        private int _currentUserId;

        // Конструктор теперь принимает ID пользователя
        public Mayatnik(int userId)
        {
            InitializeComponent();
            _currentUserId = userId; // Сохраняем ID
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var userPanel = Application.OpenForms.OfType<UserPanel>().FirstOrDefault();
            if (userPanel != null) userPanel.Show();
            this.Close();
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            PaymentForm payForm = new PaymentForm(4, 600, _currentUserId);
            payForm.ShowDialog();
        }
    }
}