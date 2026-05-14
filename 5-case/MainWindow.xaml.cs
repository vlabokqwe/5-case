using System.Linq;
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
            if (tekushiyPolzovатель.id_вошедшего == null)
            {
                lbl_status.Text = "не авторизован";
                return;
            }
            var d = magazinDannih_простой.загрузить_все();
            var u = d.users.FirstOrDefault(x => x.id == tekushiyPolzovатель.id_вошедшего.Value);
            lbl_status.Text = u != null ? ("вошел: " + u.fio_полное + " / " + u.еmail_polz) : "вошел id";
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
            if (tekushiyPolzovатель.id_вошедшего == null)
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
            if (tekushiyPolzovатель.id_вошедшего == null)
            {
                MessageBox.Show("сначала войди");
                return;
            }
            var w = new smenaParol_okno { Owner = this };
            w.ShowDialog();
        }

        private void btn_korzina_Click(object sender, RoutedEventArgs e)
        {
            if (tekushiyPolzovатель.id_вошедшего == null)
            {
                MessageBox.Show("сначала войди");
                return;
            }
            var w = new korzina_okno { Owner = this };
            w.ShowDialog();
        }

        private void btn_viyti_Click(object sender, RoutedEventArgs e)
        {
            tekushiyPolzovатель.id_вошедшего = null;
            obnovit_status();
        }
    }
}
