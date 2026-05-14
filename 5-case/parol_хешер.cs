using System;
using System.Security.Cryptography;
using System.Text;

namespace _5_case
{
    public static class parol_хешер
    {
        public static string сделать_соль()
        {
            var b = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(b);
            return Convert.ToBase64String(b);
        }

        public static string хеш_пароля(string parol_plain, string sol)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(parol_plain + "|" + sol);
                return Convert.ToBase64String(sha.ComputeHash(bytes));
            }
        }

        public static bool проверка(string parol_plain, string sol, string hash_sohran)
        {
            var h = хеш_пароля(parol_plain, sol);
            return h == hash_sohran;
        }
    }
}
