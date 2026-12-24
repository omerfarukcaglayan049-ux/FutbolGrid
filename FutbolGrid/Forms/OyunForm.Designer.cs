namespace FutbolGrid
{
    partial class OyunForm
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
            this.components = new System.ComponentModel.Container();
            this.kartUst = new FutbolGrid.KartPanel();
            this.picLogoKucuk = new System.Windows.Forms.PictureBox();
            this.lblSeviye = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblSeri = new System.Windows.Forms.Label();
            this.lblCan = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.prgSure = new FutbolGrid.CizgiBar();
            this.kartSoru = new FutbolGrid.KartPanel();
            this.lblSoru = new System.Windows.Forms.Label();
            this.picBayrak = new FutbolGrid.GecisResmi();
            this.lblUlke = new System.Windows.Forms.Label();
            this.lblArti = new System.Windows.Forms.Label();
            this.picLogo = new FutbolGrid.GecisResmi();
            this.lblTakim = new System.Windows.Forms.Label();
            this.kartCevap = new FutbolGrid.KartPanel();
            this.lstOneri = new System.Windows.Forms.ListBox();
            this.txtCevap = new System.Windows.Forms.TextBox();
            this.btnTahmin = new FutbolGrid.YuvarlakButon();
            this.btnPas = new FutbolGrid.YuvarlakButon();
            this.lblMesaj = new System.Windows.Forms.Label();
            this.lblSeviyeIlerleme = new System.Windows.Forms.Label();
            this.prgSeviye = new FutbolGrid.CizgiBar();
            this.lblDogrular = new System.Windows.Forms.Label();
            this.lstDogrular = new System.Windows.Forms.ListBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tmrVurgu = new System.Windows.Forms.Timer(this.components);
            this.kartUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoKucuk)).BeginInit();
            this.kartSoru.SuspendLayout();
            this.kartCevap.SuspendLayout();
            this.SuspendLayout();
            //
            // kartUst
            //
            this.kartUst.Controls.Add(this.picLogoKucuk);
            this.kartUst.Controls.Add(this.lblSeviye);
            this.kartUst.Controls.Add(this.lblPuan);
            this.kartUst.Controls.Add(this.lblSeri);
            this.kartUst.Controls.Add(this.lblCan);
            this.kartUst.Controls.Add(this.lblSure);
            this.kartUst.Controls.Add(this.prgSure);
            this.kartUst.Location = new System.Drawing.Point(20, 14);
            this.kartUst.Name = "kartUst";
            this.kartUst.Size = new System.Drawing.Size(940, 72);
            this.kartUst.TabIndex = 0;
            //
            // picLogoKucuk
            //
            this.picLogoKucuk.BackColor = System.Drawing.Color.Transparent;
            this.picLogoKucuk.Location = new System.Drawing.Point(12, 8);
            this.picLogoKucuk.Name = "picLogoKucuk";
            this.picLogoKucuk.Size = new System.Drawing.Size(56, 56);
            this.picLogoKucuk.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoKucuk.TabIndex = 0;
            this.picLogoKucuk.TabStop = false;
            //
            // lblSeviye
            //
            this.lblSeviye.BackColor = System.Drawing.Color.Transparent;
            this.lblSeviye.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSeviye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblSeviye.Location = new System.Drawing.Point(78, 12);
            this.lblSeviye.Name = "lblSeviye";
            this.lblSeviye.Size = new System.Drawing.Size(210, 28);
            this.lblSeviye.TabIndex = 1;
            this.lblSeviye.Text = "Seviye 1 · Kolay";
            //
            // lblPuan
            //
            this.lblPuan.BackColor = System.Drawing.Color.Transparent;
            this.lblPuan.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPuan.ForeColor = System.Drawing.Color.White;
            this.lblPuan.Location = new System.Drawing.Point(300, 12);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(150, 28);
            this.lblPuan.TabIndex = 2;
            this.lblPuan.Text = "Puan: 0";
            //
            // lblSeri
            //
            this.lblSeri.BackColor = System.Drawing.Color.Transparent;
            this.lblSeri.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSeri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(152)))), ((int)(((byte)(0)))));
            this.lblSeri.Location = new System.Drawing.Point(460, 12);
            this.lblSeri.Name = "lblSeri";
            this.lblSeri.Size = new System.Drawing.Size(130, 28);
            this.lblSeri.TabIndex = 3;
            this.lblSeri.Text = "Seri: 0";
            //
            // lblCan
            //
            this.lblCan.BackColor = System.Drawing.Color.Transparent;
            this.lblCan.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblCan.Location = new System.Drawing.Point(600, 12);
            this.lblCan.Name = "lblCan";
            this.lblCan.Size = new System.Drawing.Size(170, 28);
            this.lblCan.TabIndex = 4;
            this.lblCan.Text = "Can: ♥♥♥";
            //
            // lblSure
            //
            this.lblSure.BackColor = System.Drawing.Color.Transparent;
            this.lblSure.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblSure.ForeColor = System.Drawing.Color.White;
            this.lblSure.Location = new System.Drawing.Point(800, 9);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(124, 32);
            this.lblSure.TabIndex = 5;
            this.lblSure.Text = "30 sn";
            this.lblSure.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // prgSure
            //
            this.prgSure.Location = new System.Drawing.Point(80, 50);
            this.prgSure.Maximum = 30;
            this.prgSure.Name = "prgSure";
            this.prgSure.Size = new System.Drawing.Size(844, 10);
            this.prgSure.TabIndex = 6;
            this.prgSure.Value = 30;
            //
            // kartSoru
            //
            this.kartSoru.Controls.Add(this.lblSoru);
            this.kartSoru.Controls.Add(this.picBayrak);
            this.kartSoru.Controls.Add(this.lblUlke);
            this.kartSoru.Controls.Add(this.lblArti);
            this.kartSoru.Controls.Add(this.picLogo);
            this.kartSoru.Controls.Add(this.lblTakim);
            this.kartSoru.Location = new System.Drawing.Point(20, 98);
            this.kartSoru.Name = "kartSoru";
            this.kartSoru.Size = new System.Drawing.Size(940, 300);
            this.kartSoru.TabIndex = 1;
            //
            // lblSoru
            //
            this.lblSoru.BackColor = System.Drawing.Color.Transparent;
            this.lblSoru.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblSoru.ForeColor = System.Drawing.Color.White;
            this.lblSoru.Location = new System.Drawing.Point(0, 14);
            this.lblSoru.Name = "lblSoru";
            this.lblSoru.Size = new System.Drawing.Size(940, 30);
            this.lblSoru.TabIndex = 0;
            this.lblSoru.Text = "Bu ülkeden olup bu kulüpte oynamış bir futbolcu yaz";
            this.lblSoru.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // picBayrak
            //
            this.picBayrak.BackColor = System.Drawing.Color.Transparent;
            this.picBayrak.Location = new System.Drawing.Point(200, 62);
            this.picBayrak.Name = "picBayrak";
            this.picBayrak.Size = new System.Drawing.Size(210, 180);
            this.picBayrak.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBayrak.TabIndex = 1;
            this.picBayrak.TabStop = false;
            //
            // lblUlke
            //
            this.lblUlke.BackColor = System.Drawing.Color.Transparent;
            this.lblUlke.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUlke.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(210)))));
            this.lblUlke.Location = new System.Drawing.Point(200, 250);
            this.lblUlke.Name = "lblUlke";
            this.lblUlke.Size = new System.Drawing.Size(210, 22);
            this.lblUlke.TabIndex = 2;
            this.lblUlke.Text = "Ülke";
            this.lblUlke.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblArti
            //
            this.lblArti.BackColor = System.Drawing.Color.Transparent;
            this.lblArti.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblArti.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblArti.Location = new System.Drawing.Point(425, 115);
            this.lblArti.Name = "lblArti";
            this.lblArti.Size = new System.Drawing.Size(90, 70);
            this.lblArti.TabIndex = 3;
            this.lblArti.Text = "+";
            this.lblArti.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // picLogo
            //
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(530, 62);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(210, 180);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 4;
            this.picLogo.TabStop = false;
            //
            // lblTakim
            //
            this.lblTakim.BackColor = System.Drawing.Color.Transparent;
            this.lblTakim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTakim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(210)))));
            this.lblTakim.Location = new System.Drawing.Point(530, 250);
            this.lblTakim.Name = "lblTakim";
            this.lblTakim.Size = new System.Drawing.Size(210, 22);
            this.lblTakim.TabIndex = 5;
            this.lblTakim.Text = "Takım";
            this.lblTakim.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // kartCevap
            //
            this.kartCevap.Controls.Add(this.lstOneri);
            this.kartCevap.Controls.Add(this.txtCevap);
            this.kartCevap.Controls.Add(this.btnTahmin);
            this.kartCevap.Controls.Add(this.btnPas);
            this.kartCevap.Controls.Add(this.lblMesaj);
            this.kartCevap.Controls.Add(this.lblSeviyeIlerleme);
            this.kartCevap.Controls.Add(this.prgSeviye);
            this.kartCevap.Controls.Add(this.lblDogrular);
            this.kartCevap.Controls.Add(this.lstDogrular);
            this.kartCevap.Location = new System.Drawing.Point(20, 410);
            this.kartCevap.Name = "kartCevap";
            this.kartCevap.Size = new System.Drawing.Size(940, 256);
            this.kartCevap.TabIndex = 2;
            //
            // lstOneri
            //
            this.lstOneri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(33)))), ((int)(((byte)(22)))));
            this.lstOneri.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstOneri.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstOneri.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstOneri.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lstOneri.ForeColor = System.Drawing.Color.White;
            this.lstOneri.IntegralHeight = false;
            this.lstOneri.ItemHeight = 28;
            this.lstOneri.Location = new System.Drawing.Point(40, 59);
            this.lstOneri.Name = "lstOneri";
            this.lstOneri.Size = new System.Drawing.Size(600, 228);
            this.lstOneri.TabIndex = 9;
            this.lstOneri.TabStop = false;
            this.lstOneri.Visible = false;
            this.lstOneri.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lstOneri_MouseClick);
            this.lstOneri.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstOneri_DrawItem);
            this.lstOneri.MouseMove += new System.Windows.Forms.MouseEventHandler(this.lstOneri_MouseMove);
            //
            // txtCevap
            //
            this.txtCevap.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.txtCevap.Location = new System.Drawing.Point(40, 24);
            this.txtCevap.MaxLength = 60;
            this.txtCevap.Name = "txtCevap";
            this.txtCevap.Size = new System.Drawing.Size(600, 34);
            this.txtCevap.TabIndex = 0;
            this.txtCevap.TextChanged += new System.EventHandler(this.txtCevap_TextChanged);
            this.txtCevap.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCevap_KeyDown);
            this.txtCevap.PreviewKeyDown += new System.Windows.Forms.PreviewKeyDownEventHandler(this.txtCevap_PreviewKeyDown);
            //
            // btnTahmin
            //
            this.btnTahmin.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnTahmin.Location = new System.Drawing.Point(655, 22);
            this.btnTahmin.Name = "btnTahmin";
            this.btnTahmin.Size = new System.Drawing.Size(140, 38);
            this.btnTahmin.TabIndex = 1;
            this.btnTahmin.Text = "Tahmin Et";
            this.btnTahmin.Click += new System.EventHandler(this.btnTahmin_Click);
            //
            // btnPas
            //
            this.btnPas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPas.Location = new System.Drawing.Point(805, 22);
            this.btnPas.Name = "btnPas";
            this.btnPas.Size = new System.Drawing.Size(95, 38);
            this.btnPas.TabIndex = 2;
            this.btnPas.Text = "Pas (-5)";
            this.btnPas.Click += new System.EventHandler(this.btnPas_Click);
            //
            // lblMesaj
            //
            this.lblMesaj.BackColor = System.Drawing.Color.Transparent;
            this.lblMesaj.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMesaj.ForeColor = System.Drawing.Color.White;
            this.lblMesaj.Location = new System.Drawing.Point(40, 70);
            this.lblMesaj.Name = "lblMesaj";
            this.lblMesaj.Size = new System.Drawing.Size(860, 28);
            this.lblMesaj.TabIndex = 3;
            //
            // lblSeviyeIlerleme
            //
            this.lblSeviyeIlerleme.BackColor = System.Drawing.Color.Transparent;
            this.lblSeviyeIlerleme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(210)))));
            this.lblSeviyeIlerleme.Location = new System.Drawing.Point(40, 104);
            this.lblSeviyeIlerleme.Name = "lblSeviyeIlerleme";
            this.lblSeviyeIlerleme.Size = new System.Drawing.Size(860, 20);
            this.lblSeviyeIlerleme.TabIndex = 4;
            this.lblSeviyeIlerleme.Text = "Sonraki seviyeye: 0 / 3 doğru";
            //
            // prgSeviye
            //
            this.prgSeviye.Location = new System.Drawing.Point(40, 128);
            this.prgSeviye.Name = "prgSeviye";
            this.prgSeviye.Size = new System.Drawing.Size(860, 12);
            this.prgSeviye.TabIndex = 5;
            //
            // lblDogrular
            //
            this.lblDogrular.AutoSize = true;
            this.lblDogrular.BackColor = System.Drawing.Color.Transparent;
            this.lblDogrular.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDogrular.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblDogrular.Location = new System.Drawing.Point(38, 150);
            this.lblDogrular.Name = "lblDogrular";
            this.lblDogrular.TabIndex = 6;
            this.lblDogrular.Text = "Bildiğin Oyuncular";
            //
            // lstDogrular
            //
            this.lstDogrular.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(33)))), ((int)(((byte)(22)))));
            this.lstDogrular.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstDogrular.ForeColor = System.Drawing.Color.White;
            this.lstDogrular.IntegralHeight = false;
            this.lstDogrular.ItemHeight = 17;
            this.lstDogrular.Location = new System.Drawing.Point(40, 174);
            this.lstDogrular.Name = "lstDogrular";
            this.lstDogrular.Size = new System.Drawing.Size(860, 64);
            this.lstDogrular.TabIndex = 7;
            this.lstDogrular.TabStop = false;
            //
            // timer1
            //
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // tmrVurgu
            //
            this.tmrVurgu.Interval = 700;
            this.tmrVurgu.Tick += new System.EventHandler(this.tmrVurgu_Tick);
            //
            // OyunForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.ClientSize = new System.Drawing.Size(980, 680);
            this.Controls.Add(this.kartCevap);
            this.Controls.Add(this.kartSoru);
            this.Controls.Add(this.kartUst);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "OyunForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FutbolGrid - Oyun";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OyunForm_FormClosing);
            this.Load += new System.EventHandler(this.OyunForm_Load);
            this.kartUst.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogoKucuk)).EndInit();
            this.kartSoru.ResumeLayout(false);
            this.kartCevap.ResumeLayout(false);
            this.kartCevap.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private FutbolGrid.KartPanel kartUst;
        private System.Windows.Forms.PictureBox picLogoKucuk;
        private System.Windows.Forms.Label lblSeviye;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblSeri;
        private System.Windows.Forms.Label lblCan;
        private System.Windows.Forms.Label lblSure;
        private FutbolGrid.CizgiBar prgSure;
        private FutbolGrid.KartPanel kartSoru;
        private System.Windows.Forms.Label lblSoru;
        private FutbolGrid.GecisResmi picBayrak;
        private System.Windows.Forms.Label lblUlke;
        private System.Windows.Forms.Label lblArti;
        private FutbolGrid.GecisResmi picLogo;
        private System.Windows.Forms.Label lblTakim;
        private FutbolGrid.KartPanel kartCevap;
        private System.Windows.Forms.ListBox lstOneri;
        private System.Windows.Forms.TextBox txtCevap;
        private FutbolGrid.YuvarlakButon btnTahmin;
        private FutbolGrid.YuvarlakButon btnPas;
        private System.Windows.Forms.Label lblMesaj;
        private System.Windows.Forms.Label lblSeviyeIlerleme;
        private FutbolGrid.CizgiBar prgSeviye;
        private System.Windows.Forms.Label lblDogrular;
        private System.Windows.Forms.ListBox lstDogrular;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer tmrVurgu;
    }
}
