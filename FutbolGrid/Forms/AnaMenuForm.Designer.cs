namespace FutbolGrid
{
    partial class AnaMenuForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuOyun = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYeniOyun = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAyrac1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuCikisYap = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKapat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuIstatistik = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGrafikler = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDosya = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDisaAktar = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSoruDosyasi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLogAc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuYardim = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNasilOynanir = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHakkinda = new System.Windows.Forms.ToolStripMenuItem();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblUygulama = new System.Windows.Forms.Label();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.pnlProfil = new FutbolGrid.KartPanel();
            this.pnlMenu = new FutbolGrid.KartPanel();
            this.btnNasil = new FutbolGrid.YuvarlakButon();
            this.btnGrid = new FutbolGrid.YuvarlakButon();
            this.btnProfil = new FutbolGrid.YuvarlakButon();
            this.mnuGridModu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuProfil = new System.Windows.Forms.ToolStripMenuItem();
            this.lblOyunSayisi = new System.Windows.Forms.Label();
            this.lblEnYuksek = new System.Windows.Forms.Label();
            this.lblToplamPuan = new System.Windows.Forms.Label();
            this.lblIlerleme = new System.Windows.Forms.Label();
            this.prgSeviye = new FutbolGrid.CizgiBar();
            this.lblHesapSeviyesi = new System.Windows.Forms.Label();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.btnYeniOyun = new FutbolGrid.YuvarlakButon();
            this.btnIstatistik = new FutbolGrid.YuvarlakButon();
            this.btnCikis = new FutbolGrid.YuvarlakButon();
            this.menuStrip1.SuspendLayout();
            this.pnlProfil.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuOyun,
            this.mnuIstatistik,
            this.mnuDosya,
            this.mnuYardim});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(900, 24);
            this.menuStrip1.TabIndex = 0;
            //
            // mnuOyun
            //
            this.mnuOyun.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuYeniOyun,
            this.mnuGridModu,
            this.mnuProfil,
            this.mnuAyrac1,
            this.mnuCikisYap,
            this.mnuKapat});
            this.mnuOyun.Name = "mnuOyun";
            this.mnuOyun.Size = new System.Drawing.Size(47, 20);
            this.mnuOyun.Text = "&Oyun";
            //
            // mnuYeniOyun
            //
            this.mnuYeniOyun.Name = "mnuYeniOyun";
            this.mnuYeniOyun.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.mnuYeniOyun.Size = new System.Drawing.Size(180, 22);
            this.mnuYeniOyun.Text = "Yeni Oyun";
            this.mnuYeniOyun.Click += new System.EventHandler(this.YeniOyunBaslat);
            //
            // mnuGridModu
            //
            this.mnuGridModu.Name = "mnuGridModu";
            this.mnuGridModu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)));
            this.mnuGridModu.Size = new System.Drawing.Size(180, 22);
            this.mnuGridModu.Text = "Grid Modu";
            this.mnuGridModu.Click += new System.EventHandler(this.GridAc);
            //
            // mnuProfil
            //
            this.mnuProfil.Name = "mnuProfil";
            this.mnuProfil.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.mnuProfil.Size = new System.Drawing.Size(180, 22);
            this.mnuProfil.Text = "Profilim";
            this.mnuProfil.Click += new System.EventHandler(this.ProfilAc);
            //
            // mnuAyrac1
            //
            this.mnuAyrac1.Name = "mnuAyrac1";
            this.mnuAyrac1.Size = new System.Drawing.Size(177, 6);
            //
            // mnuCikisYap
            //
            this.mnuCikisYap.Name = "mnuCikisYap";
            this.mnuCikisYap.Size = new System.Drawing.Size(180, 22);
            this.mnuCikisYap.Text = "Oturumu Kapat";
            this.mnuCikisYap.Click += new System.EventHandler(this.CikisYap);
            //
            // mnuKapat
            //
            this.mnuKapat.Name = "mnuKapat";
            this.mnuKapat.Size = new System.Drawing.Size(180, 22);
            this.mnuKapat.Text = "Uygulamayı Kapat";
            this.mnuKapat.Click += new System.EventHandler(this.mnuKapat_Click);
            //
            // mnuIstatistik
            //
            this.mnuIstatistik.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGrafikler});
            this.mnuIstatistik.Name = "mnuIstatistik";
            this.mnuIstatistik.Size = new System.Drawing.Size(67, 20);
            this.mnuIstatistik.Text = "İ&statistik";
            //
            // mnuGrafikler
            //
            this.mnuGrafikler.Name = "mnuGrafikler";
            this.mnuGrafikler.Size = new System.Drawing.Size(230, 22);
            this.mnuGrafikler.Text = "Grafikler ve Liderlik Tablosu";
            this.mnuGrafikler.Click += new System.EventHandler(this.IstatistikleriAc);
            //
            // mnuDosya
            //
            this.mnuDosya.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDisaAktar,
            this.mnuSoruDosyasi,
            this.mnuLogAc});
            this.mnuDosya.Name = "mnuDosya";
            this.mnuDosya.Size = new System.Drawing.Size(51, 20);
            this.mnuDosya.Text = "&Dosya";
            //
            // mnuDisaAktar
            //
            this.mnuDisaAktar.Name = "mnuDisaAktar";
            this.mnuDisaAktar.Size = new System.Drawing.Size(230, 22);
            this.mnuDisaAktar.Text = "Skorlarımı Dışa Aktar...";
            this.mnuDisaAktar.Click += new System.EventHandler(this.mnuDisaAktar_Click);
            //
            // mnuSoruDosyasi
            //
            this.mnuSoruDosyasi.Name = "mnuSoruDosyasi";
            this.mnuSoruDosyasi.Size = new System.Drawing.Size(230, 22);
            this.mnuSoruDosyasi.Text = "Soru Dosyasını Aç";
            this.mnuSoruDosyasi.Click += new System.EventHandler(this.mnuSoruDosyasi_Click);
            //
            // mnuLogAc
            //
            this.mnuLogAc.Name = "mnuLogAc";
            this.mnuLogAc.Size = new System.Drawing.Size(230, 22);
            this.mnuLogAc.Text = "Oyun Günlüğünü Aç";
            this.mnuLogAc.Click += new System.EventHandler(this.mnuLogAc_Click);
            //
            // mnuYardim
            //
            this.mnuYardim.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuNasilOynanir,
            this.mnuHakkinda});
            this.mnuYardim.Name = "mnuYardim";
            this.mnuYardim.Size = new System.Drawing.Size(56, 20);
            this.mnuYardim.Text = "&Yardım";
            //
            // mnuNasilOynanir
            //
            this.mnuNasilOynanir.Name = "mnuNasilOynanir";
            this.mnuNasilOynanir.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.mnuNasilOynanir.Size = new System.Drawing.Size(180, 22);
            this.mnuNasilOynanir.Text = "Nasıl Oynanır?";
            this.mnuNasilOynanir.Click += new System.EventHandler(this.mnuNasilOynanir_Click);
            //
            // mnuHakkinda
            //
            this.mnuHakkinda.Name = "mnuHakkinda";
            this.mnuHakkinda.Size = new System.Drawing.Size(180, 22);
            this.mnuHakkinda.Text = "Hakkında";
            this.mnuHakkinda.Click += new System.EventHandler(this.mnuHakkinda_Click);
            //
            // picLogo
            //
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(30, 42);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(100, 100);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 5;
            this.picLogo.TabStop = false;
            //
            // lblUygulama
            //
            this.lblUygulama.AutoSize = true;
            this.lblUygulama.BackColor = System.Drawing.Color.Transparent;
            this.lblUygulama.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblUygulama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblUygulama.Location = new System.Drawing.Point(138, 52);
            this.lblUygulama.Name = "lblUygulama";
            this.lblUygulama.Text = "FutbolGrid";
            //
            // lblSlogan
            //
            this.lblSlogan.AutoSize = true;
            this.lblSlogan.BackColor = System.Drawing.Color.Transparent;
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSlogan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(210)))));
            this.lblSlogan.Location = new System.Drawing.Point(144, 106);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Text = "Bayrağı gör, armayı gör, futbolcuyu bil!";
            //
            // pnlProfil
            //
            this.pnlProfil.Controls.Add(this.lblOyunSayisi);
            this.pnlProfil.Controls.Add(this.lblEnYuksek);
            this.pnlProfil.Controls.Add(this.lblToplamPuan);
            this.pnlProfil.Controls.Add(this.lblIlerleme);
            this.pnlProfil.Controls.Add(this.prgSeviye);
            this.pnlProfil.Controls.Add(this.lblHesapSeviyesi);
            this.pnlProfil.Controls.Add(this.lblHosgeldin);
            this.pnlProfil.ForeColor = System.Drawing.Color.White;
            this.pnlProfil.Location = new System.Drawing.Point(30, 160);
            this.pnlProfil.Name = "pnlProfil";
            this.pnlProfil.Size = new System.Drawing.Size(410, 320);
            this.pnlProfil.TabIndex = 1;
            //
            // lblHosgeldin
            //
            this.lblHosgeldin.BackColor = System.Drawing.Color.Transparent;
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.Location = new System.Drawing.Point(20, 18);
            this.lblHosgeldin.Name = "lblHosgeldin";
            this.lblHosgeldin.Size = new System.Drawing.Size(375, 34);
            this.lblHosgeldin.TabIndex = 0;
            this.lblHosgeldin.Text = "Hoş geldin!";
            //
            // lblHesapSeviyesi
            //
            this.lblHesapSeviyesi.BackColor = System.Drawing.Color.Transparent;
            this.lblHesapSeviyesi.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHesapSeviyesi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblHesapSeviyesi.Location = new System.Drawing.Point(20, 62);
            this.lblHesapSeviyesi.Name = "lblHesapSeviyesi";
            this.lblHesapSeviyesi.Size = new System.Drawing.Size(375, 28);
            this.lblHesapSeviyesi.TabIndex = 1;
            this.lblHesapSeviyesi.Text = "Hesap Seviyesi: 1";
            //
            // prgSeviye
            //
            this.prgSeviye.Location = new System.Drawing.Point(24, 96);
            this.prgSeviye.Maximum = 100;
            this.prgSeviye.Name = "prgSeviye";
            this.prgSeviye.Size = new System.Drawing.Size(362, 16);
            this.prgSeviye.TabIndex = 2;
            //
            // lblIlerleme
            //
            this.lblIlerleme.BackColor = System.Drawing.Color.Transparent;
            this.lblIlerleme.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIlerleme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(210)))));
            this.lblIlerleme.Location = new System.Drawing.Point(20, 116);
            this.lblIlerleme.Name = "lblIlerleme";
            this.lblIlerleme.Size = new System.Drawing.Size(375, 20);
            this.lblIlerleme.TabIndex = 3;
            this.lblIlerleme.Text = "Sonraki seviyeye: 0 / 100 puan";
            //
            // lblToplamPuan
            //
            this.lblToplamPuan.BackColor = System.Drawing.Color.Transparent;
            this.lblToplamPuan.Location = new System.Drawing.Point(20, 158);
            this.lblToplamPuan.Name = "lblToplamPuan";
            this.lblToplamPuan.Size = new System.Drawing.Size(180, 23);
            this.lblToplamPuan.TabIndex = 4;
            this.lblToplamPuan.Text = "Toplam Puan: 0";
            //
            // lblEnYuksek
            //
            this.lblEnYuksek.BackColor = System.Drawing.Color.Transparent;
            this.lblEnYuksek.Location = new System.Drawing.Point(205, 158);
            this.lblEnYuksek.Name = "lblEnYuksek";
            this.lblEnYuksek.Size = new System.Drawing.Size(190, 23);
            this.lblEnYuksek.TabIndex = 5;
            this.lblEnYuksek.Text = "En Yüksek Oyun: 0";
            //
            // lblOyunSayisi
            //
            this.lblOyunSayisi.BackColor = System.Drawing.Color.Transparent;
            this.lblOyunSayisi.Location = new System.Drawing.Point(20, 192);
            this.lblOyunSayisi.Name = "lblOyunSayisi";
            this.lblOyunSayisi.Size = new System.Drawing.Size(375, 23);
            this.lblOyunSayisi.TabIndex = 6;
            this.lblOyunSayisi.Text = "Oynanan Oyun: 0";
            //
            // pnlMenu
            //
            this.pnlMenu.Controls.Add(this.btnYeniOyun);
            this.pnlMenu.Controls.Add(this.btnIstatistik);
            this.pnlMenu.Controls.Add(this.btnNasil);
            this.pnlMenu.Controls.Add(this.btnCikis);
            this.pnlMenu.Controls.Add(this.btnGrid);
            this.pnlMenu.Controls.Add(this.btnProfil);
            this.pnlMenu.Location = new System.Drawing.Point(460, 160);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(410, 320);
            this.pnlMenu.TabIndex = 2;
            //
            // btnYeniOyun
            //
            this.btnYeniOyun.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnYeniOyun.Location = new System.Drawing.Point(20, 18);
            this.btnYeniOyun.Name = "btnYeniOyun";
            this.btnYeniOyun.Size = new System.Drawing.Size(370, 74);
            this.btnYeniOyun.TabIndex = 0;
            this.btnYeniOyun.Text = "OYNA  ▶";
            this.btnYeniOyun.Click += new System.EventHandler(this.YeniOyunBaslat);
            //
            // btnGrid
            //
            this.btnGrid.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGrid.Location = new System.Drawing.Point(20, 104);
            this.btnGrid.Name = "btnGrid";
            this.btnGrid.Size = new System.Drawing.Size(180, 56);
            this.btnGrid.TabIndex = 4;
            this.btnGrid.Text = "▦  Grid Modu";
            this.btnGrid.Click += new System.EventHandler(this.GridAc);
            //
            // btnProfil
            //
            this.btnProfil.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnProfil.Location = new System.Drawing.Point(210, 104);
            this.btnProfil.Name = "btnProfil";
            this.btnProfil.Size = new System.Drawing.Size(180, 56);
            this.btnProfil.TabIndex = 5;
            this.btnProfil.Text = "☺  Profilim";
            this.btnProfil.Click += new System.EventHandler(this.ProfilAc);
            //
            // btnIstatistik
            //
            this.btnIstatistik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnIstatistik.Location = new System.Drawing.Point(20, 172);
            this.btnIstatistik.Name = "btnIstatistik";
            this.btnIstatistik.Size = new System.Drawing.Size(180, 56);
            this.btnIstatistik.TabIndex = 1;
            this.btnIstatistik.Text = "İstatistikler";
            this.btnIstatistik.Click += new System.EventHandler(this.IstatistikleriAc);
            //
            // btnNasil
            //
            this.btnNasil.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnNasil.Location = new System.Drawing.Point(210, 172);
            this.btnNasil.Name = "btnNasil";
            this.btnNasil.Size = new System.Drawing.Size(180, 56);
            this.btnNasil.TabIndex = 2;
            this.btnNasil.Text = "Nasıl Oynanır?";
            this.btnNasil.Click += new System.EventHandler(this.mnuNasilOynanir_Click);
            //
            // btnCikis
            //
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnCikis.Location = new System.Drawing.Point(20, 242);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(370, 52);
            this.btnCikis.TabIndex = 3;
            this.btnCikis.Text = "Oturumu Kapat";
            this.btnCikis.Click += new System.EventHandler(this.CikisYap);
            //
            // AnaMenuForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(900, 510);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlProfil);
            this.Controls.Add(this.lblSlogan);
            this.Controls.Add(this.lblUygulama);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "AnaMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FutbolGrid - Ana Menü";
            this.Load += new System.EventHandler(this.AnaMenuForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlProfil.ResumeLayout(false);
            this.pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuOyun;
        private System.Windows.Forms.ToolStripMenuItem mnuYeniOyun;
        private System.Windows.Forms.ToolStripSeparator mnuAyrac1;
        private System.Windows.Forms.ToolStripMenuItem mnuCikisYap;
        private System.Windows.Forms.ToolStripMenuItem mnuKapat;
        private System.Windows.Forms.ToolStripMenuItem mnuIstatistik;
        private System.Windows.Forms.ToolStripMenuItem mnuGrafikler;
        private System.Windows.Forms.ToolStripMenuItem mnuDosya;
        private System.Windows.Forms.ToolStripMenuItem mnuDisaAktar;
        private System.Windows.Forms.ToolStripMenuItem mnuSoruDosyasi;
        private System.Windows.Forms.ToolStripMenuItem mnuLogAc;
        private System.Windows.Forms.ToolStripMenuItem mnuYardim;
        private System.Windows.Forms.ToolStripMenuItem mnuNasilOynanir;
        private System.Windows.Forms.ToolStripMenuItem mnuHakkinda;
        private FutbolGrid.KartPanel pnlProfil;
        private FutbolGrid.KartPanel pnlMenu;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblUygulama;
        private System.Windows.Forms.Label lblSlogan;
        private FutbolGrid.YuvarlakButon btnNasil;
        private FutbolGrid.YuvarlakButon btnGrid;
        private FutbolGrid.YuvarlakButon btnProfil;
        private System.Windows.Forms.ToolStripMenuItem mnuGridModu;
        private System.Windows.Forms.ToolStripMenuItem mnuProfil;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Label lblHesapSeviyesi;
        private FutbolGrid.CizgiBar prgSeviye;
        private System.Windows.Forms.Label lblIlerleme;
        private System.Windows.Forms.Label lblToplamPuan;
        private System.Windows.Forms.Label lblEnYuksek;
        private System.Windows.Forms.Label lblOyunSayisi;
        private FutbolGrid.YuvarlakButon btnYeniOyun;
        private FutbolGrid.YuvarlakButon btnIstatistik;
        private FutbolGrid.YuvarlakButon btnCikis;
    }
}
