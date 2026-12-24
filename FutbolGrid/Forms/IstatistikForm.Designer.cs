namespace FutbolGrid
{
    partial class IstatistikForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.chartPuanlar = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblOzet = new System.Windows.Forms.Label();
            this.lblLiderlik = new System.Windows.Forms.Label();
            this.dgvLiderlik = new System.Windows.Forms.DataGridView();
            this.btnKapat = new FutbolGrid.YuvarlakButon();
            ((System.ComponentModel.ISupportInitialize)(this.chartPuanlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLiderlik)).BeginInit();
            this.SuspendLayout();
            //
            // chartPuanlar
            //
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.Title = "Oyun";
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisY.Title = "Puan";
            chartArea1.AxisY2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
            chartArea1.AxisY2.MajorGrid.Enabled = false;
            chartArea1.AxisY2.Title = "Doğru";
            chartArea1.Name = "ChartArea1";
            this.chartPuanlar.ChartAreas.Add(chartArea1);
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend1.Name = "Legend1";
            this.chartPuanlar.Legends.Add(legend1);
            this.chartPuanlar.Location = new System.Drawing.Point(15, 12);
            this.chartPuanlar.Name = "chartPuanlar";
            series1.ChartArea = "ChartArea1";
            series1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            series1.IsValueShownAsLabel = true;
            series1.Legend = "Legend1";
            series1.Name = "Puan";
            series2.BorderWidth = 3;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Color = System.Drawing.Color.DarkOrange;
            series2.Legend = "Legend1";
            series2.MarkerSize = 7;
            series2.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series2.Name = "Doğru Sayısı";
            series2.YAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
            this.chartPuanlar.Series.Add(series1);
            this.chartPuanlar.Series.Add(series2);
            this.chartPuanlar.Size = new System.Drawing.Size(670, 300);
            this.chartPuanlar.TabIndex = 0;
            title1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            title1.Name = "Title1";
            title1.Text = "Son Oyunlarım";
            this.chartPuanlar.Titles.Add(title1);
            //
            // lblOzet
            //
            this.lblOzet.Location = new System.Drawing.Point(15, 318);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(670, 22);
            this.lblOzet.TabIndex = 1;
            this.lblOzet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblLiderlik
            //
            this.lblLiderlik.AutoSize = true;
            this.lblLiderlik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLiderlik.Location = new System.Drawing.Point(12, 350);
            this.lblLiderlik.Name = "lblLiderlik";
            this.lblLiderlik.Size = new System.Drawing.Size(178, 20);
            this.lblLiderlik.TabIndex = 2;
            this.lblLiderlik.Text = "Liderlik Tablosu (İlk 10)";
            //
            // dgvLiderlik
            //
            this.dgvLiderlik.AllowUserToAddRows = false;
            this.dgvLiderlik.AllowUserToDeleteRows = false;
            this.dgvLiderlik.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLiderlik.BackgroundColor = System.Drawing.Color.White;
            this.dgvLiderlik.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLiderlik.Location = new System.Drawing.Point(15, 375);
            this.dgvLiderlik.Name = "dgvLiderlik";
            this.dgvLiderlik.ReadOnly = true;
            this.dgvLiderlik.RowHeadersVisible = false;
            this.dgvLiderlik.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLiderlik.Size = new System.Drawing.Size(670, 190);
            this.dgvLiderlik.TabIndex = 3;
            //
            // btnKapat
            //
            this.btnKapat.Location = new System.Drawing.Point(565, 575);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(120, 34);
            this.btnKapat.TabIndex = 4;
            this.btnKapat.Text = "Kapat";
            this.btnKapat.UseVisualStyleBackColor = true;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            //
            // IstatistikForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnKapat;
            this.ClientSize = new System.Drawing.Size(700, 620);
            this.Controls.Add(this.btnKapat);
            this.Controls.Add(this.dgvLiderlik);
            this.Controls.Add(this.lblLiderlik);
            this.Controls.Add(this.lblOzet);
            this.Controls.Add(this.chartPuanlar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "IstatistikForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FutbolGrid - İstatistikler";
            this.Load += new System.EventHandler(this.IstatistikForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartPuanlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLiderlik)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartPuanlar;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.Label lblLiderlik;
        private System.Windows.Forms.DataGridView dgvLiderlik;
        private FutbolGrid.YuvarlakButon btnKapat;
    }
}
