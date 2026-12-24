using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FutbolGrid
{
    public partial class KayitForm : Form
    {
        /// <summary>Kayıt başarılı olunca GirisForm bu değeri okur (formlar arası veri aktarımı).</summary>
        public string KayitOlanKullaniciAdi { get; private set; }

        public KayitForm()
        {
            InitializeComponent();
        }

        private void KayitForm_Load(object sender, EventArgs e)
        {
            Tema.FormuHazirla(this);
            Tema.Buton(btnKayitOl, Tema.Yesil);
            Tema.Buton(btnIptal, System.Drawing.Color.FromArgb(70, 80, 75));
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();
            string eposta = txtEposta.Text.Trim();
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (ad.Length < 3)
            {
                Uyar("Kullanıcı adı en az 3 karakter olmalı.");
                return;
            }
            if (eposta.Length > 0 && !Regex.IsMatch(eposta, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Uyar("Geçerli bir e-posta adresi gir.");
                return;
            }
            if (sifre.Length < 4)
            {
                Uyar("Şifre en az 4 karakter olmalı.");
                return;
            }
            if (sifre != sifreTekrar)
            {
                Uyar("Şifreler birbiriyle aynı değil.");
                return;
            }

            try
            {
                if (Veritabani.KullaniciVarMi(ad))
                {
                    Uyar("Bu kullanıcı adı zaten alınmış.");
                    return;
                }

                Veritabani.KayitOl(ad, eposta, sifre);
                MessageBox.Show("Kayıt başarılı! Şimdi giriş yapabilirsin.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                KayitOlanKullaniciAdi = ad;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Uyar(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
