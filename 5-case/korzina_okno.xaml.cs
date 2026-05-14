using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace _5_case
{
    public partial class korzina_okno : Window
    {
        public korzina_okno()
        {
            InitializeComponent();
            Loaded += korzina_okno_Loaded;
        }

        private void korzina_okno_Loaded(object sender, RoutedEventArgs e)
        {
            var idPolz = tekushiyPolzovатель.id_вошедшего;
            if (idPolz == null)
            {
                MessageBox.Show("войди");
                Close();
                return;
            }
            var d = magazinDannih_простой.загрузить_все();
            var lines = new List<string>();
            foreach (var k in d.korzina.Where(x => x.polzovatel_id == idPolz.Value))
            {
                var t = d.tovars.FirstOrDefault(x => x.id == k.tovar_id);
                var name = t != null ? t.nazvanie_услуги : ("id" + k.tovar_id);
                lines.Add(name + "  x" + k.kolichestvo);
            }
            list_korzina.ItemsSource = lines;
        }

        private void btn_close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
