using System;
using System.Collections.Generic;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>Ses efektleri. Açık/kapalı ayarı Ayarlar (ayarlar.txt) üzerinden saklanır.</summary>
    public static class Ses
    {
        private static readonly Dictionary<string, SoundPlayer> oynaticilar = new Dictionary<string, SoundPlayer>();
        private static bool? acik;

        public static bool Acik
        {
            get
            {
                if (acik == null) acik = Ayarlar.Oku("ses", "1") != "0";
                return acik.Value;
            }
            set
            {
                acik = value;
                Ayarlar.Yaz("ses", value ? "1" : "0");
            }
        }

        /// <summary>Sesler klasöründeki ad.wav dosyasını çalar (beklemeden).</summary>
        public static void Cal(string ad)
        {
            if (!Acik) return;
            try
            {
                SoundPlayer oynatici;
                if (!oynaticilar.TryGetValue(ad, out oynatici))
                {
                    string yol = Path.Combine(Application.StartupPath, "Sesler", ad + ".wav");
                    if (!File.Exists(yol)) return;
                    oynatici = new SoundPlayer(yol);
                    oynatici.Load();
                    oynaticilar[ad] = oynatici;
                }
                oynatici.Play();
            }
            catch (Exception) { /* ses aygıtı yoksa sessiz devam */ }
        }
    }
}
