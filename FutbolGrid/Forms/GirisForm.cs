using System;
using System.Windows.Forms;

namespace FutbolGrid
{
    public partial class GirisForm : Form
    {
        /// <summary>Giriş başarılı olunca Program.cs bu özelliği okuyup Ana Menü'ye aktarır.</summary>
        public Kullanici GirisYapanKullanici { get; private set; }

        public GirisForm()
        {
            InitializeComponent();
        }

        private void GirisForm_Load(object sender, EventArgs e)
        {
            Tema.FormuHazirla(this);
            picLogo.Image = Tema.Logo;
            Tema.Buton(btnGiris, Tema.Yesil);

            // Hatırlanan kullanıcı adı otomatik doldurulur; değiştirmek istenirse kutuya yeni ad yazılır
            string kayitli = Ayarlar.Oku("kullanici", "");
            if (kayitli.Length > 0)
            {
                txtKullaniciAdi.Text = kayitli;
                chkBeniHatirla.Checked = true;
                ActiveControl = txtSifre;
            }
            else
            {
                chkBeniHatirla.Checked = true;
                ActiveControl = txtKullaniciAdi;
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text;

            if (ad.Length == 0 || sifre.Length == 0)
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Kullanici k = Veritabani.GirisYap(ad, sifre);
                if (k == null)
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş Başarısız",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtSifre.Clear();
                    txtSifre.Focus();
                    return;
                }

                if (chkBeniHatirla.Checked) Ayarlar.Yaz("kullanici", k.KullaniciAdi);
                else Ayarlar.Sil("kullanici");

                GirisYapanKullanici = k;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkKayit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var kayit = new KayitForm())
            {
                if (kayit.ShowDialog() == DialogResult.OK)
                {
                    // KayitForm'dan gelen veri: yeni kullanıcı adı otomatik doldurulur
                    txtKullaniciAdi.Text = kayit.KayitOlanKullaniciAdi;
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
        }

        private void lnkUnuttum_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var sifirla = new SifreSifirlaForm(txtKullaniciAdi.Text.Trim()))
            {
                if (sifirla.ShowDialog(this) == DialogResult.OK)
                {
                    // SifreSifirlaForm'dan gelen veri: kullanıcı adı doldurulur, yeni şifre beklenir
                    txtKullaniciAdi.Text = sifirla.KullaniciAdi;
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }
    }
}
