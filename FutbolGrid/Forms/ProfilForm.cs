using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>Profil: kullanıcı bilgileri, puanlar, son oyunlar ve doğru bildiği ülkeler (bayraklarıyla).</summary>
    public class ProfilForm : Form
    {
        private readonly Kullanici kullanici;
        private KartPanel kartBaslik, kartSon, kartUlke;
        private Panel pnlAvatar;
        private Label lblAd, lblUnvan, lblUyelik, lblSeviye, lblIlerleme;
        private CizgiBar barSeviye;
        private ListView lstSon;
        private FlowLayoutPanel akisUlkeler;
        private YuvarlakButon btnKapat;

        // Formlar arası veri aktarımı: Ana Menü'den kullanıcı gelir
        public ProfilForm(Kullanici oyuncu)
        {
            kullanici = oyuncu;
            ArayuzuOlustur();
            Load += ProfilForm_Load;
        }

        private static Label Etiket(string metin, float boyut, FontStyle stil, Color renk, Rectangle yer,
            ContentAlignment hiza = ContentAlignment.MiddleLeft)
        {
            return new Label
            {
                Text = metin, Font = new Font("Segoe UI", boyut, stil), ForeColor = renk, BackColor = Color.Transparent,
                Bounds = yer, TextAlign = hiza, AutoEllipsis = true
            };
        }

        private void ArayuzuOlustur()
        {
            Text = "FutbolGrid - Profilim";
            ClientSize = new Size(940, 680);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10F);
            BackColor = Tema.KoyuYesil;

            // --- Başlık kartı: avatar, ad, unvan, seviye
            kartBaslik = new KartPanel { Bounds = new Rectangle(20, 16, 900, 140) };
            pnlAvatar = new Panel { Bounds = new Rectangle(22, 20, 100, 100), BackColor = Color.Transparent };
            pnlAvatar.Paint += AvatarCiz;
            lblAd = Etiket("", 22F, FontStyle.Bold, Color.White, new Rectangle(140, 16, 460, 44));
            lblUnvan = Etiket("", 11F, FontStyle.Bold, Tema.Altin, new Rectangle(143, 60, 300, 24));
            lblUyelik = Etiket("", 9.5F, FontStyle.Regular, Tema.SoluBeyaz, new Rectangle(143, 86, 400, 22));
            lblSeviye = Etiket("", 13F, FontStyle.Bold, Tema.Altin, new Rectangle(620, 22, 260, 28), ContentAlignment.MiddleRight);
            barSeviye = new CizgiBar { Bounds = new Rectangle(620, 60, 260, 14), Renk = Tema.Altin };
            lblIlerleme = Etiket("", 9F, FontStyle.Regular, Tema.SoluBeyaz, new Rectangle(620, 80, 260, 20), ContentAlignment.MiddleRight);
            kartBaslik.Controls.AddRange(new Control[] { pnlAvatar, lblAd, lblUnvan, lblUyelik, lblSeviye, barSeviye, lblIlerleme });

            // --- Son oyunlar
            kartSon = new KartPanel { Bounds = new Rectangle(20, 300, 560, 310) };
            kartSon.Controls.Add(Etiket("Son Oyunlarım", 13F, FontStyle.Bold, Tema.Altin, new Rectangle(18, 10, 300, 28)));
            lstSon = new ListView
            {
                Bounds = new Rectangle(16, 44, 528, 250),
                View = View.Details, FullRowSelect = true, HeaderStyle = ColumnHeaderStyle.Nonclickable,
                BackColor = Tema.Gece, ForeColor = Color.White, BorderStyle = BorderStyle.None, OwnerDraw = true,
                Font = new Font("Segoe UI", 10F)
            };
            lstSon.Columns.Add("Tarih", 130);
            lstSon.Columns.Add("Mod", 70);
            lstSon.Columns.Add("Puan", 70, HorizontalAlignment.Center);
            lstSon.Columns.Add("Seviye", 80, HorizontalAlignment.Center);
            lstSon.Columns.Add("D / Y", 75, HorizontalAlignment.Center);
            lstSon.Columns.Add("Seri", 80, HorizontalAlignment.Center);
            lstSon.DrawColumnHeader += BaslikCiz;
            lstSon.DrawItem += (s, e) => { };
            lstSon.DrawSubItem += SatirCiz;
            kartSon.Controls.Add(lstSon);

            // --- Bildiği ülkeler (bayraklı)
            kartUlke = new KartPanel { Bounds = new Rectangle(600, 300, 320, 310) };
            kartUlke.Controls.Add(Etiket("En Çok Bildiğin Ülkeler", 13F, FontStyle.Bold, Tema.Altin, new Rectangle(18, 10, 290, 28)));
            akisUlkeler = new FlowLayoutPanel
            {
                Bounds = new Rectangle(14, 44, 294, 252), AutoScroll = true, BackColor = Tema.Gece,
                FlowDirection = FlowDirection.LeftToRight, WrapContents = true, Padding = new Padding(4)
            };
            kartUlke.Controls.Add(akisUlkeler);

            btnKapat = new YuvarlakButon { Text = "Kapat", Bounds = new Rectangle(780, 624, 140, 42), Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            btnKapat.Click += (s, e) => Close();
            CancelButton = btnKapat;

            Controls.Add(btnKapat);
            Controls.Add(kartUlke);
            Controls.Add(kartSon);
            Controls.Add(kartBaslik);
        }

        private void ProfilForm_Load(object sender, EventArgs e)
        {
            Kullanici k = Veritabani.KullaniciGetir(kullanici.Id) ?? kullanici;
            ProfilOzeti ozet = Veritabani.ProfilOzetiGetir(k.Id);

            lblAd.Text = k.KullaniciAdi;
            lblUnvan.Text = "★ " + k.Unvan;
            lblUyelik.Text = "Üyelik: " + k.KayitTarihi.ToString("dd.MM.yyyy") +
                             (string.IsNullOrEmpty(k.Eposta) ? "" : "   •   " + k.Eposta);
            lblSeviye.Text = "Hesap Seviyesi " + k.HesapSeviyesi;
            barSeviye.Value = k.SeviyeIlerlemesi;
            lblIlerleme.Text = "Sonraki seviyeye " + (100 - k.SeviyeIlerlemesi) + " puan";

            // Renkli istatistik kutucukları
            var kutular = new[]
            {
                Tuple.Create("Toplam Puan", k.ToplamPuan.ToString(), Color.FromArgb(230, 176, 135, 0)),
                Tuple.Create("En Yüksek", k.EnYuksekPuan.ToString(), Color.FromArgb(230, 214, 95, 0)),
                Tuple.Create("Oyun", k.OyunSayisi.ToString(), Color.FromArgb(230, 21, 101, 192)),
                Tuple.Create("Doğru Oranı", "%" + ozet.DogruOrani, Color.FromArgb(230, 27, 140, 62)),
                Tuple.Create("En Uzun Seri", ozet.EnUzunSeri.ToString(), Color.FromArgb(230, 123, 31, 162)),
                Tuple.Create("Bilinen Oyuncu", ozet.BilinenOyuncu.ToString(), Color.FromArgb(230, 0, 131, 143))
            };
            for (int i = 0; i < kutular.Length; i++)
            {
                var kutu = new KartPanel { Bounds = new Rectangle(20 + i * 152, 170, 140, 114), Dolgu = kutular[i].Item3, Kenar = Color.FromArgb(120, 255, 255, 255) };
                kutu.Controls.Add(Etiket(kutular[i].Item2, 24F, FontStyle.Bold, Color.White, new Rectangle(0, 14, 140, 52), ContentAlignment.MiddleCenter));
                kutu.Controls.Add(Etiket(kutular[i].Item1, 10F, FontStyle.Bold, Color.FromArgb(235, 255, 255, 255), new Rectangle(0, 68, 140, 26), ContentAlignment.MiddleCenter));
                Controls.Add(kutu);
                kutu.BringToFront();
            }

            // Son oyunlar
            foreach (DataRow r in Veritabani.SonOyunlar(k.Id, 15).Rows)
            {
                DateTime t;
                string tarih = DateTime.TryParse(r["Tarih"].ToString(), out t) ? t.ToString("dd.MM.yyyy HH:mm") : r["Tarih"].ToString();
                var oge = new ListViewItem(new[]
                {
                    tarih, r["Mod"].ToString(), r["Puan"].ToString(), r["UlasilanSeviye"].ToString(),
                    r["DogruSayisi"] + " / " + r["YanlisSayisi"], r["EnUzunSeri"].ToString()
                });
                lstSon.Items.Add(oge);
            }
            if (lstSon.Items.Count == 0) lstSon.Items.Add(new ListViewItem(new[] { "Henüz oyun yok", "", "", "", "", "" }));
            lstSon.Columns[5].Width = -2; // son sütun kalan genişliği doldursun

            // Bildiği ülkeler: bayrak + sayı
            DataTable ulkeler = Veritabani.UlkeIstatistigi(k.Id);
            if (ulkeler.Rows.Count == 0)
            {
                akisUlkeler.Controls.Add(Etiket("Oyun oynadıkça doğru bildiğin oyuncuların ülkeleri burada bayraklarıyla görünecek.",
                    10F, FontStyle.Regular, Tema.SoluBeyaz, new Rectangle(0, 0, 270, 90)));
            }
            foreach (DataRow r in ulkeler.Rows)
            {
                string ulke = r["Ulke"].ToString();
                var hucre = new Panel { Size = new Size(84, 92), Margin = new Padding(4), BackColor = Tema.Gece };
                var bayrak = new PictureBox
                {
                    Image = SoruDeposu.ResimGetir("Bayraklar", ulke, 72, 54), SizeMode = PictureBoxSizeMode.Zoom,
                    Bounds = new Rectangle(6, 2, 72, 54), BackColor = Tema.Gece
                };
                var ad = new Label
                {
                    Text = ulke + "\n" + r["Adet"] + " oyuncu", Font = new Font("Segoe UI", 8F), ForeColor = Color.White,
                    Bounds = new Rectangle(0, 56, 84, 34), TextAlign = ContentAlignment.TopCenter, BackColor = Tema.Gece
                };
                hucre.Controls.Add(bayrak);
                hucre.Controls.Add(ad);
                akisUlkeler.Controls.Add(hucre);
            }

            Tema.FormuHazirla(this);
            Tema.Buton(btnKapat, Color.FromArgb(70, 80, 75));
        }

        private void AvatarCiz(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(3, 3, pnlAvatar.Width - 7, pnlAvatar.Height - 7);
            using (var firca = new LinearGradientBrush(r, Color.FromArgb(46, 160, 67), Color.FromArgb(21, 101, 192), 45f))
                g.FillEllipse(firca, r);
            using (var kalem = new Pen(Tema.Altin, 4f)) g.DrawEllipse(kalem, r);
            string bas = string.IsNullOrEmpty(kullanici.KullaniciAdi) ? "?" : kullanici.KullaniciAdi.Substring(0, 1).ToUpper(new System.Globalization.CultureInfo("tr-TR"));
            using (var f = new Font("Segoe UI", 34F, FontStyle.Bold))
                TextRenderer.DrawText(g, bas, f, r, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void BaslikCiz(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (var arka = new SolidBrush(Tema.KoyuYesil)) e.Graphics.FillRectangle(arka, e.Bounds);
            TextRenderer.DrawText(e.Graphics, e.Header.Text, new Font("Segoe UI", 9.5F, FontStyle.Bold), e.Bounds, Tema.Altin,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void SatirCiz(object sender, DrawListViewSubItemEventArgs e)
        {
            Color arka = e.ItemIndex % 2 == 0 ? Tema.Gece : Color.FromArgb(20, 45, 30);
            using (var f = new SolidBrush(arka)) e.Graphics.FillRectangle(f, e.Bounds);
            Color yazi = e.ColumnIndex == 2 ? Tema.Altin : (e.ColumnIndex == 1 && e.SubItem.Text == "Grid" ? Color.FromArgb(200, 160, 255) : Color.White);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, lstSon.Font, e.Bounds, yazi,
                (e.ColumnIndex == 0 ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter) | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
