using System;
using System.Drawing;
using System.Windows.Forms;

namespace FutbolGrid
{
    public partial class SonucForm : Form
    {
        private readonly OyunSonucu sonuc;
        private readonly Kullanici kullanici;

        // Formlar arası veri aktarımı: OyunForm'dan sonuç ve güncel kullanıcı bilgisi gelir
        public SonucForm(OyunSonucu oyunSonucu, Kullanici guncelKullanici)
        {
            InitializeComponent();
            sonuc = oyunSonucu;
            kullanici = guncelKullanici;
        }

        private void SonucForm_Load(object sender, EventArgs e)
        {
            Tema.FormuHazirla(this);
            picLogo.Image = Tema.Logo;
            Tema.Buton(btnTekrar, Tema.Yesil);
            Tema.Buton(btnMenu, Color.FromArgb(70, 80, 75));
            lblNeden.Text = sonuc.BitisNedeni;
            lblPuan.Text = sonuc.Puan.ToString();
            lblDetay.Text =
                "Ulaşılan seviye: " + sonuc.UlasilanSeviye + Environment.NewLine +
                "Doğru: " + sonuc.DogruSayisi + "     Yanlış: " + sonuc.YanlisSayisi + Environment.NewLine +
                "En uzun seri: " + sonuc.EnUzunSeri + Environment.NewLine +
                "Toplam puanın: " + kullanici.ToplamPuan;

            if (kullanici.HesapSeviyesi > sonuc.OncekiHesapSeviyesi)
            {
                lblHesap.Text = "HESAP SEVİYEN YÜKSELDİ!  " + sonuc.OncekiHesapSeviyesi + " → " + kullanici.HesapSeviyesi;
                lblHesap.ForeColor = Tema.Turuncu;
            }
            else
            {
                lblHesap.Text = "Hesap seviyen: " + kullanici.HesapSeviyesi +
                                "  (sonraki seviyeye " + (100 - kullanici.SeviyeIlerlemesi) + " puan)";
                lblHesap.ForeColor = Tema.SoluBeyaz;
            }
        }

        private void btnTekrar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Retry;
            Close();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
