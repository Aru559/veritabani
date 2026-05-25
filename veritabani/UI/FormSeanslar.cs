using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using veritabani.BLL;

namespace veritabani
{
    public class FormSeanslar : Form
    {
        private SeansBLL bll = new SeansBLL();
        private MusteriBLL mustBLL = new MusteriBLL();
        private DonanimBLL donBLL = new DonanimBLL();
        private SimulasyonBLL simBLL = new SimulasyonBLL();
        private DataGridView dgv;
        private string seciliId = "";

        public FormSeanslar()
        {
            this.Text = "Seanslar";
            this.Size = new Size(1000, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            OlusturArayuz();
            ListeyiYenile();
        }

        private void OlusturArayuz()
        {
            Panel pnlUst = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(180, 80, 20) };
            pnlUst.Controls.Add(new Label { Text = "📅  SEANSLAR",
                Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White,
                AutoSize = true, Location = new Point(15, 14) });
            this.Controls.Add(pnlUst);

            Panel pnlBtn = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.White };
            this.Controls.Add(pnlBtn);

            Button btnEkle = YapBtn("➕ Yeni Seans", Color.FromArgb(40, 167, 69), 10);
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

            dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true, MultiSelect = false, AllowUserToAddRows = false };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(180, 80, 20);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 35;
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 240);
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
            var frm = new FormSeansDetay(null, mustBLL.HepsiniGetir(), donBLL.HepsiniGetir(), simBLL.HepsiniGetir());
            if (frm.ShowDialog() == DialogResult.OK) ListeyiYenile();
        }

        private void BtnDuzenle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliId)) { MessageBox.Show("Lütfen bir seans seçin!"); return; }
            DataRow row = ((DataTable)dgv.DataSource).Rows[dgv.SelectedRows[0].Index];
            var frm = new FormSeansDetay(row, mustBLL.HepsiniGetir(), donBLL.HepsiniGetir(), simBLL.HepsiniGetir());
            if (frm.ShowDialog() == DialogResult.OK) ListeyiYenile();
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(seciliId)) { MessageBox.Show("Lütfen bir seans seçin!"); return; }
            if (MessageBox.Show("Bu seanı silmek istediğinize emin misiniz?", "Onay",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try { bll.Sil(seciliId); ListeyiYenile(); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }
    }

    public class FormSeansDetay : Form
    {
        private SeansBLL bll = new SeansBLL();
        private DataRow mevcutVeri;
        private ComboBox cmbMusteri, cmbDonanim, cmbSimulasyon, cmbOdemeTur;
        private DateTimePicker dtpTarih;
        private TextBox txtSure, txtTutar;

        public FormSeansDetay(DataRow row, DataTable musteriler, DataTable donanimlar, DataTable simulasyonlar)
        {
            mevcutVeri = row;
            this.Text = row == null ? "Yeni Seans" : "Seans Düzenle";
            this.Size = new Size(420, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            OlusturArayuz(musteriler, donanimlar, simulasyonlar);
            if (row != null) FormuDoldur();
        }

        private void OlusturArayuz(DataTable musteriler, DataTable donanimlar, DataTable simulasyonlar)
        {
            int y = 15;

            Etiket("Müşteri *", y);
            cmbMusteri = new ComboBox { Size = new Size(230, 25), Location = new Point(140, y),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            foreach (DataRow r in musteriler.Rows)
                cmbMusteri.Items.Add(new ComboItem(r["ID"].ToString(), r["Adı"] + " " + r["Soyadı"]));
            if (cmbMusteri.Items.Count > 0) cmbMusteri.SelectedIndex = 0;
            this.Controls.Add(cmbMusteri);
            y += 40;

            Etiket("VR Donanım *", y);
            cmbDonanim = new ComboBox { Size = new Size(230, 25), Location = new Point(140, y),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            foreach (DataRow r in donanimlar.Rows)
                cmbDonanim.Items.Add(new ComboItem(r["ID"].ToString(), r["Model Adı"].ToString()));
            if (cmbDonanim.Items.Count > 0) cmbDonanim.SelectedIndex = 0;
            this.Controls.Add(cmbDonanim);
            y += 40;

            Etiket("Simülasyon *", y);
            cmbSimulasyon = new ComboBox { Size = new Size(230, 25), Location = new Point(140, y),
                DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9) };
            foreach (DataRow r in simulasyonlar.Rows)
                cmbSimulasyon.Items.Add(new ComboItem(r["simulasyon_id"].ToString(), r["simulasyon_ad"].ToString()));
            if (cmbSimulasyon.Items.Count > 0) cmbSimulasyon.SelectedIndex = 0;
            this.Controls.Add(cmbSimulasyon);
            y += 40;

            Etiket("Tarih/Saat *", y);
            dtpTarih = new DateTimePicker { Size = new Size(230, 25), Location = new Point(140, y),
                Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
            this.Controls.Add(dtpTarih);
            y += 40;

            Etiket("Süre (Dk) *", y); txtSure = TxtBox(140, y); y += 40;
            Etiket("Toplam Tutar *", y); txtTutar = TxtBox(140, y); y += 50;

            Button btnK = new Button { Text = "💾 Kaydet", Size = new Size(120, 35), Location = new Point(70, y),
                BackColor = Color.FromArgb(180, 80, 20), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnK.FlatAppearance.BorderSize = 0;
            btnK.Click += BtnKaydet_Click;
            this.Controls.Add(btnK);

            Button btnI = new Button { Text = "İptal", Size = new Size(80, 35), Location = new Point(210, y) };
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
            // Seçili satırdan mevcut değerleri yükle
            SelectById(cmbMusteri, mevcutVeri["Müşteri ID"]?.ToString());
            txtSure.Text  = mevcutVeri["Süre (Dk)"]?.ToString();
            txtTutar.Text = mevcutVeri["Toplam Tutar"]?.ToString();
            if (DateTime.TryParse(mevcutVeri["Seans Tarihi"]?.ToString(), out DateTime dt))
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
                string mid   = ((ComboItem)cmbMusteri.SelectedItem)?.Id;
                string did   = ((ComboItem)cmbDonanim.SelectedItem)?.Id;
                string simid = ((ComboItem)cmbSimulasyon.SelectedItem)?.Id;
                string tarih = dtpTarih.Value.ToString("yyyy-MM-dd HH:mm:ss");

                if (mevcutVeri == null)
                    bll.Ekle(mid, did, simid, tarih, txtSure.Text, txtTutar.Text);
                else
                    bll.Guncelle(mevcutVeri["Seans ID"].ToString(), mid, did, simid, tarih, txtSure.Text, txtTutar.Text);

                MessageBox.Show("Seans kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }

    // ComboBox için yardımcı sınıf (ID + gösterim metni)
    public class ComboItem
    {
        public string Id { get; set; }
        public string Ad { get; set; }
        public ComboItem(string id, string ad) { Id = id; Ad = ad; }
        public override string ToString() => Ad;
    }
}
