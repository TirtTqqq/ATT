using System;
using System.Linq; // Добавлено для метода OfType
using System.Windows.Forms;

namespace Attractions
{
    public partial class KolesoObozrenia : Form
    {
        private int _currentUserId;

        public KolesoObozrenia(int userId)
        {
            InitializeComponent();
            _currentUserId = userId;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            var userPanel = Application.OpenForms.OfType<UserPanel>().FirstOrDefault();
            if (userPanel != null) userPanel.Show();
            this.Close();
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            PaymentForm payForm = new PaymentForm(5, 800, _currentUserId);
            payForm.ShowDialog();
        }
    }
}