using System;
using System.Windows.Forms;

namespace FutbolGrid
{
    internal static class Program
    {
        internal static void HataYaz(Exception ex)
        {
            try
            {
                System.IO.File.AppendAllText(System.IO.Path.Combine(Application.StartupPath, "hata_log.txt"),
                    DateTime.Now + Environment.NewLine + ex + Environment.NewLine + Environment.NewLine);
            }
            catch { }
        }

        [STAThread]
        private static void Main()
        {
            // Beklenmeyen hatalar hata_log.txt dosyasına yazılır (dosyalama)
            Application.ThreadException += (s, e) => HataYaz(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => HataYaz(e.ExceptionObject as Exception);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Veritabani.Hazirla();
            }
            catch (Exception ex)
            {
                HataYaz(ex);
                MessageBox.Show("Veritabanı oluşturulamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Giriş -> Ana Menü döngüsü: "Çıkış Yap" denince tekrar giriş ekranı açılır.
            while (true)
            {
                Kullanici kullanici;
                using (var giris = new GirisForm())
                {
                    if (giris.ShowDialog() != DialogResult.OK) break;
                    kullanici = giris.GirisYapanKullanici;
                }

                using (var menu = new AnaMenuForm(kullanici))
                {
                    menu.ShowDialog();
                    if (!menu.OturumKapatildi) break;
                }
            }
        }
    }
}
