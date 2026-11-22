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
    public partial class Tagada : Form
    {
        public Tagada()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            PaymentForm payForm = new PaymentForm(attractionId: 7, price: 700);
            payForm.ShowDialog();
        }
    }
}
