using System.Windows;

namespace _5_case
{
    public partial class registracia_okno : Window
    {
        public registracia_okno()
        {
            InitializeComponent();
        }

        private void btn_ok_Click(object sender, RoutedEventArgs e)
        {
            string fio = (txt_fio.Text ?? "").Trim();
            string em = (txt_email.Text ?? "").Trim();
            string parol = txt_parol.Password ?? "";
            if (fio.Length == 0 || em.Length == 0 || parol.Length == 0)
            {
                MessageBox.Show("заполни все поля");
                return;
            }
            ves_dannie_json d = magazinDannih_простой.загрузить_все();
            for (int i = 0; i < d.users.Count; i++)
            {
                if (d.users[i].еmail_polz == em)
                {
                    MessageBox.Show("такой email уже есть");
                    return;
                }
            }
            string sol = parol_хешер.сделать_соль();
            string h = parol_хешер.хеш_пароля(parol, sol);
            user_zapis u = new user_zapis();
            u.id = magazinDannih_простой.новый_id_user(d);
            u.fio_полное = fio;
            u.еmail_polz = em;
            u.parol_sol = sol;
            u.parol_hash = h;
            u.putь_к_фото = "";
            d.users.Add(u);
            magazinDannih_простой.сохранить_все(d);
            MessageBox.Show("зарегестрировано ок");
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
