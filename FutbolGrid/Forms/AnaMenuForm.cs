using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace FutbolGrid
{
    public partial class AnaMenuForm : Form
    {
        private Kullanici kullanici;
        private YuvarlakButon btnLig;
        private System.Windows.Forms.Label lblLig;

        /// <summary>true ise Program.cs tekrar giriş ekranını açar.</summary>
        public bool OturumKapatildi { get; private set; }

        // Formlar arası veri aktarımı: GirisForm'dan gelen kullanıcı yapıcı metotla alınır
        public AnaMenuForm(Kullanici girisYapan)
        {
            InitializeComponent();
            kullanici = girisYapan;
        }

        private void AnaMenuForm_Load(object sender, EventArgs e)
        {
            AyarlarMenusuEkle();
            Tema.FormuHazirla(this);
            Tema.Menu(menuStrip1);
            picLogo.Image = Tema.Logo;
            Tema.Buton(btnYeniOyun, Tema.Yesil);
            Tema.Buton(btnGrid, System.Drawing.Color.FromArgb(142, 68, 173));
            Tema.Buton(btnProfil, System.Drawing.Color.FromArgb(0, 137, 123));
            Tema.Buton(btnIstatistik, System.Drawing.Color.FromArgb(30, 136, 229));
            Tema.Buton(btnNasil, System.Drawing.Color.FromArgb(239, 108, 0));
            Tema.Buton(btnCikis, System.Drawing.Color.FromArgb(90, 60, 60));
            LigArayuzuEkle();
            BilgileriGuncelle();
            Shown += (s, ev) => SampiyonluklariGoster();
        }

        /// <summary>Menüye "Süper Lig" butonu, sol karta lig durumu ve Oyun menüsüne kısayol ekler.</summary>
        private void LigArayuzuEkle()
        {
            btnCikis.SetBounds(210, 242, 180, 52);
            btnLig = new YuvarlakButon { Text = "🏆  Süper Lig", Font = btnGrid.Font, Bounds = new System.Drawing.Rectangle(20, 242, 180, 52) };
            Tema.Buton(btnLig, System.Drawing.Color.FromArgb(198, 40, 40));
            btnLig.Click += LigAc;
            pnlMenu.Controls.Add(btnLig);

            lblLig = new System.Windows.Forms.Label
            {
                Bounds = new System.Drawing.Rectangle(20, 238, 375, 66), BackColor = System.Drawing.Color.Transparent,
                Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold), Cursor = Cursors.Hand
            };
            lblLig.Click += LigAc;
            pnlProfil.Controls.Add(lblLig);

            var mnuLig = new ToolStripMenuItem("Haftalık Süper Lig") { ShortcutKeys = Keys.Control | Keys.L };
            mnuLig.Click += LigAc;
            var oyunMenusu = (ToolStripMenuItem)menuStrip1.Items[0];
            oyunMenusu.DropDownItems.Insert(Math.Min(2, oyunMenusu.DropDownItems.Count), mnuLig);
        }

        private void LigAc(object sender, EventArgs e)
        {
            using (var lig = new LigForm(kullanici)) lig.ShowDialog(this);
            BilgileriGuncelle();
        }

        /// <summary>Kullanıcının kazandığı ve henüz görmediği haftalık şampiyonlukları kutlar.</summary>
        private void SampiyonluklariGoster()
        {
            var yeni = Veritabani.YeniSampiyonluklar(kullanici.Id);
            if (yeni.Count == 0) return;
            Ses.Cal("seviye");
            MessageBox.Show("TEBRİKLER, ŞAMPİYON OLDUN! 🏆\n\n" + string.Join("\n", yeni) +
                "\n\nHer şampiyonluk için +" + Lig.SAMPIYONLUK_SEVIYE_ODULU + " seviye ödülü hesabına eklendi.",
                "Haftalık Süper Lig", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Kullanıcının kendi bilgisayarındaki bir logo resmini seçilen takımın arması olarak kopyalar
        /// (Images\Logolar\Takım.png). Oyundaki varsayılan arma Images\Logolar\_varsayilan klasörüne yedeklenir.
        /// </summary>
        private void TakimLogosuYukle()
        {
            var takimlar = new System.Collections.Generic.SortedSet<string>(StringComparer.CurrentCulture);
            try { foreach (Soru soru in SoruDeposu.DosyadanYukle()) takimlar.Add(soru.Takim); } catch { }
            foreach (string t in Lig.Takimlar) takimlar.Add(t);

            using (var secim = new Form())
            {
                secim.Text = "Takım logosu yükle";
                secim.ClientSize = new System.Drawing.Size(380, 150);
                secim.FormBorderStyle = FormBorderStyle.FixedDialog;
                secim.StartPosition = FormStartPosition.CenterParent;
                secim.MaximizeBox = secim.MinimizeBox = false;
                var lbl = new System.Windows.Forms.Label { Text = "Logosunu değiştireceğin takım:", Bounds = new System.Drawing.Rectangle(16, 14, 340, 22) };
                var cmb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Bounds = new System.Drawing.Rectangle(16, 40, 346, 26) };
                foreach (string t in takimlar) cmb.Items.Add(t);
                if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
                var btnSec = new Button { Text = "Resim seç...", DialogResult = DialogResult.OK, Bounds = new System.Drawing.Rectangle(150, 96, 100, 32) };
                var btnIptal = new Button { Text = "İptal", DialogResult = DialogResult.Cancel, Bounds = new System.Drawing.Rectangle(262, 96, 100, 32) };
                secim.Controls.AddRange(new Control[] { lbl, cmb, btnSec, btnIptal });
                secim.AcceptButton = btnSec; secim.CancelButton = btnIptal;
                if (secim.ShowDialog(this) != DialogResult.OK || cmb.SelectedItem == null) return;
                string takim = cmb.SelectedItem.ToString();

                using (var dosya = new OpenFileDialog { Title = takim + " logosu", Filter = "Resim dosyaları|*.png;*.jpg;*.jpeg;*.bmp;*.gif" })
                {
                    if (dosya.ShowDialog(this) != DialogResult.OK) return;
                    try
                    {
                        string klasor = Path.Combine(Application.StartupPath, "Images", "Logolar");
                        string hedef = Path.Combine(klasor, takim + ".png");
                        string yedekKlasor = Path.Combine(klasor, "_varsayilan");
                        Directory.CreateDirectory(yedekKlasor);
                        string yedek = Path.Combine(yedekKlasor, takim + ".png");
                        if (File.Exists(hedef) && !File.Exists(yedek)) File.Copy(hedef, yedek);
                        using (var akis = new MemoryStream(File.ReadAllBytes(dosya.FileName)))
                        using (var resim = System.Drawing.Image.FromStream(akis))
                        using (var kopya = new System.Drawing.Bitmap(resim))
                            kopya.Save(hedef, System.Drawing.Imaging.ImageFormat.Png);
                        MessageBox.Show(takim + " logosu güncellendi. Oyunda bu takım artık senin seçtiğin logoyla görünecek.\n" +
                            "Eski armaya dönmek için Images\\Logolar\\_varsayilan klasöründeki dosyayı geri kopyalayabilirsin.",
                            "Logo yüklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        Program.HataYaz(ex);
                        MessageBox.Show("Logo kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BilgileriGuncelle()
        {
            try { Veritabani.LigHaftalariniKapat(Lig.BuHafta, 4); }
            catch (Exception ex) { Program.HataYaz(ex); }
            kullanici = Veritabani.KullaniciGetir(kullanici.Id) ?? kullanici;
            if (lblLig != null)
            {
                string takim = Veritabani.LigTakimiGetir(kullanici.Id, Lig.BuHafta);
                if (takim == null)
                {
                    lblLig.Text = "🏆 Süper Lig: bu hafta henüz takım seçmedin!\nTıkla ve boş bir takım kap.";
                    lblLig.ForeColor = System.Drawing.Color.FromArgb(255, 200, 120);
                }
                else
                {
                    DataTable t = Veritabani.LigTablosu(Lig.BuHafta);
                    int sira = 0, puan = 0;
                    for (int i = 0; i < t.Rows.Count; i++)
                        if (Convert.ToInt32(t.Rows[i]["KullaniciId"]) == kullanici.Id) { sira = i + 1; puan = Convert.ToInt32(t.Rows[i]["Puan"]); }
                    lblLig.Text = "🏆 Lig takımın: " + takim + "  ·  " + puan + " puan  ·  " + sira + ". sıra\nŞampiyon belli olmasına: " + Lig.KalanSureMetni();
                    lblLig.ForeColor = sira == 1 ? Tema.Altin : System.Drawing.Color.White;
                }
            }

            lblHosgeldin.Text = "Hoş geldin, " + kullanici.KullaniciAdi + "!";
            lblHesapSeviyesi.Text = "Hesap Seviyesi: " + kullanici.HesapSeviyesi + "  ·  " + kullanici.Unvan;
            prgSeviye.Value = kullanici.SeviyeIlerlemesi;
            lblIlerleme.Text = "Sonraki seviyeye: " + kullanici.SeviyeIlerlemesi + " / 100 puan";
            lblToplamPuan.Text = "Toplam Puan: " + kullanici.ToplamPuan;
            lblEnYuksek.Text = "En Yüksek Oyun: " + kullanici.EnYuksekPuan;
            lblOyunSayisi.Text = "Oynanan Oyun: " + kullanici.OyunSayisi + "  ·  En iyi aşama: " + (kullanici.OyunSeviyesi >= 4 ? "Karışık" : kullanici.OyunSeviyesi == 3 ? "Zor" : kullanici.OyunSeviyesi == 2 ? "Orta" : "Kolay");
            Text = "FutbolGrid - " + kullanici.KullaniciAdi;
        }

        /// <summary>Menüye "Ayarlar > Ses Efektleri" seçeneğini ekler.</summary>
        private void AyarlarMenusuEkle()
        {
            var mnuAyarlar = new ToolStripMenuItem("&Ayarlar");
            var mnuSes = new ToolStripMenuItem("Ses Efektleri") { CheckOnClick = true, Checked = Ses.Acik };
            mnuSes.CheckedChanged += (s, e) =>
            {
                Ses.Acik = mnuSes.Checked;
                if (mnuSes.Checked) Ses.Cal("dogru");
            };
            mnuAyarlar.DropDownItems.Add(mnuSes);
            var mnuLogo = new ToolStripMenuItem("Takım Logosu Yükle...");
            mnuLogo.Click += (s, e) => TakimLogosuYukle();
            mnuAyarlar.DropDownItems.Add(mnuLogo);
            menuStrip1.Items.Insert(menuStrip1.Items.Count - 1, mnuAyarlar);
        }

        // ---------- Oyun ----------
        private void YeniOyunBaslat(object sender, EventArgs e)
        {
            DialogResult sonuc;
            do
            {
                Hide();
                using (var oyun = new OyunForm(kullanici))
                {
                    sonuc = oyun.ShowDialog();
                }
                Show();
                BilgileriGuncelle();
            }
            while (sonuc == DialogResult.Retry); // Sonuç ekranında "Tekrar Oyna" seçildiyse
        }

        private void GridAc(object sender, EventArgs e)
        {
            Hide();
            using (var grid = new GridForm(kullanici)) grid.ShowDialog();
            Show();
            BilgileriGuncelle();
        }

        private void ProfilAc(object sender, EventArgs e)
        {
            using (var profil = new ProfilForm(kullanici)) profil.ShowDialog(this);
        }

        private void IstatistikleriAc(object sender, EventArgs e)
        {
            using (var ist = new IstatistikForm(kullanici))
            {
                ist.ShowDialog(this);
            }
        }

        private void CikisYap(object sender, EventArgs e)
        {
            OturumKapatildi = true;
            Close();
        }

        private void mnuKapat_Click(object sender, EventArgs e)
        {
            OturumKapatildi = false;
            Close();
        }

        // ---------- Dosya ----------
        /// <summary>Dosyalama: kullanıcının oyun geçmişini .txt / .csv olarak kaydeder.</summary>
        private void mnuDisaAktar_Click(object sender, EventArgs e)
        {
            using (var kaydet = new SaveFileDialog())
            {
                kaydet.Title = "Skorları Dışa Aktar";
                kaydet.Filter = "Metin dosyası (*.txt)|*.txt|CSV dosyası (*.csv)|*.csv";
                kaydet.FileName = "skorlar_" + kullanici.KullaniciAdi + "_" + DateTime.Now.ToString("yyyyMMdd");

                if (kaydet.ShowDialog() != DialogResult.OK) return;

                DataTable oyunlar = Veritabani.OyunlariGetir(kullanici.Id);
                bool csv = Path.GetExtension(kaydet.FileName).ToLower() == ".csv";

                using (var yazici = new StreamWriter(kaydet.FileName, false, Encoding.UTF8))
                {
                    if (csv)
                    {
                        yazici.WriteLine("No;Tarih;Puan;Seviye;Dogru;Yanlis");
                    }
                    else
                    {
                        yazici.WriteLine("FutbolGrid - Skor Raporu");
                        yazici.WriteLine("Oyuncu      : " + kullanici.KullaniciAdi);
                        yazici.WriteLine("Hesap Sev.  : " + kullanici.HesapSeviyesi);
                        yazici.WriteLine("Toplam Puan : " + kullanici.ToplamPuan);
                        yazici.WriteLine("Rapor Tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                        yazici.WriteLine(new string('-', 60));
                    }

                    int no = 1;
                    foreach (DataRow satir in oyunlar.Rows)
                    {
                        if (csv)
                            yazici.WriteLine(string.Join(";", no, satir["Tarih"], satir["Puan"],
                                satir["UlasilanSeviye"], satir["DogruSayisi"], satir["YanlisSayisi"]));
                        else
                            yazici.WriteLine(string.Format("{0,3}. {1}  Puan: {2,4}  Seviye: {3}  Doğru: {4}  Yanlış: {5}",
                                no, satir["Tarih"], satir["Puan"], satir["UlasilanSeviye"],
                                satir["DogruSayisi"], satir["YanlisSayisi"]));
                        no++;
                    }
                }

                MessageBox.Show(oyunlar.Rows.Count + " oyun kaydı dosyaya yazıldı.", "Dışa Aktarıldı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void mnuSoruDosyasi_Click(object sender, EventArgs e)
        {
            if (!File.Exists(SoruDeposu.SoruDosyasiYolu))
            {
                MessageBox.Show("Soru dosyası bulunamadı:\n" + SoruDeposu.SoruDosyasiYolu, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Process.Start("notepad.exe", "\"" + SoruDeposu.SoruDosyasiYolu + "\"");
        }

        private void mnuLogAc_Click(object sender, EventArgs e)
        {
            string yol = Path.Combine(Application.StartupPath, "oyun_log.txt");
            if (!File.Exists(yol))
            {
                MessageBox.Show("Henüz oyun kaydı yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Process.Start("notepad.exe", "\"" + yol + "\"");
        }

        // ---------- Yardım ----------
        private void mnuNasilOynanir_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "• Ekranda bir ülke ve bir kulüp görünür.\n" +
                "• O ülkeden olup o kulüpte oynamış bir futbolcunun adını yaz.\n" +
                "• Soyadı yazman da yeterli (Örn: Messi).\n\n" +
                "• Yazarken aşağıda futbolcu önerileri çıkar; ok tuşlarıyla seçip Enter'a basabilirsin.\n\n" +
                "Puan: Doğru cevap = 10 x seviye + kalan süre bonusu + seri bonusu\n" +
                "Her soru için 30 saniyen var. 3 canın var.\n" +
                "Yanlış cevap veya süre bitimi = 1 can kaybı.\n" +
                "Pas geçmek 5 puana mal olur.\n\n" +
                "Her oyun 3 kolay, 5 orta ve 5 zor soruyla başlar; sonra her seviyeden rastgele sorularla devam eder.\n\n" +
                "GRID MODU: 3 ülke × 3 kulüpten oluşan tabloda her kutuya uygun bir futbolcu yaz.\n" +
                "9 tahmin hakkın var, aynı oyuncuyu iki kez kullanamazsın. Az cevaplı (nadir) kutular daha çok puan verir.\n" +
                "Günün Gridi her gün herkes için aynıdır.\n" +
                "Her 100 toplam puan hesap seviyeni 1 artırır.\n" +
                "\n" +
                "HAFTALIK SÜPER LİG: Her hafta Süper Lig takımlarından birini seç (seçilen takımı başkası alamaz).\n" +
                "Oyunlarda kazandığın puanlar takımına yazılır. Pazar gecesi en çok puanı toplayan şampiyon olur ve +2 hesap seviyesi (+200 puan) kazanır.\n" +
                "Pazartesi puanlar sıfırlanır, herkes yeni takımını seçer.",
                "Nasıl Oynanır?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuHakkinda_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "FutbolGrid v1.0\n\nGörsel Programlama 2026-2027 Güz Dönemi Proje Ödevi\n" +
                "C# Windows Forms + SQLite",
                "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
