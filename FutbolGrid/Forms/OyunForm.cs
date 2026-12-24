using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace FutbolGrid
{
    public partial class OyunForm : Form
    {
        // --- Oyun ayarları ---
        private const int SORU_SURESI = 30;        // saniye
        private const int BASLANGIC_CANI = 3;
        // Her oyunun başlangıç akışı: 3 kolay, 5 orta, 5 zor soru; sonra tüm seviyelerden rastgele sorular
        private static readonly int[] AKIS_SORU = { 3, 5, 5 };
        private static readonly int[] AKIS_SEVIYE = { 1, 2, 3 };
        private const int KARISIK_ASAMA = 4;
        private const int PAS_CEZASI = 5;
        private const int ONERI_SAYISI = 8;
        private static readonly string[] SeviyeAdlari = { "Kolay", "Orta", "Zor", "Efsane", "Efsane+", "Efsane++" };

        private readonly Kullanici kullanici;
        private readonly Random rnd = new Random();

        private List<Soru> tumSorular;
        private List<Soru> kalanSorular;
        private List<string> oyuncuHavuzu;
        private Soru aktifSoru;
        private int maksSeviye;

        private int seviye;
        private int puan;
        private int can;
        private int dogru;
        private int yanlis;
        private int seri;
        private int enUzunSeri;
        private int soruNo;      // gösterilen soru sayısı
        private int asama = 1;   // 1 Kolay, 2 Orta, 3 Zor, 4 Karışık
        private int enYuksekAsama = 1;
        private int kalanSure;
        private bool oyunBitti;
        private bool oneriSeciliyor;
        private bool gecisSuruyor;
        private int kalanMs;
        private int gorunenPuan;
        private int oneriUzerinde = -1;
        private Timer puanAnimasyonu, vurguAnimasyonu, mesajAnimasyonu;
        private KartPanel pnlBanner;
        private Label lblBanner;
        private Point bayrakYeri, logoYeri;
        private int sonTikSaniye = -1;
        private DaireSayac sayac;
        private readonly List<BilinenCevap> bilinenler = new List<BilinenCevap>();
        private static readonly Color[] SeviyeRenkleri = { Color.FromArgb(120, 230, 140), Color.FromArgb(100, 181, 246), Color.FromArgb(255, 167, 38), Color.FromArgb(239, 83, 80) };

        // Formlar arası veri aktarımı: Ana Menü'den gelen kullanıcı
        public OyunForm(Kullanici oyuncu)
        {
            InitializeComponent();
            kullanici = oyuncu;
        }

        private void OyunForm_Load(object sender, EventArgs e)
        {
            Tema.FormuHazirla(this);
            picLogoKucuk.Image = Tema.Logo;
            Tema.Buton(btnTahmin, Tema.Yesil);
            Tema.Buton(btnPas, Color.FromArgb(90, 100, 95));
            timer1.Interval = 100;        // süre çubuğu akıcı aksın diye saniyede 10 güncelleme
            prgSure.Animasyonlu = false;
            // Sağdaki saniye sayacına yer açmak için bayrak/arma biraz sola alınır
            picBayrak.Left = lblUlke.Left = 150;
            lblArti.Left = 370;
            picLogo.Left = lblTakim.Left = 475;
            bayrakYeri = picBayrak.Location;
            logoYeri = picLogo.Location;
            if (txtCevap.Parent is KartPanel && txtCevap.Parent != kartCevap)
                lstOneri.Top = txtCevap.Parent.Bottom + 2;
            BannerHazirla();

            // Geri sayım sayacı: soru kartının sağında skor tabelası tarzı dijital sayaç
            sayac = new DaireSayac { Bounds = new Rectangle(740, 72, 170, 128), MaksimumMs = SORU_SURESI * 1000, KalanMs = SORU_SURESI * 1000 };
            kartSoru.Controls.Add(sayac);
            sayac.BringToFront();
            lblSure.Visible = false;

            tumSorular = SoruDeposu.DosyadanYukle();
            if (tumSorular.Count == 0)
            {
                MessageBox.Show("Soru dosyası bulunamadı ya da boş:\n" + SoruDeposu.SoruDosyasiYolu,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                oyunBitti = true;
                DialogResult = DialogResult.Cancel;
                return;
            }

            oyuncuHavuzu = SoruDeposu.OyuncuHavuzu(tumSorular);
            maksSeviye = tumSorular.Max(s => s.Seviye);
            puan = 0;
            can = BASLANGIC_CANI;
            Text = "FutbolGrid - " + kullanici.KullaniciAdi;
            SoruAkisiniHazirla();
            seviye = 1;
            kalanMs = SORU_SURESI * 1000;
            kalanSure = SORU_SURESI;
            lblUlke.Text = "";
            lblTakim.Text = "";
            EkraniGuncelle();
            Shown += (s, ev) => GeriSayim(YeniSoru);
        }

        private string SeviyeAdi(int s)
        {
            return s >= 1 && s <= SeviyeAdlari.Length ? SeviyeAdlari[s - 1] : "Seviye " + s;
        }

        /// <summary>Soru sırasını kurar: 3 kolay + 5 orta + 5 zor, ardından kalan tüm sorular karışık sırada.</summary>
        private void SoruAkisiniHazirla()
        {
            var karisik = tumSorular.OrderBy(x => rnd.Next()).ToList();
            kalanSorular = new List<Soru>();
            for (int i = 0; i < AKIS_SORU.Length; i++)
            {
                int sv = AKIS_SEVIYE[i];
                var secilen = karisik.Where(x => x.Seviye == sv).Take(AKIS_SORU[i]).ToList();
                // O seviyede yeterli soru yoksa en yakın seviyeden tamamla
                if (secilen.Count < AKIS_SORU[i])
                    secilen.AddRange(karisik.Where(x => !secilen.Contains(x) && !kalanSorular.Contains(x))
                        .OrderBy(x => Math.Abs(x.Seviye - sv)).Take(AKIS_SORU[i] - secilen.Count));
                foreach (Soru x in secilen) { kalanSorular.Add(x); karisik.Remove(x); }
            }
            // Sonrası rastgele: her soruda önce seviye rastgele seçilir (Kolay/Orta/Zor/Efsane eşit şansla),
            // sonra o seviyeden rastgele bir soru gelir. Böylece zor sorular yığılmaz.
            var gruplar = karisik.GroupBy(x => x.Seviye).Select(g => new Queue<Soru>(g)).ToList();
            while (gruplar.Count > 0)
            {
                int i = rnd.Next(gruplar.Count);
                kalanSorular.Add(gruplar[i].Dequeue());
                if (gruplar[i].Count == 0) gruplar.RemoveAt(i);
            }
        }

        /// <summary>Kaçıncı sorudayız, ona göre aşama (1 Kolay, 2 Orta, 3 Zor, 4 Karışık).</summary>
        private static int AsamaBul(int no)
        {
            int sinir = 0;
            for (int i = 0; i < AKIS_SORU.Length; i++)
            {
                sinir += AKIS_SORU[i];
                if (no <= sinir) return i + 1;
            }
            return KARISIK_ASAMA;
        }

        private static string AsamaAdi(int a)
        {
            return a == 1 ? "Kolay" : a == 2 ? "Orta" : a == 3 ? "Zor" : "Karışık";
        }

        private void YeniSoru()
        {
            if (oyunBitti) return;

            if (kalanSorular.Count == 0)
            {
                OyunuBitir("Tüm soruları tamamladın, efsanesin!");
                return;
            }

            // Aşama değişiyorsa önce bant göster, sonra soruya geç
            int yeniAsama = AsamaBul(soruNo + 1);
            if (yeniAsama != asama)
            {
                asama = yeniAsama;
                AsamaGecisi(yeniAsama);
                return;
            }
            soruNo++;

            aktifSoru = kalanSorular[0];
            kalanSorular.RemoveAt(0);
            seviye = aktifSoru.Seviye;

            ResmiDegistir(picBayrak, SoruDeposu.ResimGetir("Bayraklar", aktifSoru.Ulke, picBayrak.Width, picBayrak.Height));
            ResmiDegistir(picLogo, SoruDeposu.ResimGetir("Logolar", aktifSoru.Takim, picLogo.Width, picLogo.Height));
            lblUlke.Text = aktifSoru.Ulke;
            lblTakim.Text = aktifSoru.Takim;
            SoruGirisAnimasyonu();

            OneriGizle();
            txtCevap.Clear();
            txtCevap.Focus();
            kalanSure = SORU_SURESI;
            kalanMs = SORU_SURESI * 1000;
            timer1.Start();
            EkraniGuncelle();
        }

        /// <summary>Bayrak soldan, arma sağdan solarak kayar; "+" işareti hafifçe büyür.</summary>
        private void SoruGirisAnimasyonu()
        {
            Color soluk = Color.FromArgb(14, 33, 22);
            picBayrak.Opaklik = 0f;
            picLogo.Opaklik = 0f;
            picBayrak.Location = new Point(bayrakYeri.X - 50, bayrakYeri.Y);
            picLogo.Location = new Point(logoYeri.X + 50, logoYeri.Y);
            lblUlke.ForeColor = soluk;
            lblTakim.ForeColor = soluk;
            Animasyon.Baslat(380, t =>
            {
                picBayrak.Opaklik = (float)t;
                picLogo.Opaklik = (float)t;
                picBayrak.Location = new Point((int)(bayrakYeri.X - 50 * (1 - t)), bayrakYeri.Y);
                picLogo.Location = new Point((int)(logoYeri.X + 50 * (1 - t)), logoYeri.Y);
                lblUlke.ForeColor = Animasyon.RenkGecisi(soluk, Tema.SoluBeyaz, t);
                lblTakim.ForeColor = Animasyon.RenkGecisi(soluk, Tema.SoluBeyaz, t);
            });
            Animasyon.Baslat(420, t =>
            {
                Font eski = lblArti.Font;
                lblArti.Font = new Font("Segoe UI", (float)(22 + 14 * t), FontStyle.Bold);
                eski.Dispose();
            }, null, true);
        }

        private static void ResmiDegistir(GecisResmi kutu, Image yeni)
        {
            Image eski = kutu.Image;
            kutu.Image = yeni;
            if (eski != null) eski.Dispose();
        }

        private void EkraniGuncelle()
        {
            lblSeviye.Text = asama < KARISIK_ASAMA ? "Aşama: " + AsamaAdi(asama) : "Karışık · " + SeviyeAdi(seviye);
            lblSeviye.ForeColor = SeviyeRenkleri[Math.Max(0, Math.Min((asama < KARISIK_ASAMA ? asama : seviye) - 1, SeviyeRenkleri.Length - 1))];
            if (sayac != null) sayac.KalanMs = kalanMs;
            PuaniCanlandir();
            lblSeri.Text = "Seri: " + seri + (seri >= 3 ? " ★" : "");
            lblCan.Text = "Can: " + new string('♥', Math.Max(can, 0)) + new string('♡', Math.Max(BASLANGIC_CANI - can, 0));
            lblSure.Text = kalanSure + " sn";
            lblSure.ForeColor = kalanSure <= 10 ? Color.FromArgb(255, 110, 110) : Color.White;
            prgSure.Maximum = SORU_SURESI * 1000;
            prgSure.Value = Math.Max(0, Math.Min(kalanMs, SORU_SURESI * 1000));
            double oran = (double)kalanMs / (SORU_SURESI * 1000);
            prgSure.Renk = oran > 0.5 ? Animasyon.RenkGecisi(Tema.Altin, Tema.Yesil, (oran - 0.5) * 2)
                                      : Animasyon.RenkGecisi(Tema.Kirmizi, Tema.Altin, oran * 2);

            if (kalanSorular == null) kalanSorular = new List<Soru>();
            if (asama < KARISIK_ASAMA)
            {
                int bas = 0;
                for (int i = 0; i < asama - 1; i++) bas += AKIS_SORU[i];
                int buAsamada = Math.Max(0, soruNo - bas);
                int toplam = AKIS_SORU[asama - 1];
                lblSeviyeIlerleme.Text = AsamaAdi(asama) + " soruları: " + buAsamada + " / " + toplam +
                    "   ·   sonra " + (asama < AKIS_SORU.Length ? AsamaAdi(asama + 1).ToLower(new System.Globalization.CultureInfo("tr-TR")) + " sorular" : "karışık sorular");
                prgSeviye.Maximum = toplam;
                prgSeviye.Value = Math.Min(buAsamada, toplam);
            }
            else
            {
                lblSeviyeIlerleme.Text = "Karışık sorular  ·  " + soruNo + ". soru  ·  kalan " + kalanSorular.Count;
                prgSeviye.Maximum = 1;
                prgSeviye.Value = 1;
            }
        }

        /// <summary>Puan göstergesi yeni değere kadar sayarak yükselir.</summary>
        private void PuaniCanlandir()
        {
            if (gorunenPuan == puan) { lblPuan.Text = "Puan: " + puan; return; }
            Animasyon.Durdur(puanAnimasyonu);
            int baslangic = gorunenPuan, hedef = puan;
            puanAnimasyonu = Animasyon.Baslat(500, t =>
            {
                gorunenPuan = (int)Math.Round(baslangic + (hedef - baslangic) * t);
                lblPuan.Text = "Puan: " + gorunenPuan;
                lblPuan.ForeColor = Animasyon.RenkGecisi(hedef >= baslangic ? Tema.Altin : Tema.Kirmizi, Color.White, t);
            });
        }

        /// <summary>Mesaj koyu renkten asıl rengine doğru belirir.</summary>
        private void Mesaj(string metin, Color renk)
        {
            lblMesaj.Text = metin;
            Color koyu = Color.FromArgb(14, 33, 22);
            Animasyon.Durdur(mesajAnimasyonu);
            mesajAnimasyonu = Animasyon.Baslat(300, t => lblMesaj.ForeColor = Animasyon.RenkGecisi(koyu, renk, t));
        }

        /// <summary>Soru kartının kenarını kısa süre yeşil/kırmızı yakar.</summary>
        private void Vurgula(Color renk)
        {
            Animasyon.Durdur(vurguAnimasyonu);
            Color normalKenar = Color.FromArgb(90, 255, 255, 255);
            Color parlakDolgu = Animasyon.RenkGecisi(Tema.KartRengi, Color.FromArgb(225, renk), 0.4);
            vurguAnimasyonu = Animasyon.Baslat(900, t =>
            {
                // önce hızla parlar, sonra yavaşça söner
                double p = t < 0.2 ? t / 0.2 : 1 - (t - 0.2) / 0.8;
                kartSoru.Kenar = Animasyon.RenkGecisi(normalKenar, renk, p);
                kartSoru.Dolgu = Animasyon.RenkGecisi(Tema.KartRengi, parlakDolgu, p);
            });
        }

        private void tmrVurgu_Tick(object sender, EventArgs e)
        {
            tmrVurgu.Stop();
            kartSoru.Kenar = Color.FromArgb(90, 255, 255, 255);
            kartSoru.Dolgu = Tema.KartRengi;
        }

        // ---------- Öneri listesi (otomatik tamamlama) ----------
        private void txtCevap_TextChanged(object sender, EventArgs e)
        {
            if (oneriSeciliyor || oyuncuHavuzu == null) return;

            List<string> oneriler = SoruDeposu.Oneriler(oyuncuHavuzu, txtCevap.Text, ONERI_SAYISI);
            if (oneriler.Count == 0)
            {
                OneriGizle();
                return;
            }

            lstOneri.BeginUpdate();
            lstOneri.Items.Clear();
            foreach (string isim in oneriler) lstOneri.Items.Add(isim);
            lstOneri.EndUpdate();
            lstOneri.Height = oneriler.Count * lstOneri.ItemHeight + 4;
            lstOneri.Visible = true;
            lstOneri.BringToFront();
        }

        private void lstOneri_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool secili = (e.State & DrawItemState.Selected) != 0 || e.Index == oneriUzerinde;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var arka = new SolidBrush(Tema.Gece)) g.FillRectangle(arka, e.Bounds);
            if (secili)
            {
                var r = new Rectangle(e.Bounds.X + 3, e.Bounds.Y + 2, e.Bounds.Width - 7, e.Bounds.Height - 4);
                using (var yol = Tema.YuvarlakDikdortgen(r, 8))
                using (var firca = new SolidBrush(Tema.KoyuYesil))
                    g.FillPath(firca, yol);
            }
            string isim = lstOneri.Items[e.Index].ToString();
            var yaziAlani = new Rectangle(e.Bounds.X + 14, e.Bounds.Y, e.Bounds.Width - 20, e.Bounds.Height);
            TextRenderer.DrawText(g, "⚽  " + isim, lstOneri.Font, yaziAlani, secili ? Tema.Altin : Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        private void lstOneri_MouseMove(object sender, MouseEventArgs e)
        {
            int i = lstOneri.IndexFromPoint(e.Location);
            if (i == oneriUzerinde) return;
            oneriUzerinde = i;
            lstOneri.Invalidate();
        }

        private void OneriGizle()
        {
            oneriUzerinde = -1;
            lstOneri.Visible = false;
            lstOneri.Items.Clear();
        }

        private void OneriSec(int indeks)
        {
            if (indeks < 0 || indeks >= lstOneri.Items.Count) return;
            oneriSeciliyor = true;
            txtCevap.Text = lstOneri.Items[indeks].ToString();
            txtCevap.SelectionStart = txtCevap.Text.Length;
            oneriSeciliyor = false;
            OneriGizle();
            TahminEt();
        }

        private void txtCevap_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            // Ok tuşları ve Enter metin kutusunda kalsın (odak başka kontrole geçmesin)
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape)
                e.IsInputKey = true;
        }

        private void txtCevap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && lstOneri.Visible)
            {
                lstOneri.SelectedIndex = Math.Min(lstOneri.SelectedIndex + 1, lstOneri.Items.Count - 1);
                e.Handled = e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Up && lstOneri.Visible)
            {
                lstOneri.SelectedIndex = Math.Max(lstOneri.SelectedIndex - 1, 0);
                e.Handled = e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                OneriGizle();
                e.Handled = e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.Handled = e.SuppressKeyPress = true;
                if (lstOneri.Visible && lstOneri.SelectedIndex >= 0) OneriSec(lstOneri.SelectedIndex);
                else TahminEt();
            }
        }

        private void lstOneri_MouseClick(object sender, MouseEventArgs e)
        {
            OneriSec(lstOneri.IndexFromPoint(e.Location));
        }

        // ---------- Oyuncu hamleleri ----------
        private void btnTahmin_Click(object sender, EventArgs e)
        {
            TahminEt();
        }

        private void TahminEt()
        {
            if (oyunBitti || gecisSuruyor || aktifSoru == null) return;
            string girdi = txtCevap.Text.Trim();
            if (girdi.Length == 0) return;
            OneriGizle();

            string oyuncuAdi;
            if (aktifSoru.DogruMu(girdi, out oyuncuAdi))
            {
                timer1.Stop();
                seri++;
                enUzunSeri = Math.Max(enUzunSeri, seri);
                int seriBonusu = Math.Min((seri - 1) * 5, 20);
                int kazanilan = 10 * seviye + kalanSure / 3 + seriBonusu;
                puan += kazanilan;
                dogru++;

                Ses.Cal("dogru");
                bilinenler.Add(new BilinenCevap { Oyuncu = oyuncuAdi, Ulke = aktifSoru.Ulke, Takim = aktifSoru.Takim });
                lstDogrular.Items.Insert(0, "✔  " + oyuncuAdi + "   (" + aktifSoru.Ulke + " · " + aktifSoru.Takim + ")   +" + kazanilan);
                Mesaj("GOL! " + oyuncuAdi + "  +" + kazanilan + " puan" + (seriBonusu > 0 ? "  (seri bonusu +" + seriBonusu + ")" : ""),
                    Color.FromArgb(120, 230, 140));
                Vurgula(Tema.Yesil);

                YeniSoru();
            }
            else
            {
                yanlis++;
                seri = 0;
                Ses.Cal("yanlis");
                txtCevap.SelectAll();
                Vurgula(Tema.Kirmizi);
                CanKaybet("Ofsayt! \"" + girdi + "\" bu soruya uymuyor. Tekrar dene.");
            }
        }

        private void btnPas_Click(object sender, EventArgs e)
        {
            if (oyunBitti || gecisSuruyor || aktifSoru == null) return;
            timer1.Stop();
            seri = 0;
            puan = Math.Max(0, puan - PAS_CEZASI);
            Mesaj("Pas geçtin (-" + PAS_CEZASI + "). Örnek cevap: " + aktifSoru.OrnekCevap(rnd), Tema.Turuncu);
            YeniSoru();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            kalanMs -= timer1.Interval;
            kalanSure = (int)Math.Ceiling(kalanMs / 1000.0);
            EkraniGuncelle();
            if (kalanSure <= 5 && kalanSure > 0 && kalanSure != sonTikSaniye)
            {
                sonTikSaniye = kalanSure;
                Ses.Cal("tik");
            }

            if (kalanMs <= 0)
            {
                timer1.Stop();
                yanlis++;
                seri = 0;
                Ses.Cal("yanlis");
                Vurgula(Tema.Kirmizi);
                string ornek = aktifSoru.OrnekCevap(rnd);
                if (CanKaybet("Süre doldu! Örnek cevap: " + ornek))
                    YeniSoru();
            }
        }

        /// <summary>Bir can düşürür. Oyun devam ediyorsa true döner.</summary>
        private bool CanKaybet(string mesaj)
        {
            can--;
            Mesaj(mesaj, Color.FromArgb(255, 120, 120));
            EkraniGuncelle();

            if (can <= 0)
            {
                OyunuBitir("Canların bitti!");
                return false;
            }
            return true;
        }

        /// <summary>Oyun başında 3-2-1-BAŞLA geri sayımı.</summary>
        private void GeriSayim(Action bitince)
        {
            gecisSuruyor = true;
            string[] adimlar = { "3", "2", "1", "BAŞLA!" };
            const int genislik = 300, yukseklik = 170;
            int ortaX = ClientSize.Width / 2, ortaY = kartSoru.Top + kartSoru.Height / 2;
            pnlBanner.Visible = true;
            pnlBanner.BringToFront();

            Action<int> adim = null;
            adim = i =>
            {
                if (i >= adimlar.Length || IsDisposed)
                {
                    pnlBanner.Visible = false;
                    gecisSuruyor = false;
                    if (!IsDisposed) bitince();
                    return;
                }
                bool son = i == adimlar.Length - 1;
                lblBanner.Text = adimlar[i];
                lblBanner.Font = new Font("Segoe UI", son ? 34F : 54F, FontStyle.Bold);
                lblBanner.ForeColor = son ? Color.FromArgb(120, 230, 140) : Tema.Altin;
                Ses.Cal(son ? "basla" : "bip");
                int w0 = son ? 420 : genislik;
                Animasyon.Baslat(380, t =>
                {
                    int w = (int)(w0 * Math.Max(0.1, t)), h = (int)(yukseklik * Math.Max(0.1, t));
                    pnlBanner.Bounds = new Rectangle(ortaX - w / 2, ortaY - h / 2, w, h);
                }, () => Animasyon.Baslat(1, t => { }, () => adim(i + 1), false, son ? 420 : 300), true);
            };
            adim(0);
        }

        private void BannerHazirla()
        {
            pnlBanner = new KartPanel
            {
                Dolgu = Color.FromArgb(245, 12, 45, 25),
                Kenar = Tema.Altin,
                Yaricap = 22,
                Visible = false
            };
            lblBanner = new Label
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ForeColor = Tema.Altin,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlBanner.Controls.Add(lblBanner);
            Controls.Add(pnlBanner);
        }

        /// <summary>Ekranın ortasında açılıp kapanan aşama geçiş bandı (Orta → Zor → Karışık).</summary>
        private void AsamaGecisi(int yeniAsama)
        {
            timer1.Stop();
            OneriGizle();
            gecisSuruyor = true;
            Ses.Cal("seviye");
            if (yeniAsama > enYuksekAsama)
            {
                enYuksekAsama = yeniAsama;
                // en yüksek ulaşılan aşama kayıt olarak saklanır
                if (yeniAsama > kullanici.OyunSeviyesi)
                {
                    try { Veritabani.OyunSeviyesiKaydet(kullanici.Id, yeniAsama); kullanici.OyunSeviyesi = yeniAsama; }
                    catch (Exception ex) { Program.HataYaz(ex); }
                }
            }

            var tr = new System.Globalization.CultureInfo("tr-TR");
            lblBanner.Text = yeniAsama < KARISIK_ASAMA
                ? "SEVİYE ATLADIN!\n" + AsamaAdi(yeniAsama).ToUpper(tr) + " SORULAR  ·  " + AKIS_SORU[yeniAsama - 1] + " soru"
                : "SEVİYE ATLADIN!\nKARIŞIK SORULAR  ·  her seviyeden rastgele";
            lblBanner.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            const int genislik = 620, yukseklik = 170;
            int ortaX = ClientSize.Width / 2, ortaY = kartSoru.Top + kartSoru.Height / 2;
            pnlBanner.Visible = true;
            pnlBanner.BringToFront();

            Animasyon.Baslat(450, t =>
            {
                int w = (int)(genislik * Math.Max(0.05, t)), h = (int)(yukseklik * Math.Max(0.05, t));
                pnlBanner.Bounds = new Rectangle(ortaX - w / 2, ortaY - h / 2, w, h);
            }, () =>
            {
                Animasyon.Baslat(350, t =>
                {
                    int w = (int)(genislik * (1 - t * 0.95)), h = (int)(yukseklik * (1 - t * 0.95));
                    pnlBanner.Bounds = new Rectangle(ortaX - w / 2, ortaY - h / 2, w, h);
                }, () =>
                {
                    pnlBanner.Visible = false;
                    gecisSuruyor = false;
                    YeniSoru();
                }, false, 1300);
            }, true);
        }

        private void OyunuBitir(string neden)
        {
            if (oyunBitti) return;
            oyunBitti = true;
            timer1.Stop();
            OneriGizle();
            Ses.Cal("duduk");

            var sonuc = new OyunSonucu
            {
                Puan = puan,
                UlasilanSeviye = enYuksekAsama,
                DogruSayisi = dogru,
                YanlisSayisi = yanlis,
                EnUzunSeri = enUzunSeri,
                BitisNedeni = neden,
                OncekiHesapSeviyesi = kullanici.HesapSeviyesi,
                Tarih = DateTime.Now,
                Mod = "Klasik",
                Cevaplar = new List<BilinenCevap>(bilinenler)
            };

            Kullanici guncel = kullanici;
            try
            {
                Veritabani.OyunKaydet(kullanici.Id, sonuc);
                guncel = Veritabani.KullaniciGetir(kullanici.Id) ?? kullanici;
                GunlugeYaz(sonuc);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Skor kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Formlar arası veri aktarımı: sonuç SonucForm'a gönderilir
            using (var sonucFormu = new SonucForm(sonuc, guncel))
            {
                DialogResult secim = sonucFormu.ShowDialog(this);
                DialogResult = secim == DialogResult.Retry ? DialogResult.Retry : DialogResult.OK;
            }
        }

        /// <summary>Dosyalama: her oyun oyun_log.txt dosyasına eklenir.</summary>
        private void GunlugeYaz(OyunSonucu s)
        {
            string yol = Path.Combine(Application.StartupPath, "oyun_log.txt");
            string satir = string.Format("{0:dd.MM.yyyy HH:mm} | {1} | Puan: {2} | Seviye: {3} | Doğru: {4} | Yanlış: {5} | En uzun seri: {6} | {7}",
                s.Tarih, kullanici.KullaniciAdi, s.Puan, s.UlasilanSeviye, s.DogruSayisi, s.YanlisSayisi, s.EnUzunSeri, s.BitisNedeni);
            File.AppendAllText(yol, satir + Environment.NewLine);
        }

        private void OyunForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (oyunBitti || Animasyon.Soluyor(this)) return;

            timer1.Stop();
            DialogResult cevap = MessageBox.Show("Oyundan çıkmak istiyor musun?\nBu oyunun puanı kaydedilmeyecek.",
                "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.No)
            {
                e.Cancel = true;
                timer1.Start();
            }
            else
            {
                DialogResult = DialogResult.Cancel;
            }
        }
    }
}
