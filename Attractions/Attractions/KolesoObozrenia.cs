using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Attractions
{
    public partial class KolesoObozrenia : Form
    {
        public KolesoObozrenia()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            PaymentForm payForm = new PaymentForm(attractionId: 5, price: 800);
            payForm.ShowDialog();
        }
    }
}
