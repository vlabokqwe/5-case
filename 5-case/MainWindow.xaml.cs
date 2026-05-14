using System.Windows;

namespace _5_case
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            obnovit_status();
        }

        private void obnovit_status()
        {
            if (App.id_вошедшего == null)
            {
                lbl_status.Text = "не авторизован";
                return;
            }
            ves_dannie_json d = magazinDannih_простой.загрузить_все();
            user_zapis u = null;
            for (int i = 0; i < d.users.Count; i++)
            {
                if (d.users[i].id == App.id_вошедшего.Value)
                {
                    u = d.users[i];
                    break;
                }
            }
            if (u != null)
                lbl_status.Text = "вошел: " + u.fio_полное + " / " + u.еmail_polz;
            else
                lbl_status.Text = "вошел id";
        }

        private void btn_reg_Click(object sender, RoutedEventArgs e)
        {
            var w = new registracia_okno { Owner = this };
            w.ShowDialog();
        }

        private void btn_vhod_Click(object sender, RoutedEventArgs e)
        {
            var w = new vhod_okno { Owner = this };
            if (w.ShowDialog() == true)
                obnovit_status();
        }

        private void btn_katalog_Click(object sender, RoutedEventArgs e)
        {
            var w = new katalog_okno { Owner = this };
            w.Show();
        }

        private void btn_kabinet_Click(object sender, RoutedEventArgs e)
        {
            if (App.id_вошедшего == null)
            {
                MessageBox.Show("сначала войди");
                return;
            }
            var w = new lichkab_okno { Owner = this };
            w.ShowDialog();
            obnovit_status();
        }

        private void btn_smenaParol_Click(object sender, RoutedEventArgs e)
        {
            if (App.id_вошедшего == null)
            {
                MessageBox.Show("сначала войди");
                return;
            }
            var w = new smenaParol_okno { Owner = this };
            w.ShowDialog();
        }

        private void btn_korzina_Click(object sender, RoutedEventArgs e)
        {
            if (App.id_вошедшего == null)
            {
                MessageBox.Show("сначала войди");
                return;
            }
            var w = new korzina_okno { Owner = this };
            w.ShowDialog();
        }

        private void btn_viyti_Click(object sender, RoutedEventArgs e)
        {
            App.id_вошедшего = null;
            obnovit_status();
        }
    }
}
