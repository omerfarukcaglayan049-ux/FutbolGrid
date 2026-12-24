using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>
    /// Basit zamanlayıcı tabanlı animasyonlar: solma, kayma, renk ve sayı geçişleri.
    /// Tüm animasyonlar "ease-out" eğrisiyle yumuşatılır.
    /// </summary>
    public static class Animasyon
    {
        private static readonly HashSet<Timer> aktifZamanlayicilar = new HashSet<Timer>();
        private static readonly HashSet<Form> solanFormlar = new HashSet<Form>();

        /// <summary>Yavaşlayarak biten eğri (0..1 → 0..1).</summary>
        public static double Yumusat(double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return 1 - Math.Pow(1 - t, 3);
        }

        /// <summary>Hafifçe hedefi aşıp geri dönen eğri (açılan pencereler için).</summary>
        public static double Esnek(double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            const double c1 = 1.70158, c3 = c1 + 1;
            return 1 + c3 * Math.Pow(t - 1, 3) + c1 * Math.Pow(t - 1, 2);
        }

        /// <summary>
        /// sureMs boyunca her karede adim(t) çağrılır (t: 0→1, yumuşatılmış). Bitince bitti() çağrılır.
        /// Döndürülen zamanlayıcı durdurulursa animasyon iptal olur.
        /// </summary>
        public static Timer Baslat(int sureMs, Action<double> adim, Action bitti = null, bool esnek = false, int gecikmeMs = 0)
        {
            var saat = new Stopwatch();
            var zamanlayici = new Timer { Interval = 15 };
            aktifZamanlayicilar.Add(zamanlayici);
            zamanlayici.Tick += (s, e) =>
            {
                double gecen = saat.Elapsed.TotalMilliseconds - gecikmeMs;
                if (gecen < 0) return;
                double t = sureMs <= 0 ? 1 : gecen / sureMs;
                try { adim(esnek ? Esnek(t) : Yumusat(t)); }
                catch (ObjectDisposedException) { t = 1; }
                if (t >= 1)
                {
                    zamanlayici.Stop();
                    aktifZamanlayicilar.Remove(zamanlayici);
                    zamanlayici.Dispose();
                    if (bitti != null) bitti();
                }
            };
            saat.Start();
            zamanlayici.Start();
            return zamanlayici;
        }

        public static void Durdur(Timer zamanlayici)
        {
            if (zamanlayici == null) return;
            zamanlayici.Stop();
            aktifZamanlayicilar.Remove(zamanlayici);
        }

        public static Color RenkGecisi(Color a, Color b, double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t), (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }

        /// <summary>Form açılırken belirir, kapanırken solarak kaybolur.</summary>
        public static void FormGecisi(Form form)
        {
            form.Opacity = 0;
            form.Shown += (s, e) => Baslat(260, t => { if (!form.IsDisposed) form.Opacity = t; });

            form.FormClosing += (s, e) =>
            {
                if (e.Cancel || solanFormlar.Contains(form) || !form.Visible) return;
                if (e.CloseReason != CloseReason.UserClosing && e.CloseReason != CloseReason.None) return;

                DialogResult sonuc = form.DialogResult;
                e.Cancel = true;
                solanFormlar.Add(form);
                Baslat(170, t => { if (!form.IsDisposed) form.Opacity = 1 - t; }, () =>
                {
                    if (form.IsDisposed) return;
                    if (form.Modal) form.DialogResult = sonuc == DialogResult.None ? DialogResult.Cancel : sonuc;
                    else form.Close();
                });
            };
            form.FormClosed += (s, e) => solanFormlar.Remove(form);
        }

        /// <summary>Form kapanma animasyonundaysa true (kapanış onayı ikinci kez sorulmasın diye).</summary>
        public static bool Soluyor(Form form)
        {
            return solanFormlar.Contains(form);
        }

        /// <summary>Kontrol, aşağıdan (dy kadar) yukarı kayarak yerine oturur.</summary>
        public static void KayarakGir(Control kontrol, int dy, int gecikmeMs)
        {
            Point hedef = kontrol.Location;
            kontrol.Location = new Point(hedef.X, hedef.Y + dy);
            Baslat(420, t => kontrol.Location = new Point(hedef.X, (int)Math.Round(hedef.Y + dy * (1 - t))),
                null, false, gecikmeMs);
        }
    }

    /// <summary>Yumuşak köşeli, üzerine gelince rengi yavaşça değişen buton.</summary>
    public class YuvarlakButon : Button
    {
        private Color renk = Color.FromArgb(46, 160, 67);
        private Color gorunenRenk = Color.FromArgb(46, 160, 67);
        private int yaricap = 12;
        private bool basili;
        private Timer renkAnimasyonu;

        public YuvarlakButon()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;
        }

        [Category("Görünüm")]
        public Color Renk
        {
            get { return renk; }
            set { renk = value; gorunenRenk = value; Invalidate(); }
        }

        [Category("Görünüm"), DefaultValue(12)]
        public int Yaricap
        {
            get { return yaricap; }
            set { yaricap = Math.Max(2, value); Invalidate(); }
        }

        private void RengeGec(Color hedef)
        {
            Animasyon.Durdur(renkAnimasyonu);
            Color baslangic = gorunenRenk;
            renkAnimasyonu = Animasyon.Baslat(180, t =>
            {
                gorunenRenk = Animasyon.RenkGecisi(baslangic, hedef, t);
                Invalidate();
            });
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            RengeGec(ControlPaint.Light(renk, 0.35f));
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            basili = false;
            RengeGec(renk);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            basili = true;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            basili = false;
            Invalidate();
        }

        // Köşelerin arkasını ebeveyn zincirini (form arka planı + kartlar) sırayla çizerek doldurur.
        // Böylece Windows'ta köşelerde beyaz/gri şerit ve renk kayması oluşmaz.
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            var zincir = new System.Collections.Generic.List<Control>();
            for (Control c = Parent; c != null; c = c.Parent)
            {
                zincir.Insert(0, c);
                if (c is Form) break;
            }
            Graphics g = e.Graphics;
            foreach (Control ata in zincir)
            {
                Point konum = ata.PointToClient(PointToScreen(Point.Empty));
                var durum = g.Save();
                g.TranslateTransform(-konum.X, -konum.Y);
                var alan = new Rectangle(konum, Size);
                using (var pe = new PaintEventArgs(g, alan))
                {
                    InvokePaintBackground(ata, pe);
                    InvokePaint(ata, pe);
                }
                g.Restore(durum);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Color dolgu = Enabled ? (basili ? ControlPaint.Dark(gorunenRenk, 0.08f) : gorunenRenk) : Color.FromArgb(90, 100, 95);
            var alan = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, Math.Min(yaricap, Height / 2 - 1)))
            {
                using (var firca = new LinearGradientBrush(alan, ControlPaint.Light(dolgu, 0.12f), dolgu, LinearGradientMode.Vertical))
                    g.FillPath(firca, yol);
                using (var kalem = new Pen(Color.FromArgb(60, 255, 255, 255)))
                    g.DrawPath(kalem, yol);
            }

            TextRenderer.DrawText(g, Text, Font, alan, Enabled ? ForeColor : Color.Gainsboro,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Saydamlığı ayarlanabilen resim kutusu (bayrak/arma geçişleri için).</summary>
    public class GecisResmi : Control
    {
        private Image resim;
        private float opaklik = 1f;

        public GecisResmi()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image Image
        {
            get { return resim; }
            set { resim = value; Invalidate(); }
        }

        [DefaultValue(1f)]
        public float Opaklik
        {
            get { return opaklik; }
            set { opaklik = Math.Max(0f, Math.Min(1f, value)); Invalidate(); }
        }

        /// <summary>PictureBox ile uyumluluk için; resim her zaman orantılı sığdırılır.</summary>
        [DefaultValue(PictureBoxSizeMode.Zoom)]
        public PictureBoxSizeMode SizeMode { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (resim == null || opaklik <= 0f) return;
            float oran = Math.Min((float)Width / resim.Width, (float)Height / resim.Height);
            int w = (int)(resim.Width * oran), h = (int)(resim.Height * oran);
            var hedef = new Rectangle((Width - w) / 2, (Height - h) / 2, w, h);

            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            if (opaklik >= 1f)
            {
                e.Graphics.DrawImage(resim, hedef);
                return;
            }
            var matris = new ColorMatrix { Matrix33 = opaklik };
            using (var nitelik = new ImageAttributes())
            {
                nitelik.SetColorMatrix(matris);
                e.Graphics.DrawImage(resim, hedef, 0, 0, resim.Width, resim.Height, GraphicsUnit.Pixel, nitelik);
            }
        }
    }

    /// <summary>Yuvarlak uçlu, değeri yumuşakça değişen ilerleme çubuğu.</summary>
    public class CizgiBar : Control
    {
        private int maksimum = 100;
        private int deger;
        private double gorunenDeger;
        private Color renk = Color.FromArgb(46, 160, 67);
        private Color iz = Color.FromArgb(70, 255, 255, 255);
        private Timer animasyon;

        public CizgiBar()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Animasyonlu = true;
        }

        [DefaultValue(100)]
        public int Maximum
        {
            get { return maksimum; }
            set { maksimum = Math.Max(1, value); Invalidate(); }
        }

        [DefaultValue(0)]
        public int Value
        {
            get { return deger; }
            set
            {
                int yeni = Math.Max(0, Math.Min(value, maksimum));
                if (yeni == deger && Math.Abs(gorunenDeger - yeni) < 0.01) return;
                deger = yeni;
                if (!Animasyonlu || !IsHandleCreated)
                {
                    gorunenDeger = deger;
                    Invalidate();
                    return;
                }
                Animasyon.Durdur(animasyon);
                double baslangic = gorunenDeger;
                animasyon = Animasyon.Baslat(350, t => { gorunenDeger = baslangic + (deger - baslangic) * t; Invalidate(); });
            }
        }

        [DefaultValue(true)]
        public bool Animasyonlu { get; set; }

        public Color Renk
        {
            get { return renk; }
            set { renk = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int r = Math.Max(1, Height / 2);
            var izAlani = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(izAlani, r))
            using (var firca = new SolidBrush(iz))
                e.Graphics.FillPath(firca, yol);

            int dolu = (int)((Width - 1) * (gorunenDeger / maksimum));
            if (dolu < Height) return;
            var doluAlan = new Rectangle(0, 0, dolu, Height - 1);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(doluAlan, r))
            using (var firca = new LinearGradientBrush(doluAlan, ControlPaint.Light(renk, 0.25f), renk, LinearGradientMode.Vertical))
                e.Graphics.FillPath(firca, yol);
        }
    }
}
