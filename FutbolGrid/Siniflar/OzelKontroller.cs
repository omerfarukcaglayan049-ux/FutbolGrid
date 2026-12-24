using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>Kalan süreyi saniye olarak gösteren dairesel sayaç.</summary>
    public class DaireSayac : Control
    {
        private int maksimumMs = 30000;
        private int kalanMs = 30000;

        public DaireSayac()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Size = new Size(170, 125);
        }

        public int MaksimumMs
        {
            get { return maksimumMs; }
            set { maksimumMs = Math.Max(1, value); Invalidate(); }
        }

        public int KalanMs
        {
            get { return kalanMs; }
            set { kalanMs = Math.Max(0, Math.Min(value, maksimumMs)); Invalidate(); }
        }

        public Color Renk
        {
            get
            {
                double oran = (double)kalanMs / maksimumMs;
                return oran > 0.5 ? Animasyon.RenkGecisi(Tema.Altin, Tema.Yesil, (oran - 0.5) * 2)
                                  : Animasyon.RenkGecisi(Tema.Kirmizi, Tema.Altin, oran * 2);
            }
        }

        /// <summary>
        /// Skor tabelası tarzı dijital geri sayım: "00:30" → "00:00".
        /// Son 5 saniyede salise gösterir ve kırmızı yanıp söner; altında azalan bir süre çubuğu vardır.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var kutu = new Rectangle(1, 1, Width - 3, Height - 3);
            Color renk = Renk;
            bool kritik = kalanMs <= 5000 && kalanMs > 0;
            bool yanip = kritik && (kalanMs / 250) % 2 == 0;

            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(kutu, 14))
            {
                using (var zemin = new LinearGradientBrush(kutu, Color.FromArgb(240, 14, 30, 20), Color.FromArgb(240, 4, 12, 8), LinearGradientMode.Vertical))
                    g.FillPath(zemin, yol);
                using (var kenar = new Pen(yanip ? Tema.Kirmizi : Color.FromArgb(150, renk), 2.5f))
                    g.DrawPath(kenar, yol);
            }

            int baslikH = Height / 6;
            using (var kucuk = new Font("Segoe UI", baslikH * 0.62f, FontStyle.Bold, GraphicsUnit.Pixel))
                TextRenderer.DrawText(g, "GERİ SAYIM", kucuk, new Rectangle(0, 6, Width, baslikH), Tema.SoluBeyaz,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            // Dijital ekran
            var ekran = new Rectangle(10, 8 + baslikH, Width - 20, (int)(Height * 0.46));
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(ekran, 8))
            using (var siyah = new SolidBrush(Color.FromArgb(255, 2, 6, 4)))
                g.FillPath(siyah, yol);

            string metin;
            if (kritik)
                metin = (kalanMs / 1000).ToString("00") + "." + ((kalanMs % 1000) / 100);
            else
            {
                int sn = (int)Math.Ceiling(kalanMs / 1000.0);
                metin = (sn / 60).ToString("00") + ":" + (sn % 60).ToString("00");
            }
            Color yazi = kalanMs == 0 ? Tema.Kirmizi : (kritik ? (yanip ? Color.FromArgb(255, 90, 90) : Color.FromArgb(255, 170, 170)) : renk);
            using (var dijital = new Font("Consolas", ekran.Height * 0.78f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                // hafif parlama
                var golge = ekran; golge.Offset(0, 1);
                TextRenderer.DrawText(g, metin, dijital, golge, Color.FromArgb(60, yazi),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, metin, dijital, ekran, yazi,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            // Azalan süre çubuğu
            var bar = new Rectangle(12, ekran.Bottom + 10, Width - 24, Math.Max(8, Height / 13));
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(bar, bar.Height / 2))
            using (var iz = new SolidBrush(Color.FromArgb(60, 255, 255, 255)))
                g.FillPath(iz, yol);
            int dolu = (int)(bar.Width * (double)kalanMs / maksimumMs);
            if (dolu > bar.Height)
            {
                var d = new Rectangle(bar.X, bar.Y, dolu, bar.Height);
                using (GraphicsPath yol = Tema.YuvarlakDikdortgen(d, bar.Height / 2))
                using (var f = new SolidBrush(renk))
                    g.FillPath(f, yol);
            }
        }
    }

    /// <summary>
    /// Bir metin kutusuna futbolcu önerisi listesi bağlar (yazdıkça açılır, ok tuşları/Enter/tıklama ile seçilir).
    /// </summary>
    public class OneriKutusu
    {
        private readonly TextBox metin;
        private readonly ListBox liste;
        private readonly List<string> havuz;
        private bool seciliyor;
        private int uzerinde = -1;

        /// <summary>Enter'a basıldığında ya da öneri seçildiğinde tetiklenir.</summary>
        public event Action Gonder;

        public OneriKutusu(TextBox metinKutusu, ListBox listeKutusu, List<string> oyuncuHavuzu)
        {
            metin = metinKutusu;
            liste = listeKutusu;
            havuz = oyuncuHavuzu;

            liste.DrawMode = DrawMode.OwnerDrawFixed;
            liste.ItemHeight = 28;
            liste.IntegralHeight = false;
            liste.BackColor = Tema.Gece;
            liste.ForeColor = Color.White;
            liste.BorderStyle = BorderStyle.FixedSingle;
            liste.Font = new Font("Segoe UI", 12F);
            liste.Cursor = Cursors.Hand;
            liste.Visible = false;
            liste.TabStop = false;

            metin.TextChanged += MetinDegisti;
            metin.PreviewKeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter || e.KeyCode == Keys.Escape)
                    e.IsInputKey = true;
            };
            metin.KeyDown += TusBasildi;
            liste.DrawItem += Ciz;
            liste.MouseMove += (s, e) =>
            {
                int i = liste.IndexFromPoint(e.Location);
                if (i != uzerinde) { uzerinde = i; liste.Invalidate(); }
            };
            liste.MouseClick += (s, e) => Sec(liste.IndexFromPoint(e.Location));
        }

        public void Gizle()
        {
            uzerinde = -1;
            liste.Visible = false;
            liste.Items.Clear();
        }

        private void MetinDegisti(object sender, EventArgs e)
        {
            if (seciliyor) return;
            List<string> oneriler = SoruDeposu.Oneriler(havuz, metin.Text, 8);
            if (oneriler.Count == 0) { Gizle(); return; }
            liste.BeginUpdate();
            liste.Items.Clear();
            foreach (string o in oneriler) liste.Items.Add(o);
            liste.EndUpdate();
            liste.Height = oneriler.Count * liste.ItemHeight + 4;
            liste.Visible = true;
            liste.BringToFront();
        }

        private void TusBasildi(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && liste.Visible)
            {
                liste.SelectedIndex = Math.Min(liste.SelectedIndex + 1, liste.Items.Count - 1);
                e.Handled = e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Up && liste.Visible)
            {
                liste.SelectedIndex = Math.Max(liste.SelectedIndex - 1, 0);
                e.Handled = e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                Gizle();
                e.Handled = e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.Handled = e.SuppressKeyPress = true;
                if (liste.Visible && liste.SelectedIndex >= 0) Sec(liste.SelectedIndex);
                else { Gizle(); if (Gonder != null) Gonder(); }
            }
        }

        private void Sec(int i)
        {
            if (i < 0 || i >= liste.Items.Count) return;
            seciliyor = true;
            metin.Text = liste.Items[i].ToString();
            metin.SelectionStart = metin.Text.Length;
            seciliyor = false;
            Gizle();
            if (Gonder != null) Gonder();
        }

        private void Ciz(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool secili = (e.State & DrawItemState.Selected) != 0 || e.Index == uzerinde;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var arka = new SolidBrush(Tema.Gece)) g.FillRectangle(arka, e.Bounds);
            if (secili)
            {
                var r = new Rectangle(e.Bounds.X + 3, e.Bounds.Y + 2, e.Bounds.Width - 7, e.Bounds.Height - 4);
                using (var yol = Tema.YuvarlakDikdortgen(r, 8))
                using (var firca = new SolidBrush(Tema.KoyuYesil))
                    g.FillPath(firca, yol);
            }
            var yazi = new Rectangle(e.Bounds.X + 14, e.Bounds.Y, e.Bounds.Width - 20, e.Bounds.Height);
            TextRenderer.DrawText(g, "⚽  " + liste.Items[e.Index], liste.Font, yazi, secili ? Tema.Altin : Color.White,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Grid modundaki bir hücre: boş, seçili, doğru (oyuncu adı) veya açıklanmış durumda olabilir.</summary>
    public class GridHucre : Control
    {
        public enum Durumlar { Bos, Dogru, Acik }

        private Durumlar durum = Durumlar.Bos;
        private bool secili, uzerinde;
        private Color vurgu = Color.Empty;

        public int Satir { get; set; }
        public int Sutun { get; set; }
        public string Oyuncu { get; private set; }
        public int SecenekSayisi { get; set; }

        public GridHucre()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        public Durumlar Durum
        {
            get { return durum; }
        }

        public bool Secili
        {
            get { return secili; }
            set { secili = value; Invalidate(); }
        }

        public void DogruYap(string oyuncu)
        {
            durum = Durumlar.Dogru;
            Oyuncu = oyuncu;
            Cursor = Cursors.Default;
            Invalidate();
        }

        public void Acikla(string oyuncu)
        {
            if (durum == Durumlar.Dogru) return;
            durum = Durumlar.Acik;
            Oyuncu = oyuncu;
            Cursor = Cursors.Default;
            Invalidate();
        }

        /// <summary>Hücreyi kısa süre renkle parlatır (yanlış cevapta kırmızı).</summary>
        public void Parlat(Color renk)
        {
            Animasyon.Baslat(700, t =>
            {
                double p = t < 0.25 ? t / 0.25 : 1 - (t - 0.25) / 0.75;
                vurgu = Color.FromArgb((int)(200 * p), renk);
                Invalidate();
            }, () => { vurgu = Color.Empty; Invalidate(); });
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); uzerinde = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); uzerinde = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var alan = new Rectangle(2, 2, Width - 5, Height - 5);

            Color ust, alt;
            if (durum == Durumlar.Dogru) { ust = Color.FromArgb(60, 190, 95); alt = Color.FromArgb(25, 120, 55); }
            else if (durum == Durumlar.Acik) { ust = Color.FromArgb(90, 100, 110); alt = Color.FromArgb(55, 62, 70); }
            else if (secili) { ust = Color.FromArgb(60, 70, 20); alt = Color.FromArgb(35, 45, 12); }
            else { ust = Color.FromArgb(uzerinde ? 45 : 28, uzerinde ? 80 : 60, uzerinde ? 58 : 40); alt = Color.FromArgb(14, 33, 22); }

            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, 14))
            {
                using (var firca = new LinearGradientBrush(alan, ust, alt, LinearGradientMode.Vertical))
                    g.FillPath(firca, yol);
                if (vurgu != Color.Empty)
                    using (var v = new SolidBrush(vurgu)) g.FillPath(v, yol);
                Color kenar = secili ? Tema.Altin : (durum == Durumlar.Dogru ? Color.FromArgb(150, 255, 255, 255) : Color.FromArgb(90, 255, 255, 255));
                using (var kalem = new Pen(kenar, secili ? 3f : 1.5f)) g.DrawPath(kalem, yol);
            }

            if (durum == Durumlar.Bos)
            {
                using (var f = new Font("Segoe UI", 26F, FontStyle.Bold))
                    TextRenderer.DrawText(g, "?", f, alan, secili ? Tema.Altin : Color.FromArgb(120, 255, 255, 255),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                using (var f = new Font("Segoe UI", 8F))
                    TextRenderer.DrawText(g, SecenekSayisi + " olası cevap", f, new Rectangle(alan.X, alan.Bottom - 24, alan.Width, 18),
                        Tema.SoluBeyaz, TextFormatFlags.HorizontalCenter);
            }
            else
            {
                using (var f = new Font("Segoe UI", 11.5F, FontStyle.Bold))
                    TextRenderer.DrawText(g, Oyuncu, f, Rectangle.Inflate(alan, -8, -4), Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                if (durum == Durumlar.Dogru)
                    using (var f = new Font("Segoe UI", 8F, FontStyle.Bold))
                        TextRenderer.DrawText(g, "✔", f, new Rectangle(alan.Right - 26, alan.Y + 6, 20, 18), Tema.Altin, TextFormatFlags.HorizontalCenter);
            }
        }
    }
}
