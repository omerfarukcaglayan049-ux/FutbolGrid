using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>SQLite veritabanı işlemleri (kayıt, giriş, oyun kaydı, istatistik).</summary>
    public static class Veritabani
    {
        private static string DbYolu
        {
            get { return Path.Combine(Application.StartupPath, "futbolgrid.db"); }
        }

        private static string BaglantiCumlesi
        {
            get { return "Data Source=" + DbYolu + ";Version=3;"; }
        }

        private static SQLiteConnection BaglantiAc()
        {
            var baglanti = new SQLiteConnection(BaglantiCumlesi);
            baglanti.Open();
            return baglanti;
        }

        /// <summary>Veritabanı dosyası ve tablolar yoksa oluşturur.</summary>
        public static void Hazirla()
        {
            if (!File.Exists(DbYolu))
                SQLiteConnection.CreateFile(DbYolu);

            using (var baglanti = BaglantiAc())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText =
                    @"CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL UNIQUE COLLATE NOCASE,
                        Eposta TEXT,
                        SifreHash TEXT NOT NULL,
                        KayitTarihi TEXT NOT NULL,
                        ToplamPuan INTEGER NOT NULL DEFAULT 0,
                        EnYuksekPuan INTEGER NOT NULL DEFAULT 0
                      );
                      CREATE TABLE IF NOT EXISTS Oyunlar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        Puan INTEGER NOT NULL,
                        UlasilanSeviye INTEGER NOT NULL,
                        DogruSayisi INTEGER NOT NULL,
                        YanlisSayisi INTEGER NOT NULL,
                        Tarih TEXT NOT NULL,
                        FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                      );";
                komut.ExecuteNonQuery();
            }

            // Sonradan eklenen sütun ve tablolar (eski veritabanları otomatik güncellenir)
            SutunEkle("Oyunlar", "EnUzunSeri", "INTEGER NOT NULL DEFAULT 0");
            SutunEkle("Oyunlar", "Mod", "TEXT NOT NULL DEFAULT 'Klasik'");
            SutunEkle("Kullanicilar", "OyunSeviyesi", "INTEGER NOT NULL DEFAULT 1");
            using (var baglanti = BaglantiAc())
            using (var komut = baglanti.CreateCommand())
            {
                komut.CommandText =
                    @"CREATE TABLE IF NOT EXISTS Cevaplar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        Oyuncu TEXT NOT NULL,
                        Ulke TEXT NOT NULL,
                        Takim TEXT NOT NULL,
                        Tarih TEXT NOT NULL,
                        FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                      );
                      CREATE TABLE IF NOT EXISTS LigSecimleri (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Hafta TEXT NOT NULL,
                        KullaniciId INTEGER NOT NULL,
                        Takim TEXT NOT NULL,
                        Puan INTEGER NOT NULL DEFAULT 0,
                        SecimTarihi TEXT NOT NULL,
                        UNIQUE (Hafta, Takim),
                        UNIQUE (Hafta, KullaniciId),
                        FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                      );
                      CREATE TABLE IF NOT EXISTS LigSampiyonlari (
                        Hafta TEXT PRIMARY KEY,
                        KullaniciId INTEGER,
                        Takim TEXT,
                        Puan INTEGER NOT NULL DEFAULT 0,
                        Gosterildi INTEGER NOT NULL DEFAULT 0
                      );";
                komut.ExecuteNonQuery();
            }
        }

        // ======================= HAFTALIK SÜPER LİG =======================

        /// <summary>Kullanıcının bu haftaki lig takımı (seçmediyse null).</summary>
        public static string LigTakimiGetir(int kullaniciId, string hafta)
        {
            using (var baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand("SELECT Takim FROM LigSecimleri WHERE Hafta = @h AND KullaniciId = @k", baglanti))
            {
                komut.Parameters.AddWithValue("@h", hafta);
                komut.Parameters.AddWithValue("@k", kullaniciId);
                object o = komut.ExecuteScalar();
                return o == null || o == DBNull.Value ? null : o.ToString();
            }
        }

        /// <summary>Takımı bu hafta için kullanıcıya verir. Takım başkasında ya da kullanıcı zaten seçtiyse false döner.</summary>
        public static bool LigTakimSec(int kullaniciId, string hafta, string takim)
        {
            using (var baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand(
                "INSERT OR IGNORE INTO LigSecimleri (Hafta, KullaniciId, Takim, Puan, SecimTarihi) VALUES (@h, @k, @t, 0, @tarih)", baglanti))
            {
                komut.Parameters.AddWithValue("@h", hafta);
                komut.Parameters.AddWithValue("@k", kullaniciId);
                komut.Parameters.AddWithValue("@t", takim);
                komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                komut.ExecuteNonQuery();
            }
            // Kayıt gerçekten bu kullanıcıya mı yazıldı? (takım başkasındaysa INSERT OR IGNORE hiçbir şey yazmaz)
            return string.Equals(LigTakimiGetir(kullaniciId, hafta), takim, StringComparison.Ordinal);
        }

        /// <summary>Oyunda kazanılan puanı kullanıcının bu haftaki lig takımına ekler.</summary>
        public static void LigPuanEkle(int kullaniciId, string hafta, int puan)
        {
            if (puan <= 0) return;
            using (var baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand("UPDATE LigSecimleri SET Puan = Puan + @p WHERE Hafta = @h AND KullaniciId = @k", baglanti))
            {
                komut.Parameters.AddWithValue("@p", puan);
                komut.Parameters.AddWithValue("@h", hafta);
                komut.Parameters.AddWithValue("@k", kullaniciId);
                komut.ExecuteNonQuery();
            }
        }

        /// <summary>Haftanın lig tablosu: Takim, KullaniciId, KullaniciAdi, Puan (sadece seçilmiş takımlar).</summary>
        public static DataTable LigTablosu(string hafta)
        {
            using (var baglanti = BaglantiAc())
            using (var adaptor = new SQLiteDataAdapter(
                @"SELECT l.Takim, l.KullaniciId, k.KullaniciAdi, l.Puan
                  FROM LigSecimleri l JOIN Kullanicilar k ON k.Id = l.KullaniciId
                  WHERE l.Hafta = @h ORDER BY l.Puan DESC, l.SecimTarihi ASC", baglanti))
            {
                adaptor.SelectCommand.Parameters.AddWithValue("@h", hafta);
                var tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        /// <summary>
        /// Biten haftaları kapatır: en çok puanı toplayan takımın sahibini şampiyon ilan eder ve +2 seviye ödülü verir
        /// (+200 puan = hesap seviyesi +2). Yeni haftada herkes sıfır puanla yeniden takım seçer.
        /// </summary>
        public static void LigHaftalariniKapat(string buHafta, int maksOyunSeviyesi)
        {
            using (var baglanti = BaglantiAc())
            {
                var haftalar = new List<string>();
                using (var komut = new SQLiteCommand(
                    @"SELECT DISTINCT Hafta FROM LigSecimleri
                      WHERE Hafta < @h AND Hafta NOT IN (SELECT Hafta FROM LigSampiyonlari) ORDER BY Hafta", baglanti))
                {
                    komut.Parameters.AddWithValue("@h", buHafta);
                    using (var r = komut.ExecuteReader())
                        while (r.Read()) haftalar.Add(Convert.ToString(r["Hafta"]));
                }

                foreach (string hafta in haftalar)
                {
                    object kid = DBNull.Value, takim = DBNull.Value; int puan = 0;
                    using (var komut = new SQLiteCommand(
                        "SELECT KullaniciId, Takim, Puan FROM LigSecimleri WHERE Hafta = @h AND Puan > 0 ORDER BY Puan DESC, SecimTarihi ASC LIMIT 1", baglanti))
                    {
                        komut.Parameters.AddWithValue("@h", hafta);
                        using (var r = komut.ExecuteReader())
                            if (r.Read()) { kid = Convert.ToInt64(r["KullaniciId"]); takim = Convert.ToString(r["Takim"]); puan = Convert.ToInt32(r["Puan"]); }
                    }

                    using (var islem = baglanti.BeginTransaction())
                    {
                        using (var komut = new SQLiteCommand(
                            "INSERT OR IGNORE INTO LigSampiyonlari (Hafta, KullaniciId, Takim, Puan, Gosterildi) VALUES (@h, @k, @t, @p, 0)", baglanti, islem))
                        {
                            komut.Parameters.AddWithValue("@h", hafta);
                            komut.Parameters.AddWithValue("@k", kid);
                            komut.Parameters.AddWithValue("@t", takim);
                            komut.Parameters.AddWithValue("@p", puan);
                            komut.ExecuteNonQuery();
                        }
                        if (kid != DBNull.Value)
                        {
                            using (var komut = new SQLiteCommand(
                                "UPDATE Kullanicilar SET ToplamPuan = ToplamPuan + 200 WHERE Id = @k", baglanti, islem))
                            {
                                komut.Parameters.AddWithValue("@k", kid);
                                komut.ExecuteNonQuery();
                            }
                        }
                        islem.Commit();
                    }
                }
            }
        }

        /// <summary>Kullanıcının henüz görmediği şampiyonlukları döndürür ve görüldü olarak işaretler.</summary>
        public static List<string> YeniSampiyonluklar(int kullaniciId)
        {
            var liste = new List<string>();
            using (var baglanti = BaglantiAc())
            {
                using (var komut = new SQLiteCommand(
                    "SELECT Hafta, Takim, Puan FROM LigSampiyonlari WHERE KullaniciId = @k AND Gosterildi = 0 ORDER BY Hafta", baglanti))
                {
                    komut.Parameters.AddWithValue("@k", kullaniciId);
                    using (var r = komut.ExecuteReader())
                        while (r.Read())
                            liste.Add(Lig.HaftaAraligi(Convert.ToString(r["Hafta"])) + " haftası · " + Convert.ToString(r["Takim"]) + " · " + Convert.ToInt32(r["Puan"]) + " puan");
                }
                using (var komut = new SQLiteCommand("UPDATE LigSampiyonlari SET Gosterildi = 1 WHERE KullaniciId = @k", baglanti))
                {
                    komut.Parameters.AddWithValue("@k", kullaniciId);
                    komut.ExecuteNonQuery();
                }
            }
            return liste;
        }

        /// <summary>Geçmiş haftaların şampiyonları (en yeni önce): Hafta, Takim, KullaniciAdi, Puan.</summary>
        public static DataTable LigSampiyonlariGetir(int adet)
        {
            using (var baglanti = BaglantiAc())
            using (var adaptor = new SQLiteDataAdapter(
                @"SELECT s.Hafta, s.Takim, k.KullaniciAdi, s.Puan FROM LigSampiyonlari s
                  LEFT JOIN Kullanicilar k ON k.Id = s.KullaniciId
                  ORDER BY s.Hafta DESC LIMIT @n", baglanti))
            {
                adaptor.SelectCommand.Parameters.AddWithValue("@n", adet);
                var tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        private static void SutunEkle(string tablo, string sutun, string tanim)
        {
            using (var baglanti = BaglantiAc())
            {
                var bilgi = new DataTable();
                using (var adaptor = new SQLiteDataAdapter("PRAGMA table_info(" + tablo + ")", baglanti))
                    adaptor.Fill(bilgi);
                foreach (DataRow satir in bilgi.Rows)
                    if (string.Equals(satir["name"].ToString(), sutun, StringComparison.OrdinalIgnoreCase)) return;
                using (var komut = new SQLiteCommand("ALTER TABLE " + tablo + " ADD COLUMN " + sutun + " " + tanim, baglanti))
                    komut.ExecuteNonQuery();
            }
        }

        public static string SifreHashle(string sifre)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(sifre));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static bool KullaniciVarMi(string kullaniciAdi)
        {
            using (var baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand("SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ad", baglanti))
            {
                komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        public static void KayitOl(string kullaniciAdi, string eposta, string sifre)
        {
            using (var baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand(
                "INSERT INTO Kullanicilar (KullaniciAdi, Eposta, SifreHash, KayitTarihi) VALUES (@ad, @eposta, @hash, @tarih)", baglanti))
            {
                komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                komut.Parameters.AddWithValue("@eposta", eposta);
                komut.Parameters.AddWithValue("@hash", SifreHashle(sifre));
                komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                komut.ExecuteNonQuery();
            }
        }

        /// <summary>Bilgiler doğruysa kullanıcıyı döndürür, yanlışsa null.</summary>
        /// <summary>Kullanıcının kaldığı oyun seviyesini kaydeder (sonraki girişte buradan devam edilir).</summary>
        public static void OyunSeviyesiKaydet(int kullaniciId, int seviye)
        {
            using (var baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand("UPDATE Kullanicilar SET OyunSeviyesi = @s WHERE Id = @id", baglanti))
            {
                komut.Parameters.AddWithValue("@s", Math.Max(1, seviye));
                komut.Parameters.AddWithValue("@id", kullaniciId);
                komut.ExecuteNonQuery();
            }
        }

        public static Kullanici GirisYap(string kullaniciAdi, string sifre)
        {
            using (var baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand(
                "SELECT Id FROM Kullanicilar WHERE KullaniciAdi = @ad AND SifreHash = @hash", baglanti))
            {
                komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                komut.Parameters.AddWithValue("@hash", SifreHashle(sifre));
                object sonuc = komut.ExecuteScalar();
                if (sonuc == null) return null;
                return KullaniciGetir(Convert.ToInt32(sonuc));
            }
        }

        public static Kullanici KullaniciGetir(int id)
        {
            using (var baglanti = BaglantiAc())
            using (var komut = new SQLiteCommand(
                @"SELECT k.Id, k.KullaniciAdi, k.ToplamPuan, k.EnYuksekPuan, k.Eposta, k.KayitTarihi, k.OyunSeviyesi,
                         (SELECT COUNT(*) FROM Oyunlar o WHERE o.KullaniciId = k.Id) AS OyunSayisi
                  FROM Kullanicilar k WHERE k.Id = @id", baglanti))
            {
                komut.Parameters.AddWithValue("@id", id);
                using (var okuyucu = komut.ExecuteReader())
                {
                    if (!okuyucu.Read()) return null;
                    return new Kullanici
                    {
                        Id = Convert.ToInt32(okuyucu["Id"]),
                        KullaniciAdi = okuyucu["KullaniciAdi"].ToString(),
                        ToplamPuan = Convert.ToInt32(okuyucu["ToplamPuan"]),
                        EnYuksekPuan = Convert.ToInt32(okuyucu["EnYuksekPuan"]),
                        OyunSayisi = Convert.ToInt32(okuyucu["OyunSayisi"]),
                        Eposta = okuyucu["Eposta"] == DBNull.Value ? "" : okuyucu["Eposta"].ToString(),
                        KayitTarihi = TarihCoz(okuyucu["KayitTarihi"]),
                        OyunSeviyesi = okuyucu["OyunSeviyesi"] == DBNull.Value ? 1 : Convert.ToInt32(okuyucu["OyunSeviyesi"])
                    };
                }
            }
        }

        /// <summary>Biten oyunu kaydeder ve kullanıcının toplam/en yüksek puanını günceller.</summary>
        public static void OyunKaydet(int kullaniciId, OyunSonucu sonuc)
        {
            using (var baglanti = BaglantiAc())
            using (var islem = baglanti.BeginTransaction())
            {
                using (var komut = new SQLiteCommand(
                    @"INSERT INTO Oyunlar (KullaniciId, Puan, UlasilanSeviye, DogruSayisi, YanlisSayisi, Tarih, EnUzunSeri, Mod)
                      VALUES (@kid, @puan, @seviye, @dogru, @yanlis, @tarih, @seri, @mod)", baglanti, islem))
                {
                    komut.Parameters.AddWithValue("@kid", kullaniciId);
                    komut.Parameters.AddWithValue("@puan", sonuc.Puan);
                    komut.Parameters.AddWithValue("@seviye", sonuc.UlasilanSeviye);
                    komut.Parameters.AddWithValue("@dogru", sonuc.DogruSayisi);
                    komut.Parameters.AddWithValue("@yanlis", sonuc.YanlisSayisi);
                    komut.Parameters.AddWithValue("@tarih", sonuc.Tarih.ToString("yyyy-MM-dd HH:mm:ss"));
                    komut.Parameters.AddWithValue("@seri", sonuc.EnUzunSeri);
                    komut.Parameters.AddWithValue("@mod", sonuc.Mod ?? "Klasik");
                    komut.ExecuteNonQuery();
                }

                foreach (BilinenCevap c in sonuc.Cevaplar)
                {
                    using (var komut = new SQLiteCommand(
                        "INSERT INTO Cevaplar (KullaniciId, Oyuncu, Ulke, Takim, Tarih) VALUES (@kid, @o, @u, @t, @tarih)", baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@kid", kullaniciId);
                        komut.Parameters.AddWithValue("@o", c.Oyuncu);
                        komut.Parameters.AddWithValue("@u", c.Ulke);
                        komut.Parameters.AddWithValue("@t", c.Takim);
                        komut.Parameters.AddWithValue("@tarih", sonuc.Tarih.ToString("yyyy-MM-dd HH:mm:ss"));
                        komut.ExecuteNonQuery();
                    }
                }

                using (var komut = new SQLiteCommand(
                    @"UPDATE Kullanicilar
                      SET ToplamPuan = ToplamPuan + @puan,
                          EnYuksekPuan = MAX(EnYuksekPuan, @puan)
                      WHERE Id = @kid", baglanti, islem))
                {
                    komut.Parameters.AddWithValue("@puan", sonuc.Puan);
                    komut.Parameters.AddWithValue("@kid", kullaniciId);
                    komut.ExecuteNonQuery();
                }

                islem.Commit();
            }

            // Haftalık Süper Lig: bildiğin her soru takımına puan kazandırır
            try { LigPuanEkle(kullaniciId, Lig.HaftaAnahtari(sonuc.Tarih), sonuc.Puan); }
            catch (Exception ex) { Program.HataYaz(ex); }
        }

        public static DataTable OyunlariGetir(int kullaniciId)
        {
            using (var baglanti = BaglantiAc())
            using (var adaptor = new SQLiteDataAdapter(
                @"SELECT Id, Puan, UlasilanSeviye, DogruSayisi, YanlisSayisi, Tarih
                  FROM Oyunlar WHERE KullaniciId = @kid ORDER BY Id", baglanti))
            {
                adaptor.SelectCommand.Parameters.AddWithValue("@kid", kullaniciId);
                var tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        private static DateTime TarihCoz(object deger)
        {
            DateTime t;
            return deger != null && DateTime.TryParse(deger.ToString(), out t) ? t : DateTime.Now;
        }

        /// <summary>Kullanıcı adı ve kayıtlı e-posta eşleşirse şifreyi değiştirir.</summary>
        public static bool SifreSifirla(string kullaniciAdi, string eposta, string yeniSifre)
        {
            using (var baglanti = BaglantiAc())
            {
                using (var kontrol = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ad AND Eposta <> '' AND lower(Eposta) = lower(@e)", baglanti))
                {
                    kontrol.Parameters.AddWithValue("@ad", kullaniciAdi);
                    kontrol.Parameters.AddWithValue("@e", eposta);
                    if (Convert.ToInt32(kontrol.ExecuteScalar()) == 0) return false;
                }
                using (var komut = new SQLiteCommand("UPDATE Kullanicilar SET SifreHash = @h WHERE KullaniciAdi = @ad", baglanti))
                {
                    komut.Parameters.AddWithValue("@h", SifreHashle(yeniSifre));
                    komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                    komut.ExecuteNonQuery();
                }
                return true;
            }
        }

        public static DataTable SonOyunlar(int kullaniciId, int adet)
        {
            using (var baglanti = BaglantiAc())
            using (var adaptor = new SQLiteDataAdapter(
                @"SELECT Tarih, Mod, Puan, UlasilanSeviye, DogruSayisi, YanlisSayisi, EnUzunSeri
                  FROM Oyunlar WHERE KullaniciId = @kid ORDER BY Id DESC LIMIT " + adet, baglanti))
            {
                adaptor.SelectCommand.Parameters.AddWithValue("@kid", kullaniciId);
                var tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        /// <summary>Doğru bilinen oyunculara göre ülke sayıları (profilde bayraklarla gösterilir).</summary>
        public static DataTable UlkeIstatistigi(int kullaniciId)
        {
            using (var baglanti = BaglantiAc())
            using (var adaptor = new SQLiteDataAdapter(
                @"SELECT Ulke, COUNT(*) AS Adet FROM Cevaplar WHERE KullaniciId = @kid
                  GROUP BY Ulke ORDER BY Adet DESC, Ulke", baglanti))
            {
                adaptor.SelectCommand.Parameters.AddWithValue("@kid", kullaniciId);
                var tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        public static ProfilOzeti ProfilOzetiGetir(int kullaniciId)
        {
            var ozet = new ProfilOzeti();
            using (var baglanti = BaglantiAc())
            {
                using (var komut = new SQLiteCommand(
                    @"SELECT IFNULL(SUM(DogruSayisi),0) AS D, IFNULL(SUM(YanlisSayisi),0) AS Y, IFNULL(MAX(EnUzunSeri),0) AS S,
                             IFNULL(SUM(CASE WHEN Mod = 'Grid' THEN 1 ELSE 0 END),0) AS G
                      FROM Oyunlar WHERE KullaniciId = @kid", baglanti))
                {
                    komut.Parameters.AddWithValue("@kid", kullaniciId);
                    using (var r = komut.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            ozet.ToplamDogru = Convert.ToInt32(r["D"]);
                            ozet.ToplamYanlis = Convert.ToInt32(r["Y"]);
                            ozet.EnUzunSeri = Convert.ToInt32(r["S"]);
                            ozet.GridOyunu = Convert.ToInt32(r["G"]);
                        }
                    }
                }
                using (var komut = new SQLiteCommand("SELECT COUNT(DISTINCT Oyuncu) FROM Cevaplar WHERE KullaniciId = @kid", baglanti))
                {
                    komut.Parameters.AddWithValue("@kid", kullaniciId);
                    ozet.BilinenOyuncu = Convert.ToInt32(komut.ExecuteScalar());
                }
            }
            return ozet;
        }

        public static DataTable LiderlikTablosu()
        {
            using (var baglanti = BaglantiAc())
            using (var adaptor = new SQLiteDataAdapter(
                @"SELECT KullaniciAdi AS [Oyuncu],
                         ToplamPuan AS [Toplam Puan],
                         EnYuksekPuan AS [En Yüksek Oyun],
                         (ToplamPuan / 100) + 1 AS [Hesap Seviyesi]
                  FROM Kullanicilar ORDER BY ToplamPuan DESC LIMIT 10", baglanti))
            {
                var tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }
    }
}
