using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace _5_case
{
    public partial class lichkab_okno : Window
    {
        private string выбранный_временный_путь = "";

        public lichkab_okno()
        {
            InitializeComponent();
            Loaded += lichkab_okno_Loaded;
        }

        private void lichkab_okno_Loaded(object sender, RoutedEventArgs e)
        {
            int? id = App.id_вошедшего;
            if (id == null)
            {
                MessageBox.Show("сначала войди");
                Close();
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
            {
                Close();
                return;
            }
            txt_fio_edit.Text = u.fio_полное;
            txt_email_edit.Text = u.еmail_polz;
            показать_фото(u.putь_к_фото);
        }

        private void показать_фото(string putь)
        {
            if (string.IsNullOrEmpty(putь) || !File.Exists(putь))
            {
                img_foto.Source = null;
                return;
            }
            BitmapImage bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.UriSource = new Uri(putь, UriKind.Absolute);
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.EndInit();
            img_foto.Source = bmp;
        }

        private void btn_foto_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "картинки|*.jpg;*.jpeg;*.png;*.bmp|все|*.*";
            if (dlg.ShowDialog() != true)
                return;
            выбранный_временный_путь = dlg.FileName;
            показать_фото(выбранный_временный_путь);
        }

        private void btn_save_Click(object sender, RoutedEventArgs e)
        {
            int? id = App.id_вошедшего;
            if (id == null)
                return;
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
            u.fio_полное = (txt_fio_edit.Text ?? "").Trim();
            string newEmail = (txt_email_edit.Text ?? "").Trim();
            for (int i = 0; i < d.users.Count; i++)
            {
                user_zapis x = d.users[i];
                if (x.еmail_polz == newEmail && x.id != u.id)
                {
                    MessageBox.Show("такой email уже занят");
                    return;
                }
            }
            u.еmail_polz = newEmail;
            if (!string.IsNullOrEmpty(выбранный_временный_путь) && File.Exists(выбранный_временный_путь))
            {
                string ext = Path.GetExtension(выбранный_временный_путь);
                string newName = "user_" + u.id + ext;
                string dest = Path.Combine(magazinDannih_простой.папка_фото(), newName);
                File.Copy(выбранный_временный_путь, dest, true);
                u.putь_к_фото = dest;
            }
            magazinDannih_простой.сохранить_все(d);
            MessageBox.Show("сохранено");
        }

        private void btn_close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
