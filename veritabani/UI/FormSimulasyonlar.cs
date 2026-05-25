using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using veritabani.BLL;

namespace veritabani
{
    public class FormSimulasyonlar : Form
    {
        private SimulasyonBLL bll = new SimulasyonBLL();
        private DataGridView dgv;
        private TextBox txtAra;
        private string seciliId = "";

        public FormSimulasyonlar()
        {
            this.Text = "Simülasyonlar";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            OlusturArayuz();
            ListeyiYenile();
        }

        private void OlusturArayuz()
        {
            Panel pnlUst = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(0, 128, 100) };
            pnlUst.Controls.Add(new Label { Text = "🎮  SİMÜLASYONLAR",
                Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White,
                AutoSize = true, Location = new Point(15, 14) });
            this.Controls.Add(pnlUst);

            Panel pnlBtn = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White };
            this.Controls.Add(pnlBtn);

            Button btnEkle = YapBtn("➕ Ekle", Color.FromArgb(40, 167, 69), 10);
            btnEkle.Click += (s, e) => { if (new FormSimulasyonDetay(null).ShowDialog() == DialogResult.OK) ListeyiYenile(); };
            pnlBtn.Controls.Add(btnEkle);

            Button btnDuz = YapBtn("✏️ Düzenle", Color.FromArgb(255, 193, 7), 120);
            btnDuz.ForeColor = Color.Black;
            btnDuz.Click += BtnDuzenle_Click;
            pnlBtn.Controls.Add(btnDuz);

            Button btnSil = YapBtn("🗑️ Sil", Color.FromArgb(220, 53, 69), 230);
            btnSil.Click += BtnSil_Click;
            pnlBtn.Controls.Add(btnSil);

            Label lblAra = new Label { Text = "🔍", AutoSize = true, Location = new Point(560, 16), Font = new Font("Segoe UI", 9) };
            pnlBtn.Controls.Add(lblAra);
            txtAra = new TextBox { Size = new Size(180, 30), Location = new Point(585, 12), Font = new Font("Segoe UI", 9) };
            txtAra.TextChanged += (s, e) => { try { dgv.DataSource = bll.Ara(txtAra.Text); } catch { } };
            pnlBtn.Controls.Add(txtAra);

            dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true, MultiSelect = false, AllowUserToAddRows = false };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 128, 100);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 255, 250);
            dgv.SelectionChanged += (s, e) => {
                if (dgv.SelectedRows.Count > 0)
                    seciliId = dgv.SelectedRows[0].Cells[0].Value?.ToString() ?? "";
            };
            this.Controls.Add(dgv);
        }

        private Button YapBtn(string t, Color c, int x)
        {
            Button b = new Button { Text = t, Size = new Size(100, 34), Location = new Point(x, 8),
                BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void ListeyiYenile() { dgv.DataSource = bll.HepsiniGetir(); seciliId = ""; }

        private void BtnDuzenle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliId)) { MessageBox.Show("Lütfen bir simülasyon seçin!"); return; }
            DataRow row = ((DataTable)dgv.DataSource).Rows[dgv.SelectedRows[0].Index];
            if (new FormSimulasyonDetay(row).ShowDialog() == DialogResult.OK) ListeyiYenile();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliId)) { MessageBox.Show("Lütfen bir simülasyon seçin!"); return; }
            if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { bll.Sil(seciliId); ListeyiYenile(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }

    public class FormSimulasyonDetay : Form
    {
        private SimulasyonBLL bll = new SimulasyonBLL();
        private DataRow mevcutVeri;
        private TextBox txtAd, txtFiyat, txtYas;
        private ComboBox cmbKategori;

        public FormSimulasyonDetay(DataRow row)
        {
            mevcutVeri = row;
            this.Text = row == null ? "Simülasyon Ekle" : "Simülasyon Düzenle";
            this.Size = new Size(360, 280);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            OlusturArayuz();
            if (row != null) FormuDoldur();
        }

        private void OlusturArayuz()
        {
            int y = 20;
            Etiket("Simülasyon Adı *", y); txtAd = TxtBox(150, y); y += 40;
            Etiket("Kategori *", y);
            cmbKategori = new ComboBox { Size = new Size(170, 25), Location = new Point(150, y),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            cmbKategori.Items.AddRange(new string[] { "Oyun", "Eğitim", "Simülasyon", "Macera", "Spor" });
            cmbKategori.SelectedIndex = 0;
            this.Controls.Add(cmbKategori);
            y += 40;
            Etiket("Saatlik Ücret *", y); txtFiyat = TxtBox(150, y); y += 40;
            Etiket("Yaş Sınırı *", y); txtYas = TxtBox(150, y); y += 50;

            Button btnK = new Button { Text = "💾 Kaydet", Size = new Size(110, 35), Location = new Point(60, y),
                BackColor = Color.FromArgb(0, 128, 100), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnK.FlatAppearance.BorderSize = 0;
            btnK.Click += BtnKaydet_Click;
            this.Controls.Add(btnK);

            Button btnI = new Button { Text = "İptal", Size = new Size(80, 35), Location = new Point(190, y) };
            btnI.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.Add(btnI);
        }

        private void Etiket(string t, int y) =>
            this.Controls.Add(new Label { Text = t, Location = new Point(15, y + 3), AutoSize = true, Font = new Font("Segoe UI", 9) });

        private TextBox TxtBox(int x, int y)
        {
            TextBox t = new TextBox { Size = new Size(170, 25), Location = new Point(x, y), Font = new Font("Segoe UI", 9) };
            this.Controls.Add(t);
            return t;
        }

        private void FormuDoldur()
        {
            txtAd.Text    = mevcutVeri["simulasyon_ad"]?.ToString();
            txtFiyat.Text = mevcutVeri["simulasyon_ucret"]?.ToString();
            txtYas.Text   = mevcutVeri["simulasyon_yas"]?.ToString();
            int idx = cmbKategori.Items.IndexOf(mevcutVeri["simulasyon_tur"]?.ToString());
            if (idx >= 0) cmbKategori.SelectedIndex = idx;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                string kat = cmbKategori.SelectedItem.ToString();
                if (mevcutVeri == null)
                    bll.Ekle(txtAd.Text, kat, txtFiyat.Text, txtYas.Text);
                else
                    bll.Guncelle(mevcutVeri["simulasyon_id"].ToString(), txtAd.Text, kat, txtFiyat.Text, txtYas.Text);

                MessageBox.Show("Kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
