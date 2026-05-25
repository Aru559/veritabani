using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using veritabani.BLL;

namespace veritabani
{
    public class FormMusteriler : Form
    {
        private MusteriBLL bll = new MusteriBLL();
        private DataGridView dgv;
        private TextBox txtAra;
        private Button btnEkle, btnDuzenle, btnSil, btnAra;
        private string seciliId = "";

        public FormMusteriler()
        {
            this.Text = "Müşteriler";
            this.Size = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            OlusturArayuz();
            ListeyiYenile();
        }

        private void OlusturArayuz()
        {
            // Üst panel
            Panel pnlUst = new Panel();
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Height = 55;
            pnlUst.BackColor = Color.FromArgb(30, 80, 160);
            this.Controls.Add(pnlUst);

            Label lblBaslik = new Label();
            lblBaslik.Text = "👥  MÜŞTERİLER";
            lblBaslik.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(15, 14);
            pnlUst.Controls.Add(lblBaslik);

            // Butonlar paneli
            Panel pnlButon = new Panel();
            pnlButon.Dock = DockStyle.Top;
            pnlButon.Height = 50;
            pnlButon.BackColor = Color.White;
            pnlButon.Top = 55;
            this.Controls.Add(pnlButon);

            btnEkle = new Button();
            btnEkle.Text = "➕ Ekle";
            btnEkle.Size = new Size(100, 34);
            btnEkle.Location = new Point(10, 8);
            btnEkle.BackColor = Color.FromArgb(40, 167, 69);
            btnEkle.ForeColor = Color.White;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnEkle.Click += BtnEkle_Click;
            pnlButon.Controls.Add(btnEkle);

            btnDuzenle = new Button();
            btnDuzenle.Text = "✏️ Düzenle";
            btnDuzenle.Size = new Size(100, 34);
            btnDuzenle.Location = new Point(120, 8);
            btnDuzenle.BackColor = Color.FromArgb(255, 193, 7);
            btnDuzenle.ForeColor = Color.Black;
            btnDuzenle.FlatStyle = FlatStyle.Flat;
            btnDuzenle.FlatAppearance.BorderSize = 0;
            btnDuzenle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnDuzenle.Click += BtnDuzenle_Click;
            pnlButon.Controls.Add(btnDuzenle);

            btnSil = new Button();
            btnSil.Text = "🗑️ Sil";
            btnSil.Size = new Size(100, 34);
            btnSil.Location = new Point(230, 8);
            btnSil.BackColor = Color.FromArgb(220, 53, 69);
            btnSil.ForeColor = Color.White;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btnSil.Click += BtnSil_Click;
            pnlButon.Controls.Add(btnSil);

            // Arama
            Label lblAra = new Label();
            lblAra.Text = "🔍 Ara:";
            lblAra.AutoSize = true;
            lblAra.Location = new Point(550, 16);
            lblAra.Font = new Font("Segoe UI", 9);
            pnlButon.Controls.Add(lblAra);

            txtAra = new TextBox();
            txtAra.Size = new Size(180, 30);
            txtAra.Location = new Point(600, 12);
            txtAra.Font = new Font("Segoe UI", 9);
            txtAra.TextChanged += (s, e) => AramaYap();
            pnlButon.Controls.Add(txtAra);

            // DataGridView
            dgv = new DataGridView();
            dgv.Dock = DockStyle.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 80, 160);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 255);
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.AllowUserToAddRows = false;
            dgv.SelectionChanged += Dgv_SelectionChanged;
            this.Controls.Add(dgv);
        }

        private void ListeyiYenile()
        {
            try
            {
                dgv.DataSource = bll.HepsiniGetir();
                seciliId = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AramaYap()
        {
            try { dgv.DataSource = bll.Ara(txtAra.Text); }
            catch { }
        }

        private void Dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count > 0)
                seciliId = dgv.SelectedRows[0].Cells[0].Value?.ToString() ?? "";
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            var frm = new FormMusteriDetay(null);
            if (frm.ShowDialog() == DialogResult.OK) ListeyiYenile();
        }

        private void BtnDuzenle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliId))
            { MessageBox.Show("Lütfen bir müşteri seçin!"); return; }

            DataRow row = ((DataTable)dgv.DataSource).Rows[dgv.SelectedRows[0].Index];
            var frm = new FormMusteriDetay(row);
            if (frm.ShowDialog() == DialogResult.OK) ListeyiYenile();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliId))
            { MessageBox.Show("Lütfen bir müşteri seçin!"); return; }

            if (MessageBox.Show("Bu müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    bll.Sil(seciliId);
                    ListeyiYenile();
                    MessageBox.Show("Müşteri silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    // ── Müşteri Ekle / Düzenle Dialog ─────────────────────────────────────
    public class FormMusteriDetay : Form
    {
        private MusteriBLL bll = new MusteriBLL();
        private DataRow mevcutVeri;
        private TextBox txtAd, txtSoyad, txtTel, txtMail;
        private DateTimePicker dtpDogum;
        private Label lblId;

        public FormMusteriDetay(DataRow row)
        {
            mevcutVeri = row;
            this.Text = row == null ? "Müşteri Ekle" : "Müşteri Düzenle";
            this.Size = new Size(380, 340);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            OlusturArayuz();
            if (row != null) FormuDoldur();
        }

        private void OlusturArayuz()
        {
            string[] etiketler = { "Ad", "Soyad", "Telefon", "Mail", "Doğum Tarihi" };
            int y = 20;

            // Ad
            EkleEtiket("Ad *", 20); txtAd = EkleTextBox(120, y); y += 40;
            // Soyad
            EkleEtiket("Soyad *", y); txtSoyad = EkleTextBox(120, y); y += 40;
            // Telefon
            EkleEtiket("Telefon *", y); txtTel = EkleTextBox(120, y); y += 40;
            // Mail
            EkleEtiket("Mail *", y); txtMail = EkleTextBox(120, y); y += 40;
            // Doğum Tarihi
            EkleEtiket("Doğum Tarihi", y);
            dtpDogum = new DateTimePicker();
            dtpDogum.Size = new Size(200, 25);
            dtpDogum.Location = new Point(120, y);
            dtpDogum.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dtpDogum);
            y += 50;

            // Butonlar
            Button btnKaydet = new Button();
            btnKaydet.Text = "💾 Kaydet";
            btnKaydet.Size = new Size(110, 35);
            btnKaydet.Location = new Point(80, y);
            btnKaydet.BackColor = Color.FromArgb(30, 80, 160);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            Button btnIptal = new Button();
            btnIptal.Text = "İptal";
            btnIptal.Size = new Size(80, 35);
            btnIptal.Location = new Point(210, y);
            btnIptal.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnIptal);
        }

        private Label EkleEtiket(string metin, int y)
        {
            Label lbl = new Label();
            lbl.Text = metin;
            lbl.Location = new Point(20, y + 3);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9);
            this.Controls.Add(lbl);
            return lbl;
        }

        private TextBox EkleTextBox(int x, int y)
        {
            TextBox txt = new TextBox();
            txt.Size = new Size(200, 25);
            txt.Location = new Point(x, y);
            txt.Font = new Font("Segoe UI", 9);
            this.Controls.Add(txt);
            return txt;
        }

        private void FormuDoldur()
        {
            txtAd.Text    = mevcutVeri["Adı"]?.ToString();
            txtSoyad.Text = mevcutVeri["Soyadı"]?.ToString();
            txtTel.Text   = mevcutVeri["Telefon"]?.ToString();
            txtMail.Text  = mevcutVeri["Mail"]?.ToString();
            if (DateTime.TryParse(mevcutVeri["Doğum Tarihi"]?.ToString(), out DateTime d))
                dtpDogum.Value = d;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                string dogum = dtpDogum.Value.ToString("yyyy-MM-dd");

                if (mevcutVeri == null)
                    bll.Ekle(txtAd.Text, txtSoyad.Text, txtTel.Text, txtMail.Text, dogum);
                else
                    bll.Guncelle(mevcutVeri["ID"].ToString(),
                                 txtAd.Text, txtSoyad.Text, txtTel.Text, txtMail.Text, dogum);

                MessageBox.Show("Kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
