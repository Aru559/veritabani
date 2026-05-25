using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using veritabani.BLL;

namespace veritabani
{
    public class FormOdemeler : Form
    {
        private OdemeBLL bll = new OdemeBLL();
        private SeansBLL seansBLL = new SeansBLL();
        private DataGridView dgv;
        private string seciliId = "";

        public FormOdemeler()
        {
            this.Text = "Ödemeler";
            this.Size = new Size(950, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            OlusturArayuz();
            ListeyiYenile();
        }

        private void OlusturArayuz()
        {
            Panel pnlUst = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(30, 120, 80) };
            pnlUst.Controls.Add(new Label { Text = "💳  ÖDEMELER",
                Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White,
                AutoSize = true, Location = new Point(15, 14) });
            this.Controls.Add(pnlUst);

            Panel pnlBtn = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White };
            this.Controls.Add(pnlBtn);

            Button btnEkle = YapBtn("➕ Ödeme Ekle", Color.FromArgb(40, 167, 69), 10);
            btnEkle.Width = 130;
            btnEkle.Click += BtnEkle_Click;
            pnlBtn.Controls.Add(btnEkle);

            Button btnDuz = YapBtn("✏️ Düzenle", Color.FromArgb(255, 193, 7), 150);
            btnDuz.ForeColor = Color.Black;
            btnDuz.Click += BtnDuzenle_Click;
            pnlBtn.Controls.Add(btnDuz);

            Button btnSil = YapBtn("🗑️ Sil", Color.FromArgb(220, 53, 69), 260);
            btnSil.Click += BtnSil_Click;
            pnlBtn.Controls.Add(btnSil);

            Button btnToplam = YapBtn("📊 Toplam", Color.FromArgb(30, 120, 80), 380);
            btnToplam.Click += (s, e) => {
                DataTable dt = bll.ToplamGetir();
                if (dt.Rows.Count > 0)
                    MessageBox.Show("Toplam Tahsilat: " + dt.Rows[0][0] + " ₺", "Rapor",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            pnlBtn.Controls.Add(btnToplam);

            dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true, MultiSelect = false, AllowUserToAddRows = false };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 120, 80);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 255, 248);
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

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            var frm = new FormOdemeDetay(null, seansBLL.HepsiniGetir());
            if (frm.ShowDialog() == DialogResult.OK) ListeyiYenile();
        }

        private void BtnDuzenle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliId)) { MessageBox.Show("Lütfen bir ödeme seçin!"); return; }
            DataRow row = ((DataTable)dgv.DataSource).Rows[dgv.SelectedRows[0].Index];
            var frm = new FormOdemeDetay(row, seansBLL.HepsiniGetir());
            if (frm.ShowDialog() == DialogResult.OK) ListeyiYenile();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliId)) { MessageBox.Show("Lütfen bir ödeme seçin!"); return; }
            if (MessageBox.Show("Bu ödemeyi silmek istediğinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { bll.Sil(seciliId); ListeyiYenile(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }

    public class FormOdemeDetay : Form
    {
        private OdemeBLL bll = new OdemeBLL();
        private DataRow mevcutVeri;
        private ComboBox cmbSeans, cmbTur;
        private DateTimePicker dtpTarih;
        private TextBox txtTutar, txtAciklama;

        public FormOdemeDetay(DataRow row, DataTable seanslar)
        {
            mevcutVeri = row;
            this.Text = row == null ? "Ödeme Ekle" : "Ödeme Düzenle";
            this.Size = new Size(400, 340);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            OlusturArayuz(seanslar);
            if (row != null) FormuDoldur();
        }

        private void OlusturArayuz(DataTable seanslar)
        {
            int y = 15;

            Etiket("Seans *", y);
            cmbSeans = new ComboBox { Size = new Size(230, 25), Location = new Point(130, y),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            foreach (DataRow r in seanslar.Rows)
                cmbSeans.Items.Add(new ComboItem(r["Seans ID"].ToString(),
                    r["Müşteri Ad Soyad"] + " - " + r["Seans Tarihi"]));
            if (cmbSeans.Items.Count > 0) cmbSeans.SelectedIndex = 0;
            this.Controls.Add(cmbSeans);
            y += 40;

            Etiket("Ödeme Tarihi", y);
            dtpTarih = new DateTimePicker { Size = new Size(230, 25), Location = new Point(130, y),
                Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
            this.Controls.Add(dtpTarih);
            y += 40;

            Etiket("Tutar *", y); txtTutar = TxtBox(130, y); y += 40;

            Etiket("Ödeme Türü *", y);
            cmbTur = new ComboBox { Size = new Size(230, 25), Location = new Point(130, y),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            cmbTur.Items.AddRange(new string[] { "Nakit", "Kredi Kartı", "Dijital Cüzdan" });
            cmbTur.SelectedIndex = 0;
            this.Controls.Add(cmbTur);
            y += 40;

            Etiket("Açıklama", y); txtAciklama = TxtBox(130, y); y += 50;

            Button btnK = new Button { Text = "💾 Kaydet", Size = new Size(120, 35), Location = new Point(60, y),
                BackColor = Color.FromArgb(30, 120, 80), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnK.FlatAppearance.BorderSize = 0;
            btnK.Click += BtnKaydet_Click;
            this.Controls.Add(btnK);

            Button btnI = new Button { Text = "İptal", Size = new Size(80, 35), Location = new Point(200, y) };
            btnI.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            this.Controls.Add(btnI);
        }

        private void Etiket(string t, int y) =>
            this.Controls.Add(new Label { Text = t, Location = new Point(15, y + 3), AutoSize = true, Font = new Font("Segoe UI", 9) });

        private TextBox TxtBox(int x, int y)
        {
            TextBox t = new TextBox { Size = new Size(230, 25), Location = new Point(x, y), Font = new Font("Segoe UI", 9) };
            this.Controls.Add(t);
            return t;
        }

        private void FormuDoldur()
        {
            SelectById(cmbSeans, mevcutVeri["Seans ID"]?.ToString());
            txtTutar.Text = mevcutVeri["Ödeme Tutarı"]?.ToString();
            txtAciklama.Text = mevcutVeri["Açıklama"]?.ToString();
            int idx = cmbTur.Items.IndexOf(mevcutVeri["Ödeme Türü"]?.ToString());
            if (idx >= 0) cmbTur.SelectedIndex = idx;
            if (DateTime.TryParse(mevcutVeri["Ödeme Tarihi"]?.ToString(), out DateTime dt))
                dtpTarih.Value = dt;
        }

        private void SelectById(ComboBox cmb, string id)
        {
            foreach (ComboItem item in cmb.Items)
                if (item.Id == id) { cmb.SelectedItem = item; return; }
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                string sid   = ((ComboItem)cmbSeans.SelectedItem)?.Id;
                string tarih = dtpTarih.Value.ToString("yyyy-MM-dd HH:mm:ss");
                string tur   = cmbTur.SelectedItem.ToString();

                if (mevcutVeri == null)
                    bll.Ekle(sid, tarih, txtTutar.Text, tur, txtAciklama.Text);
                else
                    bll.Guncelle(mevcutVeri["Ödeme ID"].ToString(), sid, tarih, txtTutar.Text, tur, txtAciklama.Text);

                MessageBox.Show("Ödeme kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
