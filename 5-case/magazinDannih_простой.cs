using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;

namespace _5_case
{
    public static class magazinDannih_простой
    {
        private static readonly string putь_папки = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "5-case-reklama-is");

        private static readonly string putь_файла = Path.Combine(putь_папки, "dannie.json");

        private static ves_dannie_json кеш = null;

        public static ves_dannie_json загрузить_все()
        {
            if (кеш != null) return кеш;
            Directory.CreateDirectory(putь_папки);
            if (!File.Exists(putь_файла))
            {
                кеш = new ves_dannie_json();
                заполнить_демо_товары(кеш);
                сохранить_все(кеш);
                return кеш;
            }
            var txt = File.ReadAllText(putь_файла, Encoding.UTF8);
            ves_dannie_json d;
            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(txt)))
            {
                var ser = new DataContractJsonSerializer(typeof(ves_dannie_json));
                d = (ves_dannie_json)ser.ReadObject(ms);
            }
            if (d == null) d = new ves_dannie_json();
            if (d.users == null) d.users = new List<user_zapis>();
            if (d.tovars == null) d.tovars = new List<tovar_zapis>();
            if (d.korzina == null) d.korzina = new List<korzina_zapis>();
            if (d.tovars.Count == 0)
            {
                заполнить_демо_товары(d);
                сохранить_все(d);
            }
            кеш = d;
            return кеш;
        }

        private static void заполнить_демо_товары(ves_dannie_json d)
        {
            d.tovars.Add(new tovar_zapis
            {
                id = 1,
                nazvanie_услуги = "банер для сайта",
                opisanie_текст = "статичный банер 1200x300, исходник psd",
                цена_руб = 3500
            });
            d.tovars.Add(new tovar_zapis
            {
                id = 2,
                nazvanie_услуги = "контекстная реклама настройка",
                opisanie_текст = "яндекс директ, до 20 ключей, отчет",
                цена_руб = 8000
            });
            d.tovars.Add(new tovar_zapis
            {
                id = 3,
                nazvanie_услуги = "логотип простой",
                opisanie_текст = "3 варианта, правки 2 раунда",
                цена_руб = 5000
            });
        }

        public static void сохранить_все(ves_dannie_json d)
        {
            Directory.CreateDirectory(putь_папки);
            using (var ms = new MemoryStream())
            {
                var ser = new DataContractJsonSerializer(typeof(ves_dannie_json));
                ser.WriteObject(ms, d);
                File.WriteAllText(putь_файла, Encoding.UTF8.GetString(ms.ToArray()), Encoding.UTF8);
            }
            кеш = d;
        }

        public static string папка_фото()
        {
            var p = Path.Combine(putь_папки, "foto_profiles");
            Directory.CreateDirectory(p);
            return p;
        }

        public static int новый_id_user(ves_dannie_json d)
        {
            if (d.users.Count == 0) return 1;
            return d.users.Max(u => u.id) + 1;
        }
    }
}
