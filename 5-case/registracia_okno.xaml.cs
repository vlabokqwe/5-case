using System.Linq;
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
            var fio = (txt_fio.Text ?? "").Trim();
            var em = (txt_email.Text ?? "").Trim();
            var parol = txt_parol.Password ?? "";
            if (fio.Length == 0 || em.Length == 0 || parol.Length == 0)
            {
                MessageBox.Show("заполни все поля");
                return;
            }
            var d = magazinDannih_простой.загрузить_все();
            if (d.users.Any(usr => usr.еmail_polz == em))
            {
                MessageBox.Show("такой email уже есть");
                return;
            }
            var sol = parol_хешер.сделать_соль();
            var h = parol_хешер.хеш_пароля(parol, sol);
            var u = new user_zapis
            {
                id = magazinDannih_простой.новый_id_user(d),
                fio_полное = fio,
                еmail_polz = em,
                parol_sol = sol,
                parol_hash = h,
                putь_к_фото = ""
            };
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
