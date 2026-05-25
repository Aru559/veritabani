using System;
using System.Drawing;
using System.Windows.Forms;

namespace veritabani
{
    public partial class FormAna : Form
    {
        public FormAna()
        {
            InitializeComponent();
            this.Text = "VR Simülasyon ve Eğlence Merkezi";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(20, 20, 35);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            OlusturArayuz();
            BaglantiKontrol();
        }

        private void OlusturArayuz()
        {
            // Başlık
            Label lblBaslik = new Label();
            lblBaslik.Text = "🥽 VR Merkezi Yönetim Sistemi";
            lblBaslik.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(100, 200, 255);
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(150, 30);
            this.Controls.Add(lblBaslik);

            Label lblAlt = new Label();
            lblAlt.Text = "Yönetmek istediğiniz bölümü seçin";
            lblAlt.Font = new Font("Segoe UI", 10);
            lblAlt.ForeColor = Color.FromArgb(150, 150, 180);
            lblAlt.AutoSize = true;
            lblAlt.Location = new Point(240, 70);
            this.Controls.Add(lblAlt);

            // Menü butonları
            string[] butonlar = {
                "👥  Müşteriler",
                "🥽  VR Donanımlar",
                "🎮  Simülasyonlar",
                "📅  Seanslar",
                "💳  Ödemeler"
            };

            int startY = 120;
            for (int i = 0; i < butonlar.Length; i++)
            {
                Button btn = new Button();
                btn.Text = butonlar[i];
                btn.Size = new Size(300, 50);
                btn.Location = new Point(190, startY + i * 65);
                btn.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                btn.ForeColor = Color.White;
                btn.BackColor = Color.FromArgb(40, 60, 100);
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderColor = Color.FromArgb(100, 150, 255);
                btn.FlatAppearance.BorderSize = 1;
                btn.Cursor = Cursors.Hand;
                btn.Tag = i;
                btn.Click += BtnMenuClick;

                // Hover efekti
                btn.MouseEnter += (s, e) => ((Button)s).BackColor = Color.FromArgb(60, 100, 160);
                btn.MouseLeave += (s, e) => ((Button)s).BackColor = Color.FromArgb(40, 60, 100);

                this.Controls.Add(btn);
            }

            // Versiyon
            Label lblVersiyon = new Label();
            lblVersiyon.Text = "BTS304 - Veritabanı Yönetim Sistemleri II  |  2026";
            lblVersiyon.Font = new Font("Segoe UI", 8);
            lblVersiyon.ForeColor = Color.FromArgb(80, 80, 100);
            lblVersiyon.AutoSize = true;
            lblVersiyon.Location = new Point(200, 455);
            this.Controls.Add(lblVersiyon);
        }

        private void BtnMenuClick(object sender, EventArgs e)
        {
            int idx = (int)((Button)sender).Tag;
            Form form = null;

            switch (idx)
            {
                case 0: form = new FormMusteriler(); break;
                case 1: form = new FormDonanimlar(); break;
                case 2: form = new FormSimulasyonlar(); break;
                case 3: form = new FormSeanslar(); break;
                case 4: form = new FormOdemeler(); break;
            }

            if (form != null)
            {
                form.Owner = this;
                form.ShowDialog();
            }
        }

        private void BaglantiKontrol()
        {
            if (!Veritabani.BaglantiTest())
            {
                MessageBox.Show(
                    "MySQL bağlantısı kurulamadı!\n\nVeritabani.cs dosyasındaki connectionString'i kontrol edin.",
                    "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(700, 480);
            this.Name = "FormAna";
            this.ResumeLayout(false);
        }
    }
}
