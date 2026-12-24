using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>
    /// Basit anahtar=değer ayar dosyası (ayarlar.txt). Ses tercihi ve hatırlanan kullanıcı adı burada tutulur.
    /// </summary>
    public static class Ayarlar
    {
        private static Dictionary<string, string> degerler;

        private static string Yol
        {
            get { return Path.Combine(Application.StartupPath, "ayarlar.txt"); }
        }

        private static void Yukle()
        {
            if (degerler != null) return;
            degerler = new Dictionary<string, string>();
            try
            {
                if (!File.Exists(Yol)) return;
                foreach (string satir in File.ReadAllLines(Yol, Encoding.UTF8))
                {
                    int i = satir.IndexOf('=');
                    if (i > 0) degerler[satir.Substring(0, i).Trim()] = satir.Substring(i + 1).Trim();
                }
            }
            catch (Exception) { /* bozuk dosya: varsayılanlarla devam */ }
        }

        public static string Oku(string anahtar, string varsayilan)
        {
            Yukle();
            string deger;
            return degerler.TryGetValue(anahtar, out deger) ? deger : varsayilan;
        }

        public static void Yaz(string anahtar, string deger)
        {
            Yukle();
            degerler[anahtar] = deger ?? "";
            try
            {
                var sb = new StringBuilder();
                foreach (var kv in degerler) sb.AppendLine(kv.Key + "=" + kv.Value);
                File.WriteAllText(Yol, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception) { /* yazılamazsa oyun yine çalışır */ }
        }

        public static void Sil(string anahtar)
        {
            Yukle();
            if (!degerler.Remove(anahtar)) return;
            try
            {
                var sb = new StringBuilder();
                foreach (var kv in degerler) sb.AppendLine(kv.Key + "=" + kv.Value);
                File.WriteAllText(Yol, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception) { }
        }
    }
}
