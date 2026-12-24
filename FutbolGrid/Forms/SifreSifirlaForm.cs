using System;
using System.Drawing;
using System.Windows.Forms;

namespace FutbolGrid
{
    /// <summary>"Parolamı unuttum": kullanıcı adı + kayıtlı e-posta eşleşirse yeni şifre belirlenir.</summary>
    public class SifreSifirlaForm : Form
    {
        private TextBox txtKullaniciAdi, txtEposta, txtSifre, txtSifreTekrar;
        private YuvarlakButon btnSifirla, btnIptal;

        /// <summary>Şifresi sıfırlanan kullanıcı adı GirisForm'a geri verilir.</summary>
        public string KullaniciAdi { get; private set; }

        public SifreSifirlaForm(string kullaniciAdi)
        {
            ArayuzuOlustur();
            txtKullaniciAdi.Text = kullaniciAdi ?? "";
            Load += (s, e) =>
            {
                Tema.FormuHazirla(this);
                Tema.Buton(btnSifirla, Tema.Yesil);
                Tema.Buton(btnIptal, Color.FromArgb(70, 80, 75));
                (txtKullaniciAdi.Text.Length == 0 ? txtKullaniciAdi : txtEposta).Focus();
            };
        }

        private Label Etiket(string metin, int y)
        {
            return new Label { Text = metin, ForeColor = Color.White, BackColor = Color.Transparent, AutoSize = true, Location = new Point(48, y) };
        }

        private TextBox Kutu(int y, bool sifre)
        {
            return new TextBox { Font = new Font("Segoe UI", 11F), Bounds = new Rectangle(50, y, 300, 27), UseSystemPasswordChar = sifre };
        }

        private void ArayuzuOlustur()
        {
            Text = "FutbolGrid - Parolamı Unuttum";
            ClientSize = new Size(460, 520);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 10F);
            BackColor = Tema.KoyuYesil;

            var kart = new KartPanel { Bounds = new Rectangle(30, 24, 400, 470) };
            kart.Controls.Add(new Label
            {
                Text = "Parolamı Unuttum", Font = new Font("Segoe UI", 17F, FontStyle.Bold), ForeColor = Tema.Altin,
                BackColor = Color.Transparent, Bounds = new Rectangle(0, 14, 400, 36), TextAlign = ContentAlignment.MiddleCenter
            });
            kart.Controls.Add(new Label
            {
                Text = "Kayıt olurken yazdığın e-posta adresini gir,\nyeni şifreni belirle.", ForeColor = Tema.SoluBeyaz,
                BackColor = Color.Transparent, Bounds = new Rectangle(0, 52, 400, 40), TextAlign = ContentAlignment.MiddleCenter
            });

            txtKullaniciAdi = Kutu(122, false);
            txtEposta = Kutu(184, false);
            txtSifre = Kutu(246, true);
            txtSifreTekrar = Kutu(308, true);
            kart.Controls.AddRange(new Control[]
            {
                Etiket("Kullanıcı Adı", 98), txtKullaniciAdi, Etiket("Kayıtlı E-posta", 160), txtEposta,
                Etiket("Yeni Şifre", 222), txtSifre, Etiket("Yeni Şifre (Tekrar)", 284), txtSifreTekrar
            });

            btnSifirla = new YuvarlakButon { Text = "Şifreyi Sıfırla", Bounds = new Rectangle(50, 370, 145, 44), Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            btnIptal = new YuvarlakButon { Text = "İptal", Bounds = new Rectangle(205, 370, 145, 44), Font = new Font("Segoe UI", 11F) };
            btnSifirla.Click += Sifirla;
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            kart.Controls.Add(btnSifirla);
            kart.Controls.Add(btnIptal);
            AcceptButton = btnSifirla;
            CancelButton = btnIptal;
            Controls.Add(kart);
        }

        private void Sifirla(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim(), eposta = txtEposta.Text.Trim();
            if (ad.Length == 0 || eposta.Length == 0) { Uyar("Kullanıcı adı ve e-posta boş bırakılamaz."); return; }
            if (txtSifre.Text.Length < 4) { Uyar("Yeni şifre en az 4 karakter olmalı."); return; }
            if (txtSifre.Text != txtSifreTekrar.Text) { Uyar("Şifreler birbiriyle aynı değil."); return; }

            try
            {
                if (!Veritabani.SifreSifirla(ad, eposta, txtSifre.Text))
                {
                    Uyar("Bu kullanıcı adı ile kayıtlı e-posta eşleşmedi.\n(Kayıt olurken e-posta girmediysen şifre sıfırlanamaz.)");
                    return;
                }
                MessageBox.Show("Şifren değiştirildi. Yeni şifrenle giriş yapabilirsin.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                KullaniciAdi = ad;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Uyar(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
