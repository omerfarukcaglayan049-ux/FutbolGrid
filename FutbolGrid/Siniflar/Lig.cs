using System;
using System.Globalization;

namespace FutbolGrid
{
    /// <summary>
    /// Haftalık Süper Lig kuralları:
    /// - Her kullanıcı her hafta 2026-27 Süper Lig takımlarından birini seçer; seçilen takım o hafta başkasına verilmez.
    /// - Oyunlarda (Klasik ve Grid) kazanılan puanlar seçilen takıma yazılır.
    /// - Hafta pazartesi 00:00'da başlar, pazar 23:59'da biter. En çok puanı toplayan takımın sahibi şampiyon olur
    ///   ve +2 seviye ödülü alır. Yeni haftada puanlar sıfırdan başlar ve herkes yeniden takım seçer.
    /// </summary>
    public static class Lig
    {
        public const int SAMPIYONLUK_SEVIYE_ODULU = 2;

        /// <summary>2026-27 sezonu Trendyol Süper Lig takımları (18 takım).</summary>
        public static readonly string[] Takimlar =
        {
            "Galatasaray", "Fenerbahçe", "Beşiktaş", "Trabzonspor", "Başakşehir", "Samsunspor",
            "Göztepe", "Kasımpaşa", "Eyüpspor", "Kocaelispor", "Gençlerbirliği", "Konyaspor",
            "Alanyaspor", "Gaziantep FK", "Çaykur Rizespor", "Erzurumspor", "Amedspor", "Çorum FK"
        };

        public static DateTime HaftaBaslangici(DateTime t)
        {
            int fark = ((int)t.DayOfWeek + 6) % 7; // pazartesi = 0
            return t.Date.AddDays(-fark);
        }

        /// <summary>Haftanın anahtarı: o haftanın pazartesi tarihi (yyyy-MM-dd). Metin olarak sıralanabilir.</summary>
        public static string HaftaAnahtari(DateTime t)
        {
            return HaftaBaslangici(t).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        public static string BuHafta
        {
            get { return HaftaAnahtari(DateTime.Now); }
        }

        /// <summary>"15.12 – 21.12.2026" biçiminde hafta aralığı.</summary>
        public static string HaftaAraligi(string anahtar)
        {
            DateTime b;
            if (!DateTime.TryParseExact(anahtar, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out b))
                return anahtar;
            return b.ToString("dd.MM") + " – " + b.AddDays(6).ToString("dd.MM.yyyy");
        }

        /// <summary>Haftanın bitmesine kalan süre, örn. "3 gün 5 sa".</summary>
        public static string KalanSureMetni()
        {
            TimeSpan kalan = HaftaBaslangici(DateTime.Now).AddDays(7) - DateTime.Now;
            if (kalan.TotalHours >= 24) return (int)kalan.TotalDays + " gün " + kalan.Hours + " sa";
            if (kalan.TotalMinutes >= 60) return kalan.Hours + " sa " + kalan.Minutes + " dk";
            return Math.Max(1, kalan.Minutes) + " dk";
        }
    }
}
