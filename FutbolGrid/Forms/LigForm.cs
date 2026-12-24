using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>
    /// Haftalık Süper Lig ekranı: takım seçimi (her takım haftada tek kullanıcıya), puan durumu ve geçmiş şampiyonlar.
    /// </summary>
    public class LigForm : Form
    {
        private readonly Kullanici kullanici;
        private readonly string hafta = Lig.BuHafta;
        private string benimTakim;

        private KartPanel kartBaslik, kartTakimlar, kartTablo;
        private Label lblHafta, lblBenim, lblBilgi, lblSampiyonlar;
        private ListView lstTablo;
        private readonly List<LigKutusu> kutular = new List<LigKutusu>();
        private YuvarlakButon btnKapat;
        private Timer saat;

        public LigForm(Kullanici oyuncu)
        {
            kullanici = oyuncu;
            ArayuzuOlustur();
            Load += (s, e) => { Tema.FormuHazirla(this); Yenile(); };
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
            Text = "FutbolGrid - Haftalık Süper Lig";
            ClientSize = new Size(960, 650);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10F);
            BackColor = Tema.KoyuYesil;

            // Başlık
            kartBaslik = new KartPanel { Bounds = new Rectangle(20, 16, 920, 112) };
            kartBaslik.Controls.Add(Etiket("🏆  HAFTALIK SÜPER LİG", 21F, FontStyle.Bold, Tema.Altin, new Rectangle(20, 10, 560, 42)));
            lblHafta = Etiket("", 10F, FontStyle.Bold, Color.White, new Rectangle(24, 54, 560, 24));
            lblBilgi = Etiket("Takımını seç, oyunlarda bildiğin her soru takımına puan kazandırsın. Pazar gecesi en çok puanı toplayan şampiyon olur: +2 seviye ödülü!",
                9F, FontStyle.Regular, Tema.SoluBeyaz, new Rectangle(24, 78, 880, 24));
            lblBenim = Etiket("", 12F, FontStyle.Bold, Color.White, new Rectangle(590, 10, 314, 64), ContentAlignment.MiddleRight);
            kartBaslik.Controls.AddRange(new Control[] { lblHafta, lblBilgi, lblBenim });

            // Takım kutuları (6 x 3)
            kartTakimlar = new KartPanel { Bounds = new Rectangle(20, 142, 610, 440) };
            kartTakimlar.Controls.Add(Etiket("Takımlar  ·  boş olanlardan birini seç", 12F, FontStyle.Bold, Tema.Altin, new Rectangle(16, 8, 420, 28)));
            for (int i = 0; i < Lig.Takimlar.Length; i++)
            {
                var kutu = new LigKutusu(Lig.Takimlar[i])
                {
                    Bounds = new Rectangle(14 + (i % 6) * 97, 42 + (i / 6) * 130, 92, 124)
                };
                kutu.Click += KutuTiklandi;
                kutular.Add(kutu);
                kartTakimlar.Controls.Add(kutu);
            }

            // Puan durumu
            kartTablo = new KartPanel { Bounds = new Rectangle(645, 142, 295, 440) };
            kartTablo.Controls.Add(Etiket("Puan Durumu", 12F, FontStyle.Bold, Tema.Altin, new Rectangle(14, 8, 260, 28)));
            lstTablo = new ListView
            {
                Bounds = new Rectangle(12, 42, 271, 250), View = View.Details, FullRowSelect = true,
                HeaderStyle = ColumnHeaderStyle.Nonclickable, BackColor = Tema.Gece, ForeColor = Color.White,
                BorderStyle = BorderStyle.None, OwnerDraw = true, Font = new Font("Segoe UI", 9.5F)
            };
            lstTablo.Columns.Add("#", 30, HorizontalAlignment.Center);
            lstTablo.Columns.Add("Takım", 112);
            lstTablo.Columns.Add("Oyuncu", 73);
            lstTablo.Columns.Add("Puan", 52, HorizontalAlignment.Center);
            lstTablo.DrawColumnHeader += (s, e) =>
            {
                using (var b = new SolidBrush(Color.FromArgb(10, 60, 30))) e.Graphics.FillRectangle(b, e.Bounds);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, new Font("Segoe UI", 9F, FontStyle.Bold), e.Bounds, Tema.Altin,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            lstTablo.DrawItem += (s, e) => { };
            lstTablo.DrawSubItem += TabloSatirCiz;
            kartTablo.Controls.Add(lstTablo);
            kartTablo.Controls.Add(Etiket("Son Şampiyonlar", 11F, FontStyle.Bold, Tema.Altin, new Rectangle(14, 300, 260, 24)));
            lblSampiyonlar = Etiket("", 9F, FontStyle.Regular, Tema.SoluBeyaz, new Rectangle(14, 326, 270, 104), ContentAlignment.TopLeft);
            kartTablo.Controls.Add(lblSampiyonlar);

            btnKapat = new YuvarlakButon { Text = "Kapat", Bounds = new Rectangle(800, 596, 140, 42), Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) };
            Tema.Buton(btnKapat, Color.FromArgb(90, 60, 60));
            btnKapat.DialogResult = DialogResult.Cancel; // modal pencerede doğrudan kapatır
            btnKapat.Click += (s, e) => { if (!Modal) Close(); };
            CancelButton = btnKapat;

            Controls.AddRange(new Control[] { kartBaslik, kartTakimlar, kartTablo, btnKapat });

            // Kalan süreyi her dakika güncelle
            saat = new Timer { Interval = 30000 };
            saat.Tick += (s, e) => lblHafta.Text = "Hafta: " + Lig.HaftaAraligi(hafta) + "   ·   Şampiyon belli olmasına: " + Lig.KalanSureMetni();
            saat.Start();
            FormClosed += (s, e) => saat.Dispose();
        }

        private void Yenile()
        {
            benimTakim = Veritabani.LigTakimiGetir(kullanici.Id, hafta);
            DataTable tablo = Veritabani.LigTablosu(hafta);
            lblHafta.Text = "Hafta: " + Lig.HaftaAraligi(hafta) + "   ·   Şampiyon belli olmasına: " + Lig.KalanSureMetni();

            var sahipler = new Dictionary<string, DataRow>();
            foreach (DataRow r in tablo.Rows) sahipler[r["Takim"].ToString()] = r;

            foreach (LigKutusu k in kutular)
            {
                DataRow r;
                if (sahipler.TryGetValue(k.Takim, out r))
                {
                    k.Sahip = r["KullaniciAdi"].ToString();
                    k.Puan = Convert.ToInt32(r["Puan"]);
                    k.Benim = Convert.ToInt32(r["KullaniciId"]) == kullanici.Id;
                }
                else { k.Sahip = null; k.Puan = 0; k.Benim = false; }
                k.Secilebilir = benimTakim == null && k.Sahip == null;
                k.Invalidate();
            }

            int sira = 0, benimSira = 0, benimPuan = 0;
            lstTablo.Items.Clear();
            foreach (DataRow r in tablo.Rows)
            {
                sira++;
                var oge = new ListViewItem(sira.ToString());
                oge.SubItems.Add(r["Takim"].ToString());
                oge.SubItems.Add(r["KullaniciAdi"].ToString());
                oge.SubItems.Add(r["Puan"].ToString());
                if (Convert.ToInt32(r["KullaniciId"]) == kullanici.Id) { oge.Tag = "ben"; benimSira = sira; benimPuan = Convert.ToInt32(r["Puan"]); }
                lstTablo.Items.Add(oge);
            }

            if (benimTakim == null)
            {
                lblBenim.Text = "Bu hafta henüz takım seçmedin!\nAşağıdan boş bir takıma tıkla.";
                lblBenim.ForeColor = Color.FromArgb(255, 200, 120);
            }
            else
            {
                lblBenim.Text = "Takımın: " + benimTakim + "\n" + benimPuan + " puan  ·  " + benimSira + ". sıra";
                lblBenim.ForeColor = benimSira == 1 ? Tema.Altin : Color.White;
            }

            DataTable sampiyonlar = Veritabani.LigSampiyonlariGetir(4);
            var satirlar = new List<string>();
            foreach (DataRow r in sampiyonlar.Rows)
            {
                string ad = r["KullaniciAdi"] == DBNull.Value ? null : r["KullaniciAdi"].ToString();
                satirlar.Add(Lig.HaftaAraligi(r["Hafta"].ToString()) + ":  " +
                    (ad == null ? "şampiyon çıkmadı" : r["Takim"] + " (" + ad + ", " + r["Puan"] + ")"));
            }
            lblSampiyonlar.Text = satirlar.Count == 0 ? "Henüz tamamlanan hafta yok.\nİlk şampiyon sen ol!" : string.Join("\n", satirlar);
        }

        private void KutuTiklandi(object sender, EventArgs e)
        {
            var kutu = (LigKutusu)sender;
            if (benimTakim != null)
            {
                MessageBox.Show("Bu haftaki takımın " + benimTakim + ". Yeni hafta pazartesi başlar, o zaman yeniden takım seçebilirsin.",
                    "Süper Lig", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (kutu.Sahip != null)
            {
                MessageBox.Show(kutu.Takim + " bu hafta " + kutu.Sahip + " tarafından seçildi. Boş bir takım seç.",
                    "Süper Lig", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show(kutu.Takim + " takımını bu hafta için seçmek istiyor musun?\nHafta bitene kadar değiştiremezsin.",
                    "Takım seç", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (Veritabani.LigTakimSec(kullanici.Id, hafta, kutu.Takim))
            {
                Ses.Cal("seviye");
                Yenile();
            }
            else
            {
                MessageBox.Show("Bu takım az önce başka biri tarafından seçildi.", "Süper Lig", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Yenile();
            }
        }

        private void TabloSatirCiz(object sender, DrawListViewSubItemEventArgs e)
        {
            bool ben = "ben".Equals(e.Item.Tag);
            Color zemin = ben ? Color.FromArgb(70, 60, 15) : (e.ItemIndex % 2 == 0 ? Tema.Gece : Color.FromArgb(20, 44, 30));
            using (var b = new SolidBrush(zemin)) e.Graphics.FillRectangle(b, e.Bounds);
            Color yazi = e.ItemIndex == 0 ? Tema.Altin : Color.White;
            var alan = e.Bounds;
            if (e.ColumnIndex == 1)
            {
                Image logo = SoruDeposu.ResimGetir("Logolar", e.SubItem.Text, 20, 20);
                if (logo != null) e.Graphics.DrawImage(logo, alan.X + 2, alan.Y + (alan.Height - 20) / 2, 20, 20);
                alan = new Rectangle(alan.X + 24, alan.Y, alan.Width - 24, alan.Height);
            }
            var hiza = e.ColumnIndex == 0 || e.ColumnIndex == 3 ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left;
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, new Font("Segoe UI", 9.5F, e.ItemIndex == 0 ? FontStyle.Bold : FontStyle.Regular),
                alan, yazi, hiza | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Lig ekranındaki tek bir takım kutusu: arma, ad, sahibi ve puanı.</summary>
    public class LigKutusu : Control
    {
        public string Takim { get; private set; }
        public string Sahip { get; set; }
        public int Puan { get; set; }
        public bool Benim { get; set; }
        public bool Secilebilir { get; set; }
        private bool uzerinde;
        private readonly Image logo;

        public LigKutusu(string takim)
        {
            Takim = takim;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            logo = SoruDeposu.ResimGetir("Logolar", takim, 64, 64);
        }

        protected override void OnMouseEnter(EventArgs e) { uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { uzerinde = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var alan = new Rectangle(1, 1, Width - 3, Height - 3);
            Color dolgu = Benim ? Color.FromArgb(200, 90, 70, 10)
                        : Sahip != null ? Color.FromArgb(200, 30, 30, 30)
                        : uzerinde && Secilebilir ? Color.FromArgb(220, 30, 110, 55)
                        : Color.FromArgb(190, 14, 45, 26);
            Color kenar = Benim ? Tema.Altin : (uzerinde && Secilebilir ? Color.FromArgb(150, 230, 170) : Color.FromArgb(70, 255, 255, 255));
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, 12))
            {
                using (var b = new SolidBrush(dolgu)) g.FillPath(b, yol);
                using (var p = new Pen(kenar, Benim ? 2.5f : 1.2f)) g.DrawPath(p, yol);
            }

            if (logo != null)
            {
                var hedef = new Rectangle((Width - 60) / 2, 8, 60, 60);
                if (Sahip != null && !Benim)
                {
                    // seçilmiş takım: soluk göster
                    var cm = new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.45f };
                    using (var ia = new System.Drawing.Imaging.ImageAttributes())
                    {
                        ia.SetColorMatrix(cm);
                        g.DrawImage(logo, hedef, 0, 0, logo.Width, logo.Height, GraphicsUnit.Pixel, ia);
                    }
                }
                else g.DrawImage(logo, hedef);
            }

            TextRenderer.DrawText(g, Takim, new Font("Segoe UI", 8.5F, FontStyle.Bold), new Rectangle(2, 70, Width - 4, 18),
                Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            string alt = Sahip == null ? "BOŞ" : Sahip;
            Color altRenk = Sahip == null ? Color.FromArgb(140, 230, 160) : (Benim ? Tema.Altin : Color.FromArgb(200, 200, 200));
            TextRenderer.DrawText(g, alt, new Font("Segoe UI", 8F), new Rectangle(2, 88, Width - 4, 16),
                altRenk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            if (Sahip != null)
                TextRenderer.DrawText(g, Puan + " puan", new Font("Segoe UI", 8F, FontStyle.Bold), new Rectangle(2, 104, Width - 4, 16),
                    Benim ? Tema.Altin : Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
