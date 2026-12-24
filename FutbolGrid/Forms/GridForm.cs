using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>
    /// Grid modu: satırlarda 3 ülke, sütunlarda 3 kulüp. Her kutuya o ülkeden olup o kulüpte oynamış
    /// bir futbolcu yazılır. 9 tahmin hakkı vardır, aynı oyuncu iki kez kullanılamaz.
    /// "Günün Gridi" herkes için aynıdır (tarihe göre üretilir).
    /// </summary>
    public class GridForm : Form
    {
        private const int HAK = 9;

        private readonly Kullanici kullanici;
        private List<Soru> sorular;
        private List<string> havuz;
        private readonly Dictionary<string, Soru> ciftler = new Dictionary<string, Soru>();

        private string[] ulkeler = new string[3];
        private string[] takimlar = new string[3];
        private readonly GridHucre[,] hucreler = new GridHucre[3, 3];
        private readonly HashSet<string> kullanilanlar = new HashSet<string>();
        private readonly List<BilinenCevap> bilinenler = new List<BilinenCevap>();
        private GridHucre seciliHucre;
        private int kalanHak, puan, dogru, yanlis;
        private bool bitti, gununGridi;

        private KartPanel kartUst, kartCevap, kartGrid, pnlSonuc;
        private Label lblBaslik, lblTur, lblHak, lblPuan, lblSecili, lblMesaj, lblSonuc;
        private TextBox txtCevap;
        private ListBox lstOneri;
        private YuvarlakButon btnTahmin, btnPes, btnGunun, btnYeni;
        private OneriKutusu oneri;
        private readonly GecisResmi[] bayraklar = new GecisResmi[3];
        private readonly GecisResmi[] armalar = new GecisResmi[3];
        private readonly Label[] ulkeAdlari = new Label[3];
        private readonly Label[] takimAdlari = new Label[3];

        // Formlar arası veri aktarımı: Ana Menü'den kullanıcı gelir
        public GridForm(Kullanici oyuncu)
        {
            kullanici = oyuncu;
            ArayuzuOlustur();
            Load += GridForm_Load;
            FormClosing += (s, e) =>
            {
                if (bitti || Animasyon.Soluyor(this) || kalanHak == HAK) return;
                if (MessageBox.Show("Grid bitmedi. Çıkarsan bu grid kaydedilmeyecek. Çıkılsın mı?", "Çıkış",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    e.Cancel = true;
            };
        }

        private static Label Etiket(string metin, float boyut, FontStyle stil, Color renk, Rectangle yer, ContentAlignment hiza)
        {
            return new Label
            {
                Text = metin, Font = new Font("Segoe UI", boyut, stil), ForeColor = renk, BackColor = Color.Transparent,
                Bounds = yer, TextAlign = hiza, AutoEllipsis = true
            };
        }

        private void ArayuzuOlustur()
        {
            Text = "FutbolGrid - Grid Modu";
            ClientSize = new Size(1000, 740);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            BackColor = Tema.KoyuYesil;

            // Üst bilgi kartı
            kartUst = new KartPanel { Bounds = new Rectangle(20, 14, 960, 72) };
            var logo = new PictureBox { Bounds = new Rectangle(12, 8, 56, 56), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.Transparent, Image = Tema.Logo };
            lblBaslik = Etiket("GRID MODU", 18F, FontStyle.Bold, Tema.Altin, new Rectangle(76, 6, 220, 34), ContentAlignment.MiddleLeft);
            lblTur = Etiket("", 9.5F, FontStyle.Regular, Tema.SoluBeyaz, new Rectangle(78, 40, 260, 22), ContentAlignment.MiddleLeft);
            lblHak = Etiket("", 14F, FontStyle.Bold, Color.FromArgb(255, 120, 120), new Rectangle(300, 18, 230, 34), ContentAlignment.MiddleLeft);
            lblPuan = Etiket("", 14F, FontStyle.Bold, Color.White, new Rectangle(535, 18, 120, 34), ContentAlignment.MiddleLeft);
            btnGunun = new YuvarlakButon { Text = "Günün Gridi", Bounds = new Rectangle(660, 15, 140, 42), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnYeni = new YuvarlakButon { Text = "Yeni Grid", Bounds = new Rectangle(808, 15, 140, 42), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnGunun.Click += (s, e) => YeniGridSor(true);
            btnYeni.Click += (s, e) => YeniGridSor(false);
            kartUst.Controls.AddRange(new Control[] { logo, lblBaslik, lblTur, lblHak, lblPuan, btnGunun, btnYeni });

            // Cevap kartı
            kartCevap = new KartPanel { Bounds = new Rectangle(20, 96, 960, 96) };
            lblSecili = Etiket("Bir kutu seç", 11F, FontStyle.Bold, Tema.Altin, new Rectangle(24, 6, 600, 24), ContentAlignment.MiddleLeft);
            txtCevap = new TextBox { Font = new Font("Segoe UI", 14F), Bounds = new Rectangle(26, 36, 560, 32), MaxLength = 60 };
            btnTahmin = new YuvarlakButon { Text = "Tahmin Et", Bounds = new Rectangle(600, 32, 140, 40), Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            btnPes = new YuvarlakButon { Text = "Cevapları Göster", Bounds = new Rectangle(752, 32, 180, 40), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            lblMesaj = Etiket("", 10F, FontStyle.Bold, Color.White, new Rectangle(24, 72, 900, 22), ContentAlignment.MiddleLeft);
            btnTahmin.Click += (s, e) => TahminEt();
            btnPes.Click += (s, e) =>
            {
                if (bitti) return;
                if (MessageBox.Show("Grid'i bitirip doğru cevapları görmek istiyor musun?", "Cevapları Göster",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    Bitir();
            };
            kartCevap.Controls.AddRange(new Control[] { lblSecili, txtCevap, btnTahmin, btnPes, lblMesaj });

            // Grid kartı
            kartGrid = new KartPanel { Bounds = new Rectangle(20, 202, 960, 520) };
            for (int i = 0; i < 3; i++)
            {
                // sütun başlıkları: kulüp arması
                armalar[i] = new GecisResmi { Bounds = new Rectangle(250 + i * 232, 10, 210, 90) };
                takimAdlari[i] = Etiket("", 9.5F, FontStyle.Bold, Tema.SoluBeyaz, new Rectangle(250 + i * 232, 100, 210, 22), ContentAlignment.MiddleCenter);
                // satır başlıkları: ülke bayrağı
                bayraklar[i] = new GecisResmi { Bounds = new Rectangle(30, 136 + i * 126, 190, 80) };
                ulkeAdlari[i] = Etiket("", 9.5F, FontStyle.Bold, Tema.SoluBeyaz, new Rectangle(30, 216 + i * 126, 190, 22), ContentAlignment.MiddleCenter);
                kartGrid.Controls.AddRange(new Control[] { armalar[i], takimAdlari[i], bayraklar[i], ulkeAdlari[i] });
            }
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                {
                    var h = new GridHucre { Satir = r, Sutun = c, Bounds = new Rectangle(250 + c * 232, 130 + r * 126, 214, 116) };
                    h.Click += (s, e) => HucreSec((GridHucre)s);
                    hucreler[r, c] = h;
                    kartGrid.Controls.Add(h);
                }

            // Sonuç bandı
            pnlSonuc = new KartPanel { Dolgu = Color.FromArgb(245, 12, 45, 25), Kenar = Tema.Altin, Yaricap = 22, Visible = false };
            lblSonuc = new Label { Dock = DockStyle.Fill, BackColor = Color.Transparent, ForeColor = Tema.Altin, Font = new Font("Segoe UI", 20F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            pnlSonuc.Controls.Add(lblSonuc);
            pnlSonuc.Click += (s, e) => pnlSonuc.Visible = false;
            lblSonuc.Click += (s, e) => pnlSonuc.Visible = false;

            lstOneri = new ListBox { Bounds = new Rectangle(46, 170, 560, 200) };

            Controls.Add(lstOneri);
            Controls.Add(pnlSonuc);
            Controls.Add(kartGrid);
            Controls.Add(kartCevap);
            Controls.Add(kartUst);
        }

        private void GridForm_Load(object sender, EventArgs e)
        {
            Tema.FormuHazirla(this);
            Tema.Buton(btnTahmin, Tema.Yesil);
            Tema.Buton(btnPes, Color.FromArgb(90, 100, 95));
            Tema.Buton(btnGunun, Color.FromArgb(142, 68, 173));
            Tema.Buton(btnYeni, Color.FromArgb(30, 136, 229));

            sorular = SoruDeposu.DosyadanYukle();
            havuz = SoruDeposu.OyuncuHavuzu(sorular);
            foreach (Soru s in sorular) ciftler[s.Ulke + "|" + s.Takim] = s;

            oneri = new OneriKutusu(txtCevap, lstOneri, havuz);
            oneri.Gonder += TahminEt;
            // Öneri listesi grid'in üstünde, metin kutusunun hemen altında açılır
            lstOneri.VisibleChanged += (s, ev) =>
            {
                if (!lstOneri.Visible || txtCevap.Parent == null) return;
                Point p = PointToClient(txtCevap.Parent.PointToScreen(Point.Empty));
                lstOneri.Location = new Point(p.X, p.Y + txtCevap.Parent.Height + 2);
                lstOneri.BringToFront();
            };

            YeniGrid(true);
        }

        private void YeniGridSor(bool gunun)
        {
            if (!bitti && kalanHak < HAK &&
                MessageBox.Show("Bu grid bitmedi ve kaydedilmeyecek. Yeni grid açılsın mı?", "Yeni Grid",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            YeniGrid(gunun);
        }

        /// <summary>Tüm 9 kutusu en az bir cevaba sahip 3 ülke × 3 kulüp seçer.</summary>
        private bool GridUret(Random rnd)
        {
            var kulupUlkeleri = sorular.GroupBy(s => s.Takim)
                .ToDictionary(g => g.Key, g => new HashSet<string>(g.Select(s => s.Ulke)));
            var adaylar = kulupUlkeleri.Where(k => k.Value.Count >= 3).Select(k => k.Key).OrderBy(k => k).ToList();

            for (int deneme = 0; deneme < 5000; deneme++)
            {
                var secilen = adaylar.OrderBy(x => rnd.Next()).Take(3).ToList();
                var ortak = new HashSet<string>(kulupUlkeleri[secilen[0]]);
                ortak.IntersectWith(kulupUlkeleri[secilen[1]]);
                ortak.IntersectWith(kulupUlkeleri[secilen[2]]);
                if (ortak.Count < 3) continue;
                ulkeler = ortak.OrderBy(x => x).OrderBy(x => rnd.Next()).Take(3).ToArray();
                takimlar = secilen.ToArray();
                return true;
            }
            return false;
        }

        private void YeniGrid(bool gunun)
        {
            gununGridi = gunun;
            var rnd = gunun ? new Random(int.Parse(DateTime.Today.ToString("yyyyMMdd"))) : new Random();
            if (!GridUret(rnd))
            {
                MessageBox.Show("Soru dosyasında grid oluşturacak kadar eşleşme bulunamadı.", "Grid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            kalanHak = HAK; puan = 0; dogru = 0; yanlis = 0; bitti = false;
            kullanilanlar.Clear();
            bilinenler.Clear();
            pnlSonuc.Visible = false;
            lblTur.Text = gunun ? "Günün Gridi · " + DateTime.Today.ToString("dd.MM.yyyy") : "Serbest Grid";
            lblMesaj.Text = "";

            for (int i = 0; i < 3; i++)
            {
                bayraklar[i].Image = SoruDeposu.ResimGetir("Bayraklar", ulkeler[i], 190, 80);
                armalar[i].Image = SoruDeposu.ResimGetir("Logolar", takimlar[i], 210, 90);
                ulkeAdlari[i].Text = ulkeler[i];
                takimAdlari[i].Text = takimlar[i];
                int sira = i;
                bayraklar[i].Opaklik = 0f;
                armalar[i].Opaklik = 0f;
                Animasyon.Baslat(400, t => { bayraklar[sira].Opaklik = (float)t; armalar[sira].Opaklik = (float)t; }, null, false, i * 120);
            }

            var eski = new List<GridHucre>();
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 3; c++)
                {
                    var h = hucreler[r, c];
                    var yeni = new GridHucre { Satir = r, Sutun = c, Bounds = h.Bounds, SecenekSayisi = ciftler[ulkeler[r] + "|" + takimlar[c]].Oyuncular.Count };
                    yeni.Click += (s, e) => HucreSec((GridHucre)s);
                    kartGrid.Controls.Remove(h);
                    h.Dispose();
                    kartGrid.Controls.Add(yeni);
                    hucreler[r, c] = yeni;
                }
            EkraniGuncelle();
            HucreSec(hucreler[0, 0]);
        }

        private void HucreSec(GridHucre h)
        {
            if (bitti || h.Durum != GridHucre.Durumlar.Bos) return;
            if (seciliHucre != null && !seciliHucre.IsDisposed) seciliHucre.Secili = false;
            seciliHucre = h;
            h.Secili = true;
            lblSecili.Text = "Seçili kutu:  " + ulkeler[h.Satir] + "  ×  " + takimlar[h.Sutun];
            txtCevap.Clear();
            txtCevap.Focus();
        }

        private void EkraniGuncelle()
        {
            lblHak.Text = "Kalan hak: " + kalanHak + " / " + HAK;
            lblPuan.Text = "Puan: " + puan;
        }

        private void TahminEt()
        {
            if (bitti || seciliHucre == null) return;
            string girdi = txtCevap.Text.Trim();
            if (girdi.Length == 0) return;
            oneri.Gizle();

            Soru soru = ciftler[ulkeler[seciliHucre.Satir] + "|" + takimlar[seciliHucre.Sutun]];
            string oyuncu;
            if (soru.DogruMu(girdi, out oyuncu))
            {
                if (kullanilanlar.Contains(SoruDeposu.Normallestir(oyuncu)))
                {
                    lblMesaj.ForeColor = Tema.Turuncu;
                    lblMesaj.Text = oyuncu + " bu gridde zaten kullanıldı. Başka bir oyuncu yaz (hak gitmedi).";
                    return;
                }
                kalanHak--;
                dogru++;
                int bonus = soru.Oyuncular.Count <= 3 ? 15 : soru.Oyuncular.Count <= 8 ? 8 : soru.Oyuncular.Count <= 15 ? 4 : 0;
                puan += 10 + bonus;
                kullanilanlar.Add(SoruDeposu.Normallestir(oyuncu));
                bilinenler.Add(new BilinenCevap { Oyuncu = oyuncu, Ulke = soru.Ulke, Takim = soru.Takim });
                seciliHucre.DogruYap(oyuncu);
                seciliHucre.Secili = false;
                Ses.Cal("dogru");
                lblMesaj.ForeColor = Color.FromArgb(120, 230, 140);
                lblMesaj.Text = "GOL! " + oyuncu + "  +" + (10 + bonus) + (bonus > 0 ? "  (nadir kutu bonusu +" + bonus + ")" : "");
                seciliHucre = null;
                var sonraki = hucreler.Cast<GridHucre>().FirstOrDefault(x => x.Durum == GridHucre.Durumlar.Bos);
                if (sonraki != null && kalanHak > 0) HucreSec(sonraki);
            }
            else
            {
                kalanHak--;
                yanlis++;
                seciliHucre.Parlat(Tema.Kirmizi);
                Ses.Cal("yanlis");
                lblMesaj.ForeColor = Color.FromArgb(255, 120, 120);
                lblMesaj.Text = "\"" + girdi + "\" bu kutuya uymuyor.";
                txtCevap.SelectAll();
            }
            EkraniGuncelle();

            bool hepsiDolu = hucreler.Cast<GridHucre>().All(x => x.Durum == GridHucre.Durumlar.Dogru);
            if (hepsiDolu || kalanHak <= 0) Bitir();
        }

        private void Bitir()
        {
            if (bitti) return;
            bitti = true;
            oneri.Gizle();
            if (seciliHucre != null && !seciliHucre.IsDisposed) seciliHucre.Secili = false;

            // Boş kutularda örnek doğru cevapları göster
            foreach (GridHucre h in hucreler)
            {
                if (h.Durum != GridHucre.Durumlar.Bos) continue;
                Soru s = ciftler[ulkeler[h.Satir] + "|" + takimlar[h.Sutun]];
                string ornek = s.Oyuncular.Select(o => o[0]).FirstOrDefault(o => !kullanilanlar.Contains(SoruDeposu.Normallestir(o))) ?? s.Oyuncular[0][0];
                h.Acikla(ornek);
            }

            if (dogru == 9) puan += 30; // tam grid bonusu
            EkraniGuncelle();
            Ses.Cal(dogru >= 6 ? "seviye" : "duduk");

            var sonuc = new OyunSonucu
            {
                Mod = "Grid", Puan = puan, UlasilanSeviye = 0, DogruSayisi = dogru, YanlisSayisi = yanlis,
                EnUzunSeri = 0, BitisNedeni = gununGridi ? "Günün Gridi" : "Serbest Grid",
                OncekiHesapSeviyesi = kullanici.HesapSeviyesi, Tarih = DateTime.Now, Cevaplar = new List<BilinenCevap>(bilinenler)
            };
            try
            {
                Veritabani.OyunKaydet(kullanici.Id, sonuc);
                File.AppendAllText(Path.Combine(Application.StartupPath, "oyun_log.txt"),
                    string.Format("{0:dd.MM.yyyy HH:mm} | {1} | GRID {2}/9 | Puan: {3}{4}", DateTime.Now, kullanici.KullaniciAdi, dogru, puan, Environment.NewLine));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Skor kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            lblSonuc.Text = (dogru == 9 ? "MÜKEMMEL GRID!" : "GRID BİTTİ") + "\n" + dogru + " / 9 doğru  ·  " + puan + " puan" +
                            "\n(kapatmak için tıkla)";
            lblSonuc.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            int ortaX = ClientSize.Width / 2, ortaY = kartGrid.Top + kartGrid.Height / 2;
            pnlSonuc.Visible = true;
            pnlSonuc.BringToFront();
            Animasyon.Baslat(450, t =>
            {
                int w = (int)(560 * Math.Max(0.05, t)), h = (int)(190 * Math.Max(0.05, t));
                pnlSonuc.Bounds = new Rectangle(ortaX - w / 2, ortaY - h / 2, w, h);
            }, null, true);
        }
    }
}
