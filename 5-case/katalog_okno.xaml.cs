using System.Windows;

namespace _5_case
{
    public partial class katalog_okno : Window
    {
        public katalog_okno()
        {
            InitializeComponent();
            Loaded += katalog_okno_Loaded;
        }

        private void katalog_okno_Loaded(object sender, RoutedEventArgs e)
        {
            var d = magazinDannih_простой.загрузить_все();
            list_tovary.ItemsSource = d.tovars;
        }

        private void btn_open_card_Click(object sender, RoutedEventArgs e)
        {
            var sel = list_tovary.SelectedItem as tovar_zapis;
            if (sel == null)
            {
                MessageBox.Show("выбери строку");
                return;
            }
            var w = new tovarCard_okno(sel.id);
            w.Owner = this;
            w.ShowDialog();
        }

        private void btn_close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
