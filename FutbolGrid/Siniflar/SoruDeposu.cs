using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>Bir soru: ülke + takım ve kabul edilen oyuncular.</summary>
    public class Soru
    {
        public int Seviye { get; set; }
        public string Ulke { get; set; }
        public string Takim { get; set; }

        /// <summary>Her oyuncu için kabul edilen yazılışlar. İlk eleman ekranda gösterilen isimdir.</summary>
        public List<string[]> Oyuncular { get; set; }

        public Soru()
        {
            Oyuncular = new List<string[]>();
        }

        /// <summary>
        /// Girilen cevap doğruysa true döner ve oyuncunun tam adını verir.
        /// Kabul edilenler: tam ad, kayıtlı takma ad, ad veya soyad (en az 4 harf),
        /// ismin ardışık bir parçası ("van dijk") ve küçük yazım hataları.
        /// </summary>
        public bool DogruMu(string girdi, out string oyuncuAdi)
        {
            oyuncuAdi = null;
            string a = SoruDeposu.Normallestir(girdi);
            if (a.Length < 2) return false;
            string[] aParca = a.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // 0) Önce birebir eşleşme (doğru oyuncunun adı dönsün diye)
            foreach (string[] yazilislar in Oyuncular)
                foreach (string yazilis in yazilislar)
                    if (SoruDeposu.Normallestir(yazilis) == a) { oyuncuAdi = yazilislar[0]; return true; }

            // 1) İsim parçası eşleşmesi
            foreach (string[] yazilislar in Oyuncular)
            {
                foreach (string yazilis in yazilislar)
                {
                    string n = SoruDeposu.Normallestir(yazilis);
                    if (n == a) { oyuncuAdi = yazilislar[0]; return true; }
                    if (a.Length < 3) continue; // 2 harfli girdiler (örn. "Jô") sadece birebir eşleşmeyle kabul edilir

                    // Soyad aynıysa ad farklı yazılsa da kabul (Kostas / Konstantinos Tsimikas, Francesco Pio / Pio Esposito)
                    string[] nParca = n.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (aParca.Length >= 2 && nParca.Length >= 2 && aParca[aParca.Length - 1].Length >= 4 &&
                        aParca[aParca.Length - 1] == nParca[nParca.Length - 1])
                    {
                        oyuncuAdi = yazilislar[0];
                        return true;
                    }
                    // Kayıtlı ad, yazılan adın içinde geçiyorsa (örn. "Anderson Talisca" -> "Talisca")
                    if (n.Length >= 4 && (" " + a + " ").Contains(" " + n + " "))
                    {
                        oyuncuAdi = yazilislar[0];
                        return true;
                    }

                    if (a.Length >= 4 && (" " + n + " ").Contains(" " + a + " ") && !SoruDeposu.Edat(a))
                    {
                        oyuncuAdi = yazilislar[0];
                        return true;
                    }
                }
            }

            // 2) Küçük yazım hataları (Levenshtein mesafesi)
            int tolerans = a.Length >= 10 ? 2 : (a.Length >= 5 ? 1 : 0);

            foreach (string[] yazilislar in Oyuncular)
            {
                foreach (string yazilis in yazilislar)
                {
                    string n = SoruDeposu.Normallestir(yazilis);
                    if (tolerans > 0 && SoruDeposu.Mesafe(a, n) <= tolerans) { oyuncuAdi = yazilislar[0]; return true; }

                    foreach (string parca in n.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (parca.Length >= 5 && a.Length >= 4 && SoruDeposu.Mesafe(a, parca) <= 1)
                        {
                            oyuncuAdi = yazilislar[0];
                            return true;
                        }
                    }
                }
            }

            // 3) Okunuşa göre eşleşme: Türkçe klavyeyle duyulduğu gibi yazılan isimler
            //    ("kurtua" = Courtois, "levandovski" = Lewandowski, "haland" = Haaland, "van dayk" = Van Dijk)
            string af = SoruDeposu.Fonetik(a);
            if (af.Length >= 3)
            {
                string[] afParca = af.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                int ftol = af.Length >= 12 ? 2 : (af.Length >= 5 ? 1 : 0);
                foreach (string[] yazilislar in Oyuncular)
                {
                    foreach (string yazilis in yazilislar)
                    {
                        string nf = SoruDeposu.Fonetik(SoruDeposu.Normallestir(yazilis));
                        if (nf == af || (ftol > 0 && SoruDeposu.Mesafe(af, nf) <= ftol)) { oyuncuAdi = yazilislar[0]; return true; }
                        string[] nfParca = nf.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        string aSon = afParca[afParca.Length - 1];
                        foreach (string parca in nfParca)
                        {
                            if (parca.Length < 4 || SoruDeposu.Edat(parca)) continue;
                            int ptol = parca.Length >= 5 ? 1 : 0;
                            // tek kelimelik girdi bir isim parçasına benziyorsa ya da çok kelimelik girdinin soyadı tutuyorsa
                            if ((afParca.Length == 1 && SoruDeposu.Mesafe(af, parca) <= ptol) ||
                                (afParca.Length >= 2 && aSon.Length >= 4 && parca == nfParca[nfParca.Length - 1] && SoruDeposu.Mesafe(aSon, parca) <= ptol))
                            {
                                oyuncuAdi = yazilislar[0];
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        public string OrnekCevap(Random rnd)
        {
            return Oyuncular[rnd.Next(Oyuncular.Count)][0];
        }
    }

    /// <summary>Soruları ve oyuncu listesini dosyadan okur, cevapları karşılaştırır, resimleri yükler.</summary>
    public static class SoruDeposu
    {
        private static readonly HashSet<string> edatlar = new HashSet<string>
        {
            "de", "da", "do", "dos", "das", "van", "der", "den", "von", "di", "del", "della", "la", "le", "el", "al", "jr", "junior", "bin"
        };

        public static string SoruDosyasiYolu
        {
            get { return Path.Combine(Application.StartupPath, "Data", "sorular.txt"); }
        }

        public static string OyuncuDosyasiYolu
        {
            get { return Path.Combine(Application.StartupPath, "Data", "oyuncular.txt"); }
        }

        internal static bool Edat(string kelime)
        {
            return edatlar.Contains(kelime);
        }

        /// <summary>Dosyalama: sorular.txt dosyasını satır satır okur.</summary>
        public static List<Soru> DosyadanYukle()
        {
            var liste = new List<Soru>();
            if (!File.Exists(SoruDosyasiYolu)) return liste;

            foreach (string hamSatir in File.ReadAllLines(SoruDosyasiYolu, Encoding.UTF8))
            {
                string satir = hamSatir.Trim();
                if (satir.Length == 0 || satir.StartsWith("#")) continue;

                string[] alanlar = satir.Split(new[] { '|' });
                if (alanlar.Length != 4) continue;

                int seviye;
                if (!int.TryParse(alanlar[0].Trim(), out seviye)) continue;

                var soru = new Soru
                {
                    Seviye = seviye,
                    Ulke = alanlar[1].Trim(),
                    Takim = alanlar[2].Trim()
                };

                foreach (string oyuncu in alanlar[3].Split(new[] { ';' }))
                {
                    string[] yazilislar = oyuncu.Split(new[] { '/' })
                        .Select(x => x.Trim())
                        .Where(x => x.Length > 0)
                        .ToArray();
                    if (yazilislar.Length > 0) soru.Oyuncular.Add(yazilislar);
                }

                if (soru.Oyuncular.Count > 0) liste.Add(soru);
            }
            return liste;
        }

        /// <summary>
        /// Öneri listesi için tüm futbolcu isimleri: sorulardaki oyuncular + oyuncular.txt.
        /// </summary>
        public static List<string> OyuncuHavuzu(List<Soru> sorular)
        {
            var gorulen = new HashSet<string>();
            var havuz = new List<string>();

            Action<string> ekle = isim =>
            {
                string n = Normallestir(isim);
                if (n.Length > 0 && gorulen.Add(n)) havuz.Add(isim);
            };

            foreach (Soru s in sorular)
                foreach (string[] o in s.Oyuncular)
                    ekle(o[0]);

            if (File.Exists(OyuncuDosyasiYolu))
            {
                foreach (string satir in File.ReadAllLines(OyuncuDosyasiYolu, Encoding.UTF8))
                {
                    string t = satir.Trim();
                    if (t.Length > 0 && !t.StartsWith("#")) ekle(t);
                }
            }

            havuz.Sort(StringComparer.Create(new CultureInfo("tr-TR"), true));
            return havuz;
        }

        /// <summary>Yazılan metne göre öneriler: önce baştan eşleşenler, sonra kelime başı, sonra içerenler.</summary>
        public static List<string> Oneriler(List<string> havuz, string girdi, int enFazla)
        {
            string a = Normallestir(girdi);
            var sonuc = new List<string>();
            if (a.Length < 2) return sonuc;

            var puanli = new List<KeyValuePair<int, string>>();
            foreach (string isim in havuz)
            {
                string n = Normallestir(isim);
                int puan;
                if (n.StartsWith(a)) puan = 0;
                else if ((" " + n).Contains(" " + a)) puan = 1;
                else if (a.Length >= 3 && n.Contains(a)) puan = 2;
                else continue;
                puanli.Add(new KeyValuePair<int, string>(puan, isim));
            }

            return puanli.OrderBy(p => p.Key).Select(p => p.Value).Take(enFazla).ToList();
        }

        /// <summary>Küçük harf, Türkçe karakter ve aksan temizliği: "Özil" -> "ozil", "Agüero" -> "aguero".</summary>
        public static string Normallestir(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin)) return "";
            string s = metin.Trim().ToLower(new CultureInfo("tr-TR")).Replace('ı', 'i');
            s = s.Replace("ø", "o").Replace("æ", "ae").Replace("ß", "ss").Replace("đ", "d").Replace("ł", "l");
            s = s.Normalize(NormalizationForm.FormD);

            var sb = new StringBuilder();
            foreach (char c in s)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                if (char.IsLetterOrDigit(c)) sb.Append(c);
                else if (c == ' ' || c == '-' || c == '.') sb.Append(' ');
                // Kesme işareti yok sayılır: "Eto'o" = "Etoo"
            }
            return string.Join(" ", sb.ToString().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }

        private static readonly string[,] fonetikKurallar =
        {
            { "eij", "ai" }, { "ij", "ai" }, { "sch", "s" }, { "tch", "c" }, { "sh", "s" }, { "ch", "k" }, { "ph", "f" }, { "th", "t" }, { "gh", "g" }, { "ck", "k" },
            { "qu", "k" }, { "q", "k" }, { "x", "ks" }, { "w", "v" }, { "dj", "c" }, { "j", "c" }, { "c", "k" }, { "z", "s" }, { "nh", "ni" }, { "lh", "li" },
            { "gn", "ni" }, { "gue", "ge" }, { "gui", "gi" }, { "eau", "o" }, { "ou", "u" }, { "oo", "u" }, { "ee", "i" }, { "ea", "i" },
            { "ie", "i" }, { "ei", "ai" }, { "ey", "ei" }, { "eu", "oi" }, { "oe", "u" }, { "ae", "e" }, { "au", "o" },
            { "y", "i" }, { "h", "" }
        };

        /// <summary>
        /// Okunuş anahtarı: farklı dillerdeki yazımları Türkçe okunuşa yaklaştırır (Courtois → kurtua, Haaland → aland).
        /// Hem oyuncu adına hem de kullanıcının yazdığına aynı kurallar uygulanır.
        /// </summary>
        public static string Fonetik(string normal)
        {
            if (string.IsNullOrEmpty(normal)) return "";
            var kelimeler = new List<string>();
            foreach (string k in normal.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string w = k;
                if (w.EndsWith("ois") || w.EndsWith("oit")) w = w.Substring(0, w.Length - 3) + "ua";
                if (w.StartsWith("x")) w = "s" + w.Substring(1);          // Xavi, Xabi → şavi
                if (w.StartsWith("emb") || w.StartsWith("end")) w = w.Substring(1); // "embape" = Mbappé
                for (int i = 0; i < fonetikKurallar.GetLength(0); i++) w = w.Replace(fonetikKurallar[i, 0], fonetikKurallar[i, 1]);
                var sb = new StringBuilder();
                foreach (char c in w) if (sb.Length == 0 || sb[sb.Length - 1] != c) sb.Append(c); // çift harfleri teke indir
                if (sb.Length > 0) kelimeler.Add(sb.ToString());
            }
            return string.Join(" ", kelimeler);
        }

        /// <summary>İki metin arasındaki düzenleme mesafesi (Levenshtein).</summary>
        public static int Mesafe(string a, string b)
        {
            if (Math.Abs(a.Length - b.Length) > 2) return 99;
            int[,] d = new int[a.Length + 1, b.Length + 1];
            for (int i = 0; i <= a.Length; i++) d[i, 0] = i;
            for (int j = 0; j <= b.Length; j++) d[0, j] = j;
            for (int i = 1; i <= a.Length; i++)
                for (int j = 1; j <= b.Length; j++)
                {
                    int maliyet = a[i - 1] == b[j - 1] ? 0 : 1;
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + maliyet);
                }
            return d[a.Length, b.Length];
        }

        /// <summary>
        /// Images\Bayraklar\{ad}.png veya Images\Logolar\{ad}.png varsa onu yükler;
        /// yoksa isim yazılı renkli bir kart çizer.
        /// </summary>
        public static Image ResimGetir(string klasor, string ad, int genislik, int yukseklik)
        {
            string klasorYolu = Path.Combine(Application.StartupPath, "Images", klasor);
            foreach (string uzanti in new[] { ".png", ".jpg", ".jpeg", ".bmp", ".gif" })
            {
                string yol = Path.Combine(klasorYolu, ad + uzanti);
                if (File.Exists(yol))
                {
                    // Dosyayı kilitlememek için bellek kopyası alınır
                    using (var akis = new MemoryStream(File.ReadAllBytes(yol)))
                        return new Bitmap(Image.FromStream(akis));
                }
            }
            return YerTutucuCiz(ad, genislik, yukseklik, klasor == "Logolar");
        }

        private static Image YerTutucuCiz(string ad, int genislik, int yukseklik, bool yuvarlak)
        {
            var bmp = new Bitmap(genislik, yukseklik);
            int h = 0;
            foreach (char c in ad) h = h * 31 + c;
            Color[] renkler =
            {
                Color.FromArgb(198, 40, 40), Color.FromArgb(21, 101, 192), Color.FromArgb(46, 125, 50),
                Color.FromArgb(239, 108, 0), Color.FromArgb(106, 27, 154), Color.FromArgb(0, 105, 92)
            };
            Color renk = renkler[Math.Abs(h) % renkler.Length];

            using (Graphics g = Graphics.FromImage(bmp))
            using (var firca = new SolidBrush(renk))
            using (var yazi = new Font("Segoe UI", 12f, FontStyle.Bold))
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                var alan = new Rectangle(2, 2, genislik - 5, yukseklik - 5);
                if (yuvarlak)
                {
                    int cap = Math.Min(alan.Width, alan.Height);
                    alan = new Rectangle((genislik - cap) / 2, (yukseklik - cap) / 2, cap - 1, cap - 1);
                    g.FillEllipse(firca, alan);
                }
                else
                {
                    g.FillRectangle(firca, alan);
                }
                g.DrawString(ad, yazi, Brushes.White, alan, format);
            }
            return bmp;
        }
    }
}
