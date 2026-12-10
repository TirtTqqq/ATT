using System;
using System.Linq;
using System.Windows.Forms;

namespace Attractions
{
    public partial class UserPanel : Form
    {
        public int UserId { get; set; }

        public UserPanel()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AMerikanskieGorki form = new AMerikanskieGorki(this.UserId);
            form.Show();
            this.Hide(); // Здесь можно скрывать, так как мы вернемся назад через кнопку "Назад" в аттракционе
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BashnaSvobodnogoPadenia form = new BashnaSvobodnogoPadenia(this.UserId);
            form.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Mayatnik form = new Mayatnik(this.UserId);
            form.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            KolesoObozrenia form = new KolesoObozrenia(this.UserId);
            form.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Tagada form = new Tagada(this.UserId);
            form.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ProfileForm profileForm = new ProfileForm(this.UserId);
            profileForm.Show();
            this.Hide();
        }

        private void btnExit_Click_1(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close(); // ИСПРАВЛЕНО: Закрываем панель насовсем
        }
    }
}