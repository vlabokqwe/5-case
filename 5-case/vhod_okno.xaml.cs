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
            string em = (txt_email_vhod.Text ?? "").Trim();
            string parol = txt_parol_vhod.Password ?? "";
            ves_dannie_json d = magazinDannih_простой.загрузить_все();
            user_zapis u = null;
            for (int i = 0; i < d.users.Count; i++)
            {
                if (d.users[i].еmail_polz == em)
                {
                    u = d.users[i];
                    break;
                }
            }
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
            App.id_вошедшего = u.id;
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
