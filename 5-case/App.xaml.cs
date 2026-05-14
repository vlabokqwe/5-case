using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace _5_case
{
    public partial class App : Application
    {
        public static int? id_вошедшего { get; set; }
    }

    public class user_zapis
    {
        public int id { get; set; }
        public string еmail_polz { get; set; }
        public string fio_полное { get; set; }
        public string parol_sol { get; set; }
        public string parol_hash { get; set; }
        public string putь_к_фото { get; set; }
    }

    public class tovar_zapis
    {
        public int id { get; set; }
        public string nazvanie_услуги { get; set; }
        public string opisanie_текст { get; set; }
        public decimal цена_руб { get; set; }
    }

    public class korzina_zapis
    {
        public int polzovatel_id { get; set; }
        public int tovar_id { get; set; }
        public int kolichestvo { get; set; }
    }

    public class ves_dannie_json
    {
        public List<user_zapis> users;
        public List<tovar_zapis> tovars;
        public List<korzina_zapis> korzina;

        public ves_dannie_json()
        {
            users = new List<user_zapis>();
            tovars = new List<tovar_zapis>();
            korzina = new List<korzina_zapis>();
        }
    }

    public static class parol_хешер
    {
        public static string сделать_соль()
        {
            byte[] b = new byte[16];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
                rng.GetBytes(b);
            return Convert.ToBase64String(b);
        }

        public static string хеш_пароля(string parol_plain, string sol)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(parol_plain + "|" + sol);
                return Convert.ToBase64String(sha.ComputeHash(bytes));
            }
        }

        public static bool проверка(string parol_plain, string sol, string hash_sohran)
        {
            string h = хеш_пароля(parol_plain, sol);
            return h == hash_sohran;
        }
    }

    public static class magazinDannih_простой
    {
        private static readonly string putь_папки = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "5-case-reklama-is");

        private static readonly string putь_users = Path.Combine(putь_папки, "users.txt");
        private static readonly string putь_tovars = Path.Combine(putь_папки, "tovars.txt");
        private static readonly string putь_korz = Path.Combine(putь_папки, "korzina.txt");

        private static ves_dannie_json кеш = null;

        private static string zamenit_perehod(string s)
        {
            if (s == null) return "";
            return s.Replace("\r\n", "\\n").Replace("\n", "\\n").Replace("\r", "\\n");
        }

        private static string vernut_perehod(string s)
        {
            if (s == null) return "";
            return s.Replace("\\n", "\n");
        }

        public static ves_dannie_json загрузить_все()
        {
            if (кеш != null)
                return кеш;

            Directory.CreateDirectory(putь_папки);

            ves_dannie_json d = new ves_dannie_json();

            if (File.Exists(putь_users))
            {
                string[] stroki_u = File.ReadAllLines(putь_users, Encoding.UTF8);
                for (int i = 0; i < stroki_u.Length; i++)
                {
                    string line = stroki_u[i];
                    if (line == null || line.Trim().Length == 0)
                        continue;
                    string[] ch = line.Split('\t');
                    if (ch.Length < 6)
                        continue;
                    user_zapis u = new user_zapis();
                    int id_u;
                    int.TryParse(ch[0], out id_u);
                    u.id = id_u;
                    u.еmail_polz = ch[1];
                    u.fio_полное = vernut_perehod(ch[2]);
                    u.parol_sol = ch[3];
                    u.parol_hash = ch[4];
                    u.putь_к_фото = ch[5];
                    d.users.Add(u);
                }
            }

            if (File.Exists(putь_tovars))
            {
                string[] stroki_t = File.ReadAllLines(putь_tovars, Encoding.UTF8);
                for (int i = 0; i < stroki_t.Length; i++)
                {
                    string line = stroki_t[i];
                    if (line == null || line.Trim().Length == 0)
                        continue;
                    string[] ch = line.Split('\t');
                    if (ch.Length < 4)
                        continue;
                    tovar_zapis t = new tovar_zapis();
                    int id_t;
                    int.TryParse(ch[0], out id_t);
                    t.id = id_t;
                    t.nazvanie_услуги = vernut_perehod(ch[1]);
                    t.opisanie_текст = vernut_perehod(ch[2]);
                    decimal cena;
                    decimal.TryParse(ch[3], NumberStyles.Any, CultureInfo.InvariantCulture, out cena);
                    t.цена_руб = cena;
                    d.tovars.Add(t);
                }
            }

            if (File.Exists(putь_korz))
            {
                string[] stroki_k = File.ReadAllLines(putь_korz, Encoding.UTF8);
                for (int i = 0; i < stroki_k.Length; i++)
                {
                    string line = stroki_k[i];
                    if (line == null || line.Trim().Length == 0)
                        continue;
                    string[] ch = line.Split('\t');
                    if (ch.Length < 3)
                        continue;
                    korzina_zapis k = new korzina_zapis();
                    int pid, tid, kol;
                    int.TryParse(ch[0], out pid);
                    int.TryParse(ch[1], out tid);
                    int.TryParse(ch[2], out kol);
                    k.polzovatel_id = pid;
                    k.tovar_id = tid;
                    k.kolichestvo = kol;
                    d.korzina.Add(k);
                }
            }

            if (d.tovars.Count == 0)
            {
                zapolnit_demo_tovary(d);
                sohranit_fayly(d);
            }

            кеш = d;
            return кеш;
        }

        private static void zapolnit_demo_tovary(ves_dannie_json d)
        {
            tovar_zapis a = new tovar_zapis();
            a.id = 1;
            a.nazvanie_услуги = "банер для сайта";
            a.opisanie_текст = "статичный банер 1200x300, исходник psd";
            a.цена_руб = 3500;
            d.tovars.Add(a);

            tovar_zapis b = new tovar_zapis();
            b.id = 2;
            b.nazvanie_услуги = "контекстная реклама настройка";
            b.opisanie_текст = "яндекс директ, до 20 ключей, отчет";
            b.цена_руб = 8000;
            d.tovars.Add(b);

            tovar_zapis c = new tovar_zapis();
            c.id = 3;
            c.nazvanie_услуги = "логотип простой";
            c.opisanie_текст = "3 варианта, правки 2 раунда";
            c.цена_руб = 5000;
            d.tovars.Add(c);
        }

        private static void sohranit_fayly(ves_dannie_json d)
        {
            Directory.CreateDirectory(putь_папки);

            List<string> lu = new List<string>();
            for (int i = 0; i < d.users.Count; i++)
            {
                user_zapis u = d.users[i];
                string ln = u.id + "\t" + u.еmail_polz + "\t" + zamenit_perehod(u.fio_полное) + "\t" + u.parol_sol + "\t" + u.parol_hash + "\t" + u.putь_к_фото;
                lu.Add(ln);
            }
            File.WriteAllLines(putь_users, lu.ToArray(), Encoding.UTF8);

            List<string> lt = new List<string>();
            for (int i = 0; i < d.tovars.Count; i++)
            {
                tovar_zapis t = d.tovars[i];
                string cena = t.цена_руб.ToString(CultureInfo.InvariantCulture);
                string ln = t.id + "\t" + zamenit_perehod(t.nazvanie_услуги) + "\t" + zamenit_perehod(t.opisanie_текст) + "\t" + cena;
                lt.Add(ln);
            }
            File.WriteAllLines(putь_tovars, lt.ToArray(), Encoding.UTF8);

            List<string> lk = new List<string>();
            for (int i = 0; i < d.korzina.Count; i++)
            {
                korzina_zapis k = d.korzina[i];
                string ln = k.polzovatel_id + "\t" + k.tovar_id + "\t" + k.kolichestvo;
                lk.Add(ln);
            }
            File.WriteAllLines(putь_korz, lk.ToArray(), Encoding.UTF8);

            кеш = d;
        }

        public static void сохранить_все(ves_dannie_json d)
        {
            sohranit_fayly(d);
        }

        public static string папка_фото()
        {
            string p = Path.Combine(putь_папки, "foto_profiles");
            Directory.CreateDirectory(p);
            return p;
        }

        public static int новый_id_user(ves_dannie_json d)
        {
            if (d.users.Count == 0)
                return 1;
            int m = 0;
            for (int i = 0; i < d.users.Count; i++)
            {
                if (d.users[i].id > m)
                    m = d.users[i].id;
            }
            return m + 1;
        }
    }
}
