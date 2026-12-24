using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>Uygulamanın renkleri, arka planı, logosu ve ortak stil işlemleri.</summary>
    public static class Tema
    {
        public static readonly Color Altin = Color.FromArgb(245, 197, 24);
        public static readonly Color Yesil = Color.FromArgb(46, 160, 67);
        public static readonly Color KoyuYesil = Color.FromArgb(22, 101, 52);
        public static readonly Color Kirmizi = Color.FromArgb(220, 53, 69);
        public static readonly Color Turuncu = Color.FromArgb(255, 152, 0);
        public static readonly Color KartRengi = Color.FromArgb(205, 9, 26, 16);
        public static readonly Color Gece = Color.FromArgb(14, 33, 22);
        public static readonly Color SoluBeyaz = Color.FromArgb(200, 230, 210);

        private static Image saha, logo;
        private static Icon ikon;

        private static string Yol(string dosya)
        {
            return Path.Combine(Application.StartupPath, "Images", dosya);
        }

        private static Image ResimYukle(string dosya)
        {
            string yol = Yol(dosya);
            if (!File.Exists(yol)) return null;
            using (var akis = new MemoryStream(File.ReadAllBytes(yol)))
                return new Bitmap(Image.FromStream(akis));
        }

        public static Image Saha
        {
            get { return saha ?? (saha = ResimYukle("saha.png")); }
        }

        public static Image Logo
        {
            get { return logo ?? (logo = ResimYukle("logo.png")); }
        }

        public static Icon Ikon
        {
            get
            {
                if (ikon == null && File.Exists(Yol("app.ico")))
                {
                    try { ikon = new Icon(Yol("app.ico")); }
                    catch (Exception) { ikon = null; } // ikon okunamazsa varsayılan ikon kalır
                }
                return ikon;
            }
        }

        /// <summary>Forma saha arka planını, ikonu ve titremesiz çizimi uygular.</summary>
        public static void FormuHazirla(Form form)
        {
            if (Saha != null)
            {
                form.BackgroundImage = Saha;
                form.BackgroundImageLayout = ImageLayout.Stretch;
            }
            else
            {
                form.BackColor = KoyuYesil;
            }
            if (Ikon != null) form.Icon = Ikon;

            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(form, true, null);

            // Geçişler: form solarak açılır/kapanır, kartlar sırayla aşağıdan kayarak gelir
            Animasyon.FormGecisi(form);
            int sira = 0;
            foreach (Control c in form.Controls)
            {
                if (c is KartPanel) Animasyon.KayarakGir(c, 28, 60 + sira++ * 90);
            }
            MetinKutulariniYuvarla(form);
        }

        /// <summary>Tüm metin kutularını beyaz, yuvarlak köşeli bir çerçevenin içine alır.</summary>
        public static void MetinKutulariniYuvarla(Control kap)
        {
            var kutular = new System.Collections.Generic.List<TextBox>();
            foreach (Control c in kap.Controls)
            {
                var t = c as TextBox;
                if (t != null && !t.Multiline) kutular.Add(t);
                else if (!(c is KartPanel && c.Tag as string == "metin")) MetinKutulariniYuvarla(c);
            }
            foreach (TextBox t in kutular) MetinKutusunuYuvarla(t);
        }

        public static void MetinKutusunuYuvarla(TextBox t)
        {
            Control ebeveyn = t.Parent;
            if (ebeveyn == null) return;
            const int yatay = 10, dikey = 3;
            var cerceve = new KartPanel
            {
                Tag = "metin",
                Dolgu = Color.White,
                Kenar = Color.FromArgb(150, 245, 197, 24),
                Yaricap = 10,
                Bounds = new Rectangle(t.Left - 2, t.Top - dikey, t.Width + 4, t.Height + dikey * 2),
                TabIndex = t.TabIndex,
                Cursor = Cursors.IBeam
            };
            ebeveyn.Controls.Add(cerceve);
            cerceve.BringToFront();
            int z = ebeveyn.Controls.GetChildIndex(t);
            ebeveyn.Controls.SetChildIndex(cerceve, z);
            t.BorderStyle = BorderStyle.None;
            t.BackColor = Color.White;
            cerceve.Controls.Add(t);
            t.Location = new Point(yatay, (cerceve.Height - t.Height) / 2);
            t.Width = cerceve.Width - yatay * 2;
            cerceve.Click += (s, e) => t.Focus();
            t.Enter += (s, e) => cerceve.Kenar = Color.FromArgb(255, 245, 197, 24);
            t.Leave += (s, e) => cerceve.Kenar = Color.FromArgb(150, 245, 197, 24);
        }

        /// <summary>Düz, renkli, yuvarlak hatlı görünümlü buton.</summary>
        public static void Buton(Button b, Color renk)
        {
            var yb = b as YuvarlakButon;
            if (yb != null)
            {
                yb.Renk = renk;
                yb.BackColor = Color.Transparent;
                yb.ForeColor = renk.GetBrightness() > 0.6f ? Color.FromArgb(20, 20, 20) : Color.White;
                return;
            }
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = ControlPaint.Light(renk, 0.25f);
            b.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(renk, 0.1f);
            b.BackColor = renk;
            b.ForeColor = renk.GetBrightness() > 0.6f ? Color.FromArgb(20, 20, 20) : Color.White;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
        }

        /// <summary>Menü çubuğunu koyu temaya çevirir.</summary>
        public static void Menu(MenuStrip menu)
        {
            menu.Renderer = new ToolStripProfessionalRenderer(new KoyuMenuRenkleri());
            menu.BackColor = Gece;
            foreach (ToolStripItem oge in menu.Items) MenuYaziRengi(oge);
        }

        private static void MenuYaziRengi(ToolStripItem oge)
        {
            oge.ForeColor = Color.White;
            var menuOgesi = oge as ToolStripMenuItem;
            if (menuOgesi == null) return;
            foreach (ToolStripItem alt in menuOgesi.DropDownItems) MenuYaziRengi(alt);
        }

        public static GraphicsPath YuvarlakDikdortgen(Rectangle r, int yaricap)
        {
            int d = yaricap * 2;
            var yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }
    }

    /// <summary>Saha arka planı üzerinde duran yarı saydam, yuvarlak köşeli kart.</summary>
    public class KartPanel : Panel
    {
        private Color dolgu = Tema.KartRengi;
        private Color kenar = Color.FromArgb(90, 255, 255, 255);
        private int yaricap = 16;

        public KartPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
        }

        [Category("Görünüm")]
        public Color Dolgu
        {
            get { return dolgu; }
            set { dolgu = value; Invalidate(true); } // saydam alt kontroller de yeni renkle yeniden çizilsin
        }

        [Category("Görünüm")]
        public Color Kenar
        {
            get { return kenar; }
            set { kenar = value; Invalidate(true); }
        }

        [Category("Görünüm"), DefaultValue(16)]
        public int Yaricap
        {
            get { return yaricap; }
            set { yaricap = Math.Max(1, value); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var alan = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath yol = Tema.YuvarlakDikdortgen(alan, yaricap))
            using (var firca = new SolidBrush(dolgu))
            using (var kalem = new Pen(kenar, kenar.A > 200 ? 3f : 1.5f))
            {
                e.Graphics.FillPath(firca, yol);
                e.Graphics.DrawPath(kalem, yol);
            }
        }
    }

    /// <summary>Koyu tema menü renkleri.</summary>
    public class KoyuMenuRenkleri : ProfessionalColorTable
    {
        private static readonly Color Arka = Color.FromArgb(14, 33, 22);
        private static readonly Color Secili = Color.FromArgb(22, 101, 52);
        private static readonly Color Cizgi = Color.FromArgb(60, 90, 70);

        public override Color MenuStripGradientBegin { get { return Arka; } }
        public override Color MenuStripGradientEnd { get { return Arka; } }
        public override Color ToolStripDropDownBackground { get { return Arka; } }
        public override Color ImageMarginGradientBegin { get { return Arka; } }
        public override Color ImageMarginGradientMiddle { get { return Arka; } }
        public override Color ImageMarginGradientEnd { get { return Arka; } }
        public override Color MenuItemSelected { get { return Secili; } }
        public override Color MenuItemSelectedGradientBegin { get { return Secili; } }
        public override Color MenuItemSelectedGradientEnd { get { return Secili; } }
        public override Color MenuItemPressedGradientBegin { get { return Secili; } }
        public override Color MenuItemPressedGradientEnd { get { return Secili; } }
        public override Color MenuItemBorder { get { return Tema.Altin; } }
        public override Color MenuBorder { get { return Cizgi; } }
        public override Color SeparatorDark { get { return Cizgi; } }
        public override Color SeparatorLight { get { return Arka; } }
    }
}
