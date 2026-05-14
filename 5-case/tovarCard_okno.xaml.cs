using System.Windows;

namespace _5_case
{
    public partial class tovarCard_okno : Window
    {
        private int id_tovara_vnutri;

        public tovarCard_okno(int id_tovara)
        {
            id_tovara_vnutri = id_tovara;
            InitializeComponent();
            Loaded += tovarCard_okno_Loaded;
        }

        private void tovarCard_okno_Loaded(object sender, RoutedEventArgs e)
        {
            ves_dannie_json d = magazinDannih_простой.загрузить_все();
            tovar_zapis t = null;
            for (int i = 0; i < d.tovars.Count; i++)
            {
                if (d.tovars[i].id == id_tovara_vnutri)
                {
                    t = d.tovars[i];
                    break;
                }
            }
            if (t == null)
            {
                MessageBox.Show("нет такого");
                Close();
                return;
            }
            lbl_nazv.Text = t.nazvanie_услуги;
            lbl_cena.Text = t.цена_руб.ToString("0.##") + " руб";
            txt_opis.Text = t.opisanie_текст;
        }

        private void btn_v_korzinu_Click(object sender, RoutedEventArgs e)
        {
            int? idPolz = App.id_вошедшего;
            if (idPolz == null)
            {
                MessageBox.Show("нужно войти чтоб корзина работала");
                return;
            }
            ves_dannie_json d = magazinDannih_простой.загрузить_все();
            korzina_zapis row = null;
            for (int i = 0; i < d.korzina.Count; i++)
            {
                korzina_zapis k = d.korzina[i];
                if (k.polzovatel_id == idPolz.Value && k.tovar_id == id_tovara_vnutri)
                {
                    row = k;
                    break;
                }
            }
            if (row == null)
            {
                korzina_zapis nov = new korzina_zapis();
                nov.polzovatel_id = idPolz.Value;
                nov.tovar_id = id_tovara_vnutri;
                nov.kolichestvo = 1;
                d.korzina.Add(nov);
            }
            else
                row.kolichestvo++;
            magazinDannih_простой.сохранить_все(d);
            MessageBox.Show("добавлено в корзину");
        }

        private void btn_close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
