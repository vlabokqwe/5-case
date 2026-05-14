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
            int? id = App.id_вошедшего;
            if (id == null)
            {
                MessageBox.Show("войди в систему");
                return;
            }
            ves_dannie_json d = magazinDannih_простой.загрузить_все();
            user_zapis u = null;
            for (int i = 0; i < d.users.Count; i++)
            {
                if (d.users[i].id == id.Value)
                {
                    u = d.users[i];
                    break;
                }
            }
            if (u == null)
                return;
            string old = p_old.Password ?? "";
            string n1 = p_new1.Password ?? "";
            string n2 = p_new2.Password ?? "";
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
