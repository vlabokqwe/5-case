using System.Linq;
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
            var d = magazinDannih_простой.загрузить_все();
            var t = d.tovars.FirstOrDefault(x => x.id == id_tovara_vnutri);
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
            var idPolz = tekushiyPolzovатель.id_вошедшего;
            if (idPolz == null)
            {
                MessageBox.Show("нужно войти чтоб корзина работала");
                return;
            }
            var d = magazinDannih_простой.загрузить_все();
            var row = d.korzina.FirstOrDefault(k => k.polzovatel_id == idPolz.Value && k.tovar_id == id_tovara_vnutri);
            if (row == null)
            {
                d.korzina.Add(new korzina_zapis
                {
                    polzovatel_id = idPolz.Value,
                    tovar_id = id_tovara_vnutri,
                    kolichestvo = 1
                });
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
