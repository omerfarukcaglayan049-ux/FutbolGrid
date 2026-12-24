using System;
using System.Collections.Generic;

namespace FutbolGrid
{
    /// <summary>Giriş yapan kullanıcının bilgileri. Formlar arasında bu nesne taşınır.</summary>
    public class Kullanici
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; }
        public int ToplamPuan { get; set; }
        public int EnYuksekPuan { get; set; }
        /// <summary>Klasik oyunda en son ulaşılan seviye; sonraki girişte oyun buradan başlar.</summary>
        public int OyunSeviyesi { get; set; } = 1;
        public int OyunSayisi { get; set; }
        public string Eposta { get; set; }
        public DateTime KayitTarihi { get; set; }

        /// <summary>Hesap seviyesine göre unvan.</summary>
        public string Unvan
        {
            get
            {
                int s = HesapSeviyesi;
                if (s >= 15) return "Efsane";
                if (s >= 10) return "Yıldız";
                if (s >= 6) return "Profesyonel";
                if (s >= 3) return "Yarı Profesyonel";
                return "Amatör";
            }
        }

        /// <summary>Her 100 toplam puan = 1 hesap seviyesi.</summary>
        public int HesapSeviyesi
        {
            get { return ToplamPuan / 100 + 1; }
        }

        /// <summary>Bir sonraki hesap seviyesine ilerleme (0-99).</summary>
        public int SeviyeIlerlemesi
        {
            get { return ToplamPuan % 100; }
        }
    }

    /// <summary>Oyun bittiğinde OyunForm'dan SonucForm'a gönderilen veri.</summary>
    public class OyunSonucu
    {
        public int Puan { get; set; }
        public int UlasilanSeviye { get; set; }
        public int DogruSayisi { get; set; }
        public int YanlisSayisi { get; set; }
        public int EnUzunSeri { get; set; }
        public string BitisNedeni { get; set; }
        public string Mod { get; set; }
        public List<BilinenCevap> Cevaplar { get; set; }

        public OyunSonucu()
        {
            Mod = "Klasik";
            Cevaplar = new List<BilinenCevap>();
        }
        public int OncekiHesapSeviyesi { get; set; }
        public DateTime Tarih { get; set; }
    }

    /// <summary>Oyunda doğru bilinen bir oyuncu (profilde "bildiğin ülkeler" için saklanır).</summary>
    public class BilinenCevap
    {
        public string Oyuncu { get; set; }
        public string Ulke { get; set; }
        public string Takim { get; set; }
    }

    /// <summary>Profil sayfasındaki özet istatistikler.</summary>
    public class ProfilOzeti
    {
        public int ToplamDogru { get; set; }
        public int ToplamYanlis { get; set; }
        public int EnUzunSeri { get; set; }
        public int BilinenOyuncu { get; set; }
        public int GridOyunu { get; set; }

        public int DogruOrani
        {
            get { int t = ToplamDogru + ToplamYanlis; return t == 0 ? 0 : (int)Math.Round(100.0 * ToplamDogru / t); }
        }
    }
}
