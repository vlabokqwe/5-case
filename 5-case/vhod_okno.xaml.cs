using System.Linq;
using System.Windows;

namespace _5_case
{
    public partial class vhod_okno : Window
    {
        public vhod_okno()
        {
            InitializeComponent();
        }

        private void btn_voyti_Click(object sender, RoutedEventArgs e)
        {
            var em = (txt_email_vhod.Text ?? "").Trim();
            var parol = txt_parol_vhod.Password ?? "";
            var d = magazinDannih_простой.загрузить_все();
            var u = d.users.FirstOrDefault(x => x.еmail_polz == em);
            if (u == null)
            {
                MessageBox.Show("нет такого email");
                return;
            }
            if (!parol_хешер.проверка(parol, u.parol_sol, u.parol_hash))
            {
                MessageBox.Show("пароль неверный");
                return;
            }
            tekushiyPolzovатель.id_вошедшего = u.id;
            DialogResult = true;
            Close();
        }

        private void btn_cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
