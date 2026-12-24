namespace FutbolGrid
{
    partial class SonucForm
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
            this.lblNeden = new System.Windows.Forms.Label();
            this.lblPuanBaslik = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblDetay = new System.Windows.Forms.Label();
            this.lblHesap = new System.Windows.Forms.Label();
            this.btnTekrar = new FutbolGrid.YuvarlakButon();
            this.btnMenu = new FutbolGrid.YuvarlakButon();
            this.kart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            //
            // kart
            //
            this.kart.Controls.Add(this.picLogo);
            this.kart.Controls.Add(this.lblBaslik);
            this.kart.Controls.Add(this.lblNeden);
            this.kart.Controls.Add(this.lblPuanBaslik);
            this.kart.Controls.Add(this.lblPuan);
            this.kart.Controls.Add(this.lblDetay);
            this.kart.Controls.Add(this.lblHesap);
            this.kart.Controls.Add(this.btnTekrar);
            this.kart.Controls.Add(this.btnMenu);
            this.kart.Location = new System.Drawing.Point(20, 20);
            this.kart.Name = "kart";
            this.kart.Size = new System.Drawing.Size(400, 470);
            this.kart.TabIndex = 0;
            //
            // picLogo
            //
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(160, 12);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(80, 80);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            //
            // lblBaslik
            //
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Location = new System.Drawing.Point(0, 100);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(400, 38);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "MAÇ SONU";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblNeden
            //
            this.lblNeden.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(230)))), ((int)(((byte)(210)))));
            this.lblNeden.BackColor = System.Drawing.Color.Transparent;
            this.lblNeden.Location = new System.Drawing.Point(0, 140);
            this.lblNeden.Name = "lblNeden";
            this.lblNeden.Size = new System.Drawing.Size(400, 22);
            this.lblNeden.TabIndex = 1;
            this.lblNeden.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblPuanBaslik
            //
            this.lblPuanBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblPuanBaslik.ForeColor = System.Drawing.Color.White;
            this.lblPuanBaslik.Location = new System.Drawing.Point(0, 175);
            this.lblPuanBaslik.Name = "lblPuanBaslik";
            this.lblPuanBaslik.Size = new System.Drawing.Size(400, 22);
            this.lblPuanBaslik.TabIndex = 2;
            this.lblPuanBaslik.Text = "Bu oyundaki puanın";
            this.lblPuanBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblPuan
            //
            this.lblPuan.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblPuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(197)))), ((int)(((byte)(24)))));
            this.lblPuan.BackColor = System.Drawing.Color.Transparent;
            this.lblPuan.Location = new System.Drawing.Point(0, 197);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(400, 70);
            this.lblPuan.TabIndex = 3;
            this.lblPuan.Text = "0";
            this.lblPuan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblDetay
            //
            this.lblDetay.BackColor = System.Drawing.Color.Transparent;
            this.lblDetay.ForeColor = System.Drawing.Color.White;
            this.lblDetay.Location = new System.Drawing.Point(0, 275);
            this.lblDetay.Name = "lblDetay";
            this.lblDetay.Size = new System.Drawing.Size(400, 85);
            this.lblDetay.TabIndex = 4;
            this.lblDetay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblHesap
            //
            this.lblHesap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHesap.BackColor = System.Drawing.Color.Transparent;
            this.lblHesap.Location = new System.Drawing.Point(0, 362);
            this.lblHesap.Name = "lblHesap";
            this.lblHesap.Size = new System.Drawing.Size(400, 25);
            this.lblHesap.TabIndex = 5;
            this.lblHesap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnTekrar
            //
            this.btnTekrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnTekrar.FlatAppearance.BorderSize = 0;
            this.btnTekrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTekrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTekrar.ForeColor = System.Drawing.Color.White;
            this.btnTekrar.Location = new System.Drawing.Point(40, 405);
            this.btnTekrar.Name = "btnTekrar";
            this.btnTekrar.Size = new System.Drawing.Size(155, 40);
            this.btnTekrar.TabIndex = 6;
            this.btnTekrar.Text = "Tekrar Oyna";
            this.btnTekrar.UseVisualStyleBackColor = false;
            this.btnTekrar.Click += new System.EventHandler(this.btnTekrar_Click);
            //
            // btnMenu
            //
            this.btnMenu.Location = new System.Drawing.Point(205, 405);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(155, 40);
            this.btnMenu.TabIndex = 7;
            this.btnMenu.Text = "Ana Menü";
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            //
            // SonucForm
            //
            this.AcceptButton = this.btnTekrar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.CancelButton = this.btnMenu;
            this.ClientSize = new System.Drawing.Size(440, 510);
            this.ControlBox = false;
            this.Controls.Add(this.kart);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "SonucForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FutbolGrid - Sonuç";
            this.Load += new System.EventHandler(this.SonucForm_Load);
            this.kart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private FutbolGrid.KartPanel kart;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblNeden;
        private System.Windows.Forms.Label lblPuanBaslik;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblDetay;
        private System.Windows.Forms.Label lblHesap;
        private FutbolGrid.YuvarlakButon btnTekrar;
        private FutbolGrid.YuvarlakButon btnMenu;
    }
}
