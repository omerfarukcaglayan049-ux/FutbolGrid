namespace FutbolGrid
{
    partial class KayitForm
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
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblKullaniciAdi = new System.Windows.Forms.Label();
            this.txtKullaniciAdi = new System.Windows.Forms.TextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifreTekrar = new System.Windows.Forms.Label();
            this.txtSifreTekrar = new System.Windows.Forms.TextBox();
            this.btnKayitOl = new FutbolGrid.YuvarlakButon();
            this.btnIptal = new FutbolGrid.YuvarlakButon();
            this.kart.SuspendLayout();
            this.SuspendLayout();
            //
            // kart
            //
            this.kart.Controls.Add(this.lblBaslik);
            this.kart.Controls.Add(this.lblKullaniciAdi);
            this.kart.Controls.Add(this.txtKullaniciAdi);
            this.kart.Controls.Add(this.lblEposta);
            this.kart.Controls.Add(this.txtEposta);
            this.kart.Controls.Add(this.lblSifre);
            this.kart.Controls.Add(this.txtSifre);
            this.kart.Controls.Add(this.lblSifreTekrar);
            this.kart.Controls.Add(this.txtSifreTekrar);
            this.kart.Controls.Add(this.btnKayitOl);
            this.kart.Controls.Add(this.btnIptal);
            this.kart.Location = new System.Drawing.Point(30, 25);
            this.kart.Name = "kart";
            this.kart.Size = new System.Drawing.Size(380, 410);
            this.kart.TabIndex = 0;
            //
            // lblBaslik
            //
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblBaslik.Location = new System.Drawing.Point(0, 15);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(380, 36);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Yeni Hesap Oluştur";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblKullaniciAdi
            //
            this.lblKullaniciAdi.AutoSize = true;
            this.lblKullaniciAdi.BackColor = System.Drawing.Color.Transparent;
            this.lblKullaniciAdi.ForeColor = System.Drawing.Color.White;
            this.lblKullaniciAdi.Location = new System.Drawing.Point(48, 64);
            this.lblKullaniciAdi.Name = "lblKullaniciAdi";
            this.lblKullaniciAdi.Text = "Kullanıcı Adı *";
            //
            // txtKullaniciAdi
            //
            this.txtKullaniciAdi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKullaniciAdi.Location = new System.Drawing.Point(50, 86);
            this.txtKullaniciAdi.MaxLength = 30;
            this.txtKullaniciAdi.Name = "txtKullaniciAdi";
            this.txtKullaniciAdi.Size = new System.Drawing.Size(280, 27);
            this.txtKullaniciAdi.TabIndex = 0;
            //
            // lblEposta
            //
            this.lblEposta.AutoSize = true;
            this.lblEposta.BackColor = System.Drawing.Color.Transparent;
            this.lblEposta.ForeColor = System.Drawing.Color.White;
            this.lblEposta.Location = new System.Drawing.Point(48, 124);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Text = "E-posta";
            //
            // txtEposta
            //
            this.txtEposta.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEposta.Location = new System.Drawing.Point(50, 146);
            this.txtEposta.MaxLength = 100;
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(280, 27);
            this.txtEposta.TabIndex = 1;
            //
            // lblSifre
            //
            this.lblSifre.AutoSize = true;
            this.lblSifre.BackColor = System.Drawing.Color.Transparent;
            this.lblSifre.ForeColor = System.Drawing.Color.White;
            this.lblSifre.Location = new System.Drawing.Point(48, 184);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Text = "Şifre *";
            //
            // txtSifre
            //
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSifre.Location = new System.Drawing.Point(50, 206);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(280, 27);
            this.txtSifre.TabIndex = 2;
            this.txtSifre.UseSystemPasswordChar = true;
            //
            // lblSifreTekrar
            //
            this.lblSifreTekrar.AutoSize = true;
            this.lblSifreTekrar.BackColor = System.Drawing.Color.Transparent;
            this.lblSifreTekrar.ForeColor = System.Drawing.Color.White;
            this.lblSifreTekrar.Location = new System.Drawing.Point(48, 244);
            this.lblSifreTekrar.Name = "lblSifreTekrar";
            this.lblSifreTekrar.Text = "Şifre (Tekrar) *";
            //
            // txtSifreTekrar
            //
            this.txtSifreTekrar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSifreTekrar.Location = new System.Drawing.Point(50, 266);
            this.txtSifreTekrar.Name = "txtSifreTekrar";
            this.txtSifreTekrar.Size = new System.Drawing.Size(280, 27);
            this.txtSifreTekrar.TabIndex = 3;
            this.txtSifreTekrar.UseSystemPasswordChar = true;
            //
            // btnKayitOl
            //
            this.btnKayitOl.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnKayitOl.Location = new System.Drawing.Point(50, 320);
            this.btnKayitOl.Name = "btnKayitOl";
            this.btnKayitOl.Size = new System.Drawing.Size(135, 42);
            this.btnKayitOl.TabIndex = 4;
            this.btnKayitOl.Text = "Kayıt Ol";
            this.btnKayitOl.Click += new System.EventHandler(this.btnKayitOl_Click);
            //
            // btnIptal
            //
            this.btnIptal.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnIptal.Location = new System.Drawing.Point(195, 320);
            this.btnIptal.Name = "btnIptal";
            this.btnIptal.Size = new System.Drawing.Size(135, 42);
            this.btnIptal.TabIndex = 5;
            this.btnIptal.Text = "İptal";
            this.btnIptal.Click += new System.EventHandler(this.btnIptal_Click);
            //
            // KayitForm
            //
            this.AcceptButton = this.btnKayitOl;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.CancelButton = this.btnIptal;
            this.ClientSize = new System.Drawing.Size(440, 460);
            this.Controls.Add(this.kart);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "KayitForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FutbolGrid - Kayıt Ol";
            this.Load += new System.EventHandler(this.KayitForm_Load);
            this.kart.ResumeLayout(false);
            this.kart.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private FutbolGrid.KartPanel kart;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblKullaniciAdi;
        private System.Windows.Forms.TextBox txtKullaniciAdi;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblSifreTekrar;
        private System.Windows.Forms.TextBox txtSifreTekrar;
        private FutbolGrid.YuvarlakButon btnKayitOl;
        private FutbolGrid.YuvarlakButon btnIptal;
    }
}
