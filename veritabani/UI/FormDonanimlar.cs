using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using veritabani.BLL;

namespace veritabani
{
    public class FormDonanimlar : Form
    {
        private DonanimBLL bll = new DonanimBLL();
        private DataGridView dgv;
        private string seciliId = "";

        public FormDonanimlar()
        {
            this.Text = "VR Donanımlar";
            this.Size = new Size(750, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            OlusturArayuz();
            ListeyiYenile();
        }

        private void OlusturArayuz()
        {
            Panel pnlUst = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(100, 60, 160) };
            Label lbl = new Label { Text = "🥽  VR DONANIMLAR", Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = true, Location = new Point(15, 14) };
            pnlUst.Controls.Add(lbl);
            this.Controls.Add(pnlUst);

            Panel pnlBtn = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White };
            this.Controls.Add(pnlBtn);

            Button btnEkle = KreBtn("➕ Ekle", Color.FromArgb(40, 167, 69), 10);
            btnEkle.Click += BtnEkle_Click;
            pnlBtn.Controls.Add(btnEkle);

            Button btnDuzenle = KreBtn("✏️ Düzenle", Color.FromArgb(255, 193, 7), 120);
            btnDuzenle.ForeColor = Color.Black;
            btnDuzenle.Click += BtnDuzenle_Click;
            pnlBtn.Controls.Add(btnDuzenle);

            Button btnSil = KreBtn("🗑️ Sil", Color.FromArgb(220, 53, 69), 230);
            btnSil.Click += BtnSil_Click;
            pnlBtn.Controls.Add(btnSil);

            dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true, MultiSelect = false, AllowUserToAddRows = false };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(100, 60, 160);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 240, 255);
            dgv.SelectionChanged += (s, e) => {
                if (dgv.SelectedRows.Count > 0)
                    seciliId = dgv.SelectedRows[0].Cells[0].Value?.ToString() ?? "";
            };
            this.Controls.Add(dgv);
        }

        private Button KreBtn(string text, Color renk, int x)
        {
            Button btn = new Button { Text = text, Size = new Size(100, 34), Location = new Point(x, 8),
                BackColor = renk, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ListeyiYenile()
        {
            dgv.DataSource = bll.HepsiniGetir();
            seciliId = "";
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            var frm = new FormDonanimDetay(null);
            if (frm.ShowDialog() == DialogResult.OK) ListeyiYenile();
        }

        private void BtnDuzenle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliId)) { MessageBox.Show("Lütfen bir donanım seçin!"); return; }
            DataRow row = ((DataTable)dgv.DataSource).Rows[dgv.SelectedRows[0].Index];
            var frm = new FormDonanimDetay(row);
            if (frm.ShowDialog() == DialogResult.OK) ListeyiYenile();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliId)) { MessageBox.Show("Lütfen bir donanım seçin!"); return; }
            if (MessageBox.Show("Silmek istediğinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { bll.Sil(seciliId); ListeyiYenile(); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Hata"); }
            }
        }
    }

    public class FormDonanimDetay : Form
    {
        private DonanimBLL bll = new DonanimBLL();
        private DataRow mevcutVeri;
        private TextBox txtModel, txtSeriNo;
        private ComboBox cmbDurum;

        public FormDonanimDetay(DataRow row)
        {
            mevcutVeri = row;
            this.Text = row == null ? "Donanım Ekle" : "Donanım Düzenle";
            this.Size = new Size(350, 260);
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
            EkleEtiket("Model Adı *", y); txtModel = EkleTextBox(140, y); y += 40;
            EkleEtiket("Seri No *", y); txtSeriNo = EkleTextBox(140, y); y += 40;
            EkleEtiket("Durum *", y);
            cmbDurum = new ComboBox { Size = new Size(170, 25), Location = new Point(140, y),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            cmbDurum.Items.AddRange(new string[] { "Aktif", "Arızalı", "Bakımda" });
            cmbDurum.SelectedIndex = 0;
            this.Controls.Add(cmbDurum);
            y += 50;

            Button btnKaydet = new Button { Text = "💾 Kaydet", Size = new Size(110, 35),
                Location = new Point(60, y), BackColor = Color.FromArgb(100, 60, 160),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;
            this.Controls.Add(btnKaydet);

            Button btnIptal = new Button { Text = "İptal", Size = new Size(80, 35), Location = new Point(185, y) };
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.Add(btnIptal);
        }

        private void EkleEtiket(string t, int y) {
            this.Controls.Add(new Label { Text = t, Location = new Point(20, y + 3),
                AutoSize = true, Font = new Font("Segoe UI", 9) });
        }

        private TextBox EkleTextBox(int x, int y) {
            TextBox txt = new TextBox { Size = new Size(170, 25), Location = new Point(x, y),
                Font = new Font("Segoe UI", 9) };
            this.Controls.Add(txt);
            return txt;
        }

        private void FormuDoldur()
        {
            txtModel.Text  = mevcutVeri["Model Adı"]?.ToString();
            txtSeriNo.Text = mevcutVeri["Seri No"]?.ToString();
            int idx = cmbDurum.Items.IndexOf(mevcutVeri["Durum"]?.ToString());
            if (idx >= 0) cmbDurum.SelectedIndex = idx;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (mevcutVeri == null)
                    bll.Ekle(txtModel.Text, txtSeriNo.Text, cmbDurum.SelectedItem.ToString());
                else
                    bll.Guncelle(mevcutVeri["ID"].ToString(),
                                 txtModel.Text, txtSeriNo.Text, cmbDurum.SelectedItem.ToString());

                MessageBox.Show("Kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
