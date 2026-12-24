using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace FutbolGrid
{
    public partial class IstatistikForm : Form
    {
        private readonly Kullanici kullanici;

        // Formlar arası veri aktarımı: Ana Menü'den kullanıcı gelir
        public IstatistikForm(Kullanici oyuncu)
        {
            InitializeComponent();
            kullanici = oyuncu;
        }

        private void IstatistikForm_Load(object sender, EventArgs e)
        {
            TemayiUygula();
            GrafigiDoldur();
            dgvLiderlik.DataSource = Veritabani.LiderlikTablosu();
        }

        /// <summary>Chart: her oyunun puanı (sütun) ve doğru sayısı (çizgi).</summary>
        private void GrafigiDoldur()
        {
            DataTable oyunlar = Veritabani.OyunlariGetir(kullanici.Id);
            var puanSerisi = chartPuanlar.Series["Puan"];
            var dogruSerisi = chartPuanlar.Series["Doğru Sayısı"];
            puanSerisi.Points.Clear();
            dogruSerisi.Points.Clear();

            // Son 20 oyunu göster
            var satirlar = oyunlar.Rows.Cast<DataRow>().ToList();
            int baslangic = Math.Max(0, satirlar.Count - 20);
            for (int i = baslangic; i < satirlar.Count; i++)
            {
                string etiket = "#" + (i + 1);
                puanSerisi.Points.AddXY(etiket, Convert.ToInt32(satirlar[i]["Puan"]));
                dogruSerisi.Points.AddXY(etiket, Convert.ToInt32(satirlar[i]["DogruSayisi"]));
            }

            if (satirlar.Count == 0)
            {
                lblOzet.Text = "Henüz hiç oyun oynamadın. İlk oyununu oyna, grafiğin burada görünsün!";
                return;
            }

            double ortalama = satirlar.Average(r => Convert.ToInt32(r["Puan"]));
            int enYuksek = satirlar.Max(r => Convert.ToInt32(r["Puan"]));
            int toplamDogru = satirlar.Sum(r => Convert.ToInt32(r["DogruSayisi"]));
            lblOzet.Text = string.Format(
                "{0} oyun  •  Ortalama puan: {1:0.#}  •  En yüksek: {2}  •  Toplam doğru: {3}  •  Hesap seviyesi: {4}",
                satirlar.Count, ortalama, enYuksek, toplamDogru, kullanici.HesapSeviyesi);
        }

        /// <summary>Grafik ve tabloyu koyu saha temasına uyarlar.</summary>
        private void TemayiUygula()
        {
            Tema.FormuHazirla(this);
            Tema.Buton(btnKapat, System.Drawing.Color.FromArgb(70, 80, 75));

            System.Drawing.Color koyu = Tema.Gece;
            System.Drawing.Color yazi = Tema.SoluBeyaz;
            chartPuanlar.BackColor = koyu;
            chartPuanlar.BorderlineColor = Tema.Altin;
            chartPuanlar.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartPuanlar.BorderlineWidth = 1;
            chartPuanlar.Titles[0].ForeColor = Tema.Altin;
            chartPuanlar.Legends[0].BackColor = koyu;
            chartPuanlar.Legends[0].ForeColor = yazi;
            var alan = chartPuanlar.ChartAreas[0];
            alan.BackColor = koyu;
            foreach (var eksen in new[] { alan.AxisX, alan.AxisY, alan.AxisY2 })
            {
                eksen.LabelStyle.ForeColor = yazi;
                eksen.TitleForeColor = yazi;
                eksen.LineColor = System.Drawing.Color.FromArgb(90, 120, 100);
                eksen.MajorTickMark.LineColor = System.Drawing.Color.FromArgb(90, 120, 100);
            }
            alan.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(40, 70, 50);
            chartPuanlar.Series["Puan"].Color = Tema.Yesil;
            chartPuanlar.Series["Puan"].LabelForeColor = System.Drawing.Color.White;
            chartPuanlar.Series["Doğru Sayısı"].Color = Tema.Altin;

            lblOzet.BackColor = System.Drawing.Color.Transparent;
            lblOzet.ForeColor = System.Drawing.Color.White;
            lblLiderlik.BackColor = System.Drawing.Color.Transparent;
            lblLiderlik.ForeColor = Tema.Altin;

            dgvLiderlik.BackgroundColor = koyu;
            dgvLiderlik.BorderStyle = BorderStyle.None;
            dgvLiderlik.GridColor = System.Drawing.Color.FromArgb(40, 70, 50);
            dgvLiderlik.EnableHeadersVisualStyles = false;
            dgvLiderlik.ColumnHeadersDefaultCellStyle.BackColor = Tema.KoyuYesil;
            dgvLiderlik.ColumnHeadersDefaultCellStyle.ForeColor = Tema.Altin;
            dgvLiderlik.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvLiderlik.DefaultCellStyle.BackColor = koyu;
            dgvLiderlik.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvLiderlik.DefaultCellStyle.SelectionBackColor = Tema.KoyuYesil;
            dgvLiderlik.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
            dgvLiderlik.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(20, 45, 30);
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
