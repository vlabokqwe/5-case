using System.Linq;
using System.Windows;

namespace _5_case
{
    public partial class smenaParol_okno : Window
    {
        public smenaParol_okno()
        {
            InitializeComponent();
        }

        private void btn_save_Click(object sender, RoutedEventArgs e)
        {
            var id = tekushiyPolzovатель.id_вошедшего;
            if (id == null)
            {
                MessageBox.Show("войди в систему");
                return;
            }
            var d = magazinDannih_простой.загрузить_все();
            var u = d.users.FirstOrDefault(x => x.id == id.Value);
            if (u == null) return;
            var old = p_old.Password ?? "";
            var n1 = p_new1.Password ?? "";
            var n2 = p_new2.Password ?? "";
            if (!parol_хешер.проверка(old, u.parol_sol, u.parol_hash))
            {
                MessageBox.Show("старый пароль не тот");
                return;
            }
            if (n1 != n2)
            {
                MessageBox.Show("новые не совподают");
                return;
            }
            if (n1.Length < 3)
            {
                MessageBox.Show("пароль короткий");
                return;
            }
            u.parol_sol = parol_хешер.сделать_соль();
            u.parol_hash = parol_хешер.хеш_пароля(n1, u.parol_sol);
            magazinDannih_простой.сохранить_все(d);
            MessageBox.Show("пароль сменен");
            Close();
        }

        private void btn_close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
