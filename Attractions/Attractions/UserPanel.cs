using System;
using System.Windows.Forms;

namespace Attractions
{
    public partial class UserPanel : Form
    {
        public UserPanel()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Американские горки
            AMerikanskieGorki form = new AMerikanskieGorki();
            form.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Башня свободного падения
            BashnaSvobodnogoPadenia form = new BashnaSvobodnogoPadenia();
            form.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Маятник
            Mayatnik form = new Mayatnik();
            form.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Колесо обозрения
            KolesoObozrenia form = new KolesoObozrenia();
            form.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Тагада
            Tagada form = new Tagada();
            form.ShowDialog();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }
    }
}