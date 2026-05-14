using System.Collections.Generic;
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
            int? idPolz = App.id_вошедшего;
            if (idPolz == null)
            {
                MessageBox.Show("войди");
                Close();
                return;
            }
            ves_dannie_json d = magazinDannih_простой.загрузить_все();
            List<string> lines = new List<string>();
            for (int i = 0; i < d.korzina.Count; i++)
            {
                korzina_zapis k = d.korzina[i];
                if (k.polzovatel_id != idPolz.Value)
                    continue;
                tovar_zapis t = null;
                for (int j = 0; j < d.tovars.Count; j++)
                {
                    if (d.tovars[j].id == k.tovar_id)
                    {
                        t = d.tovars[j];
                        break;
                    }
                }
                string name;
                if (t != null)
                    name = t.nazvanie_услуги;
                else
                    name = "id" + k.tovar_id;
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
