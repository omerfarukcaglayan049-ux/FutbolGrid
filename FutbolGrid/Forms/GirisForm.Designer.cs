namespace FutbolGrid
{
    partial class GirisForm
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
            this.kart = new FutbolGrid.KartPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.chkSifreGoster = new System.Windows.Forms.CheckBox();
            this.btnGiris = new FutbolGrid.YuvarlakButon();
            this.lnkKayit = new System.Windows.Forms.LinkLabel();
            this.chkBeniHatirla = new System.Windows.Forms.CheckBox();
            this.lnkUnuttum = new System.Windows.Forms.LinkLabel();
            this.kart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            //
            // kart
            //
            this.kart.Controls.Add(this.picLogo);
            this.kart.Controls.Add(this.lblBaslik);
            this.kart.Controls.Add(this.lblAltBaslik);
            this.kart.Controls.Add(this.lblKullaniciAdi);
            this.kart.Controls.Add(this.txtKullaniciAdi);
            this.kart.Controls.Add(this.lblSifre);
            this.kart.Controls.Add(this.txtSifre);
            this.kart.Controls.Add(this.chkSifreGoster);
            this.kart.Controls.Add(this.btnGiris);
            this.kart.Controls.Add(this.lnkKayit);
            this.kart.Controls.Add(this.chkBeniHatirla);
            this.kart.Controls.Add(this.lnkUnuttum);
            this.kart.Location = new System.Drawing.Point(275, 25);
            this.kart.Name = "kart";
            this.kart.Size = new System.Drawing.Size(340, 510);
            this.kart.TabIndex = 0;
            //
            // picLogo
            //
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(115, 18);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(110, 110);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            //
            // lblBaslik
            //
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblBaslik.Location = new System.Drawing.Point(0, 132);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(340, 44);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "FutbolGrid";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblAltBaslik
            //
            this.lblAltBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(210)))));
            this.lblAltBaslik.Location = new System.Drawing.Point(0, 176);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(340, 22);
            this.lblAltBaslik.TabIndex = 2;
            this.lblAltBaslik.Text = "Ülke + Kulüp = Futbolcu";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblKullaniciAdi
            //
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.BackColor = System.Drawing.Color.Transparent;
            this.lblKullaniciAdi.ForeColor = System.Drawing.Color.White;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(38, 214);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Size = new System.Drawing.Size(80, 19);
            this.lblKullaniciAdi.TabIndex = 3;
            this.lblKullaniciAdi.Text = "Kullanıcı Adı";
            //
            // txtKullaniciAdi
            //
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtKullaniciAdi.Location = new System.Drawing.Point(40, 237);
            this.txtKullaniciAdi.MaxLength = 30;
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(260, 29);
            this.txtKullaniciAdi.TabIndex = 0;
            //
            // lblSifre
            //
            this.lblSifre.AutoSize = true;
            this.lblSifre.BackColor = System.Drawing.Color.Transparent;
            this.lblSifre.ForeColor = System.Drawing.Color.White;
            this.lblSifre.Location = new System.Drawing.Point(38, 278);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(36, 19);
            this.lblSifre.TabIndex = 5;
            this.lblSifre.Text = "Şifre";
            //
            // txtSifre
            //
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSifre.Location = new System.Drawing.Point(40, 301);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(260, 29);
            this.txtSifre.TabIndex = 1;
            this.txtSifre.UseSystemPasswordChar = true;
            //
            // chkSifreGoster
            //
            this.chkSifreGoster.AutoSize = true;
            this.chkSifreGoster.BackColor = System.Drawing.Color.Transparent;
            this.chkSifreGoster.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(210)))));
            this.chkSifreGoster.Location = new System.Drawing.Point(40, 338);
            this.chkSifreGoster.Name = "chkSifreGoster";
            this.chkSifreGoster.Size = new System.Drawing.Size(105, 23);
            this.chkSifreGoster.TabIndex = 2;
            this.chkSifreGoster.Text = "Şifreyi göster";
            this.chkSifreGoster.UseVisualStyleBackColor = false;
            this.chkSifreGoster.CheckedChanged += new System.EventHandler(this.chkSifreGoster_CheckedChanged);
            //
            // btnGiris
            //
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGiris.Location = new System.Drawing.Point(40, 376);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(260, 46);
            this.btnGiris.TabIndex = 3;
            this.btnGiris.Text = "GİRİŞ YAP";
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            //
            // lnkKayit
            //
            this.lnkKayit.ActiveLinkColor = System.Drawing.Color.White;
            this.lnkKayit.BackColor = System.Drawing.Color.Transparent;
            this.lnkKayit.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lnkKayit.Location = new System.Drawing.Point(0, 440);
            this.lnkKayit.Name = "lnkKayit";
            this.lnkKayit.Size = new System.Drawing.Size(340, 24);
            this.lnkKayit.TabIndex = 4;
            this.lnkKayit.TabStop = true;
            this.lnkKayit.Text = "Hesabın yok mu? Kayıt ol";
            this.lnkKayit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkKayit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkKayit_LinkClicked);
            //
            // chkBeniHatirla
            //
            this.chkBeniHatirla.AutoSize = true;
            this.chkBeniHatirla.BackColor = System.Drawing.Color.Transparent;
            this.chkBeniHatirla.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(210)))));
            this.chkBeniHatirla.Location = new System.Drawing.Point(180, 338);
            this.chkBeniHatirla.Name = "chkBeniHatirla";
            this.chkBeniHatirla.TabIndex = 5;
            this.chkBeniHatirla.Text = "Beni hatırla";
            this.chkBeniHatirla.UseVisualStyleBackColor = false;
            //
            // lnkUnuttum
            //
            this.lnkUnuttum.ActiveLinkColor = System.Drawing.Color.White;
            this.lnkUnuttum.BackColor = System.Drawing.Color.Transparent;
            this.lnkUnuttum.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(210)))));
            this.lnkUnuttum.Location = new System.Drawing.Point(0, 470);
            this.lnkUnuttum.Name = "lnkUnuttum";
            this.lnkUnuttum.Size = new System.Drawing.Size(340, 24);
            this.lnkUnuttum.TabIndex = 6;
            this.lnkUnuttum.TabStop = true;
            this.lnkUnuttum.Text = "Parolamı unuttum";
            this.lnkUnuttum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkUnuttum.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkUnuttum_LinkClicked);
            //
            // GirisForm
            //
            this.AcceptButton = this.btnGiris;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(890, 560);
            this.Controls.Add(this.kart);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GirisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FutbolGrid - Giriş";
            this.Load += new System.EventHandler(this.GirisForm_Load);
            this.kart.ResumeLayout(false);
            this.kart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private FutbolGrid.KartPanel kart;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.CheckBox chkSifreGoster;
        private FutbolGrid.YuvarlakButon btnGiris;
        private System.Windows.Forms.LinkLabel lnkKayit;
        private System.Windows.Forms.CheckBox chkBeniHatirla;
        private System.Windows.Forms.LinkLabel lnkUnuttum;
    }
}
