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
    public partial class AMerikanskieGorki : Form
    {
        public AMerikanskieGorki()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            PaymentForm payForm = new PaymentForm(attractionId: 2, price: 900);
            payForm.ShowDialog();
        }
    }
}
