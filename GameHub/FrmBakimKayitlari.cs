using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Npgsql;

namespace GameHub
{
    public partial class FrmBakimKayitlari : Form
    {
        public FrmBakimKayitlari()
        {
            InitializeComponent();
        }

        private void FrmBakimKayitlari_Load(object sender, EventArgs e)
        {
            IstasyonlariComboBoxaGetir();
            CalisanlariComboBoxaGetir();
            BakimKayitlariniGetir();

            cmbDurum.Items.Clear();
            cmbDurum.Items.Add("Planlandı");
            cmbDurum.Items.Add("Devam Ediyor");
            cmbDurum.Items.Add("Tamamlandı");
            cmbDurum.Items.Add("İptal Edildi");

            cmbDurum.SelectedIndex = 0;

            dtpBaslangic.Format = DateTimePickerFormat.Custom;
            dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpBaslangic.ShowUpDown = true;

            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpBitis.ShowUpDown = true;
            dtpBitis.ShowCheckBox = true;
            dtpBitis.Checked = false;
        }
        private void IstasyonlariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT IstasyonID, IstasyonAdi
            FROM Istasyonlar
            ORDER BY IstasyonAdi";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbIstasyon.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbIstasyon.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["IstasyonID"]),
                                    okuyucu["IstasyonAdi"].ToString()
                                ));
                        }
                    }
                }
            }

            cmbIstasyon.DisplayMember = "Value";
            cmbIstasyon.ValueMember = "Key";
            cmbIstasyon.SelectedIndex = -1;
        }
        private void CalisanlariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT CalisanID, Ad || ' ' || Soyad AS AdSoyad
            FROM Calisanlar
            WHERE AktifMi = TRUE
            ORDER BY Ad";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbCalisan.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbCalisan.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["CalisanID"]),
                                    okuyucu["AdSoyad"].ToString()
                                ));
                        }
                    }
                }
            }

            cmbCalisan.DisplayMember = "Value";
            cmbCalisan.ValueMember = "Key";
            cmbCalisan.SelectedIndex = -1;
        }
        private void BakimKayitlariniGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                b.BakimID,
                b.IstasyonID,
                i.IstasyonAdi,
                b.CalisanID,
                CASE
                    WHEN c.CalisanID IS NULL THEN 'Atanmadı'
                    ELSE c.Ad || ' ' || c.Soyad
                END AS Calisan,
                b.BaslangicTarihi,
                b.BitisTarihi,
                b.Aciklama,
                b.Durum
            FROM BakimKayitlari b
            INNER JOIN Istasyonlar i
                ON b.IstasyonID = i.IstasyonID
            LEFT JOIN Calisanlar c
                ON b.CalisanID = c.CalisanID
            ORDER BY b.BakimID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvBakimKayitlari.DataSource = tablo;
                }
            }

            dgvBakimKayitlari.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBakimKayitlari.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvBakimKayitlari.AllowUserToAddRows = false;
            dgvBakimKayitlari.ReadOnly = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbIstasyon.SelectedItem == null)
            {
                MessageBox.Show("Lütfen istasyon seçin.");
                return;
            }

            if (cmbDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bakım durumu seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAciklama.Text))
            {
                MessageBox.Show("Lütfen bakım açıklaması girin.");
                return;
            }

            if (dtpBitis.Checked &&
                dtpBitis.Value <= dtpBaslangic.Value)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
                return;
            }

            int istasyonID =
                ((KeyValuePair<int, string>)cmbIstasyon.SelectedItem).Key;

            int? calisanID = null;

            if (cmbCalisan.SelectedItem != null)
            {
                calisanID =
                    ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;
            }

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO BakimKayitlari
            (IstasyonID, CalisanID, BaslangicTarihi,
             BitisTarihi, Aciklama, Durum)
            VALUES
            (@istasyonID, @calisanID, @baslangicTarihi,
             @bitisTarihi, @aciklama, @durum)";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@istasyonID", istasyonID);

                    komut.Parameters.AddWithValue(
                        "@calisanID",
                        calisanID.HasValue
                            ? (object)calisanID.Value
                            : DBNull.Value);

                    komut.Parameters.AddWithValue(
                        "@baslangicTarihi", dtpBaslangic.Value);

                    komut.Parameters.AddWithValue(
                        "@bitisTarihi",
                        dtpBitis.Checked
                            ? (object)dtpBitis.Value
                            : DBNull.Value);

                    komut.Parameters.AddWithValue(
                        "@aciklama", txtAciklama.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@durum", cmbDurum.SelectedItem.ToString());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Bakım kaydı başarıyla eklendi.");

            BakimKayitlariniGetir();
            Temizle();
        }
        private void Temizle()
        {
            cmbIstasyon.SelectedIndex = -1;
            cmbCalisan.SelectedIndex = -1;
            cmbDurum.SelectedIndex = 0;

            dtpBaslangic.Value = DateTime.Now;
            dtpBitis.Value = DateTime.Now;
            dtpBitis.Checked = false;

            txtAciklama.Clear();
            txtAra.Clear();

            dgvBakimKayitlari.ClearSelection();
        }
        private void dgvBakimKayitlari_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvBakimKayitlari.Rows[e.RowIndex];

            // İstasyonu seç.
            int istasyonID = Convert.ToInt32(
                satir.Cells["IstasyonID"].Value);

            for (int i = 0; i < cmbIstasyon.Items.Count; i++)
            {
                KeyValuePair<int, string> istasyon =
                    (KeyValuePair<int, string>)cmbIstasyon.Items[i];

                if (istasyon.Key == istasyonID)
                {
                    cmbIstasyon.SelectedIndex = i;
                    break;
                }
            }

            // Çalışanı seç.
            if (satir.Cells["CalisanID"].Value == DBNull.Value)
            {
                cmbCalisan.SelectedIndex = -1;
            }
            else
            {
                int calisanID = Convert.ToInt32(
                    satir.Cells["CalisanID"].Value);

                cmbCalisan.SelectedIndex = -1;

                for (int i = 0; i < cmbCalisan.Items.Count; i++)
                {
                    KeyValuePair<int, string> calisan =
                        (KeyValuePair<int, string>)cmbCalisan.Items[i];

                    if (calisan.Key == calisanID)
                    {
                        cmbCalisan.SelectedIndex = i;
                        break;
                    }
                }
            }

            // Başlangıç tarihini yükle.
            dtpBaslangic.Value =
                Convert.ToDateTime(satir.Cells["BaslangicTarihi"].Value);

            // Bitiş tarihini kontrol et.
            if (satir.Cells["BitisTarihi"].Value == DBNull.Value)
            {
                dtpBitis.Checked = false;
            }
            else
            {
                dtpBitis.Value =
                    Convert.ToDateTime(satir.Cells["BitisTarihi"].Value);

                dtpBitis.Checked = true;
            }

            txtAciklama.Text =
                satir.Cells["Aciklama"].Value.ToString();

            cmbDurum.SelectedItem =
                satir.Cells["Durum"].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvBakimKayitlari.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek bakım kaydını seçin.");
                return;
            }

            if (cmbIstasyon.SelectedItem == null)
            {
                MessageBox.Show("Lütfen istasyon seçin.");
                return;
            }

            if (cmbDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bakım durumu seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAciklama.Text))
            {
                MessageBox.Show("Lütfen bakım açıklaması girin.");
                return;
            }

            if (dtpBitis.Checked &&
                dtpBitis.Value <= dtpBaslangic.Value)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
                return;
            }

            int bakimID = Convert.ToInt32(
                dgvBakimKayitlari.CurrentRow.Cells["BakimID"].Value);

            int istasyonID =
                ((KeyValuePair<int, string>)cmbIstasyon.SelectedItem).Key;

            int? calisanID = null;

            if (cmbCalisan.SelectedItem != null)
            {
                calisanID =
                    ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;
            }

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE BakimKayitlari
            SET IstasyonID = @istasyonID,
                CalisanID = @calisanID,
                BaslangicTarihi = @baslangicTarihi,
                BitisTarihi = @bitisTarihi,
                Aciklama = @aciklama,
                Durum = @durum
            WHERE BakimID = @bakimID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@istasyonID", istasyonID);

                    komut.Parameters.AddWithValue(
                        "@calisanID",
                        calisanID.HasValue
                            ? (object)calisanID.Value
                            : DBNull.Value);

                    komut.Parameters.AddWithValue(
                        "@baslangicTarihi", dtpBaslangic.Value);

                    komut.Parameters.AddWithValue(
                        "@bitisTarihi",
                        dtpBitis.Checked
                            ? (object)dtpBitis.Value
                            : DBNull.Value);

                    komut.Parameters.AddWithValue(
                        "@aciklama", txtAciklama.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@durum", cmbDurum.SelectedItem.ToString());

                    komut.Parameters.AddWithValue(
                        "@bakimID", bakimID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Bakım kaydı başarıyla güncellendi.");

            BakimKayitlariniGetir();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvBakimKayitlari.CurrentRow == null)
            {
                MessageBox.Show("Lütfen iptal edilecek bakım kaydını seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili bakım kaydını iptal etmek istiyor musunuz?",
                "Bakım Kaydı İptali",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            int bakimID = Convert.ToInt32(
                dgvBakimKayitlari.CurrentRow.Cells["BakimID"].Value);

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE BakimKayitlari
            SET Durum = 'İptal Edildi'
            WHERE BakimID = @bakimID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@bakimID", bakimID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Bakım kaydı başarıyla iptal edildi.");

            BakimKayitlariniGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                b.BakimID,
                b.IstasyonID,
                i.IstasyonAdi,
                b.CalisanID,
                CASE
                    WHEN c.CalisanID IS NULL THEN 'Atanmadı'
                    ELSE c.Ad || ' ' || c.Soyad
                END AS Calisan,
                b.BaslangicTarihi,
                b.BitisTarihi,
                b.Aciklama,
                b.Durum
            FROM BakimKayitlari b
            INNER JOIN Istasyonlar i
                ON b.IstasyonID = i.IstasyonID
            LEFT JOIN Calisanlar c
                ON b.CalisanID = c.CalisanID
            WHERE
                i.IstasyonAdi ILIKE @arama
                OR COALESCE(c.Ad, '') ILIKE @arama
                OR COALESCE(c.Soyad, '') ILIKE @arama
                OR COALESCE(c.Ad || ' ' || c.Soyad, '') ILIKE @arama
                OR b.Aciklama ILIKE @arama
                OR b.Durum ILIKE @arama
                OR CAST(b.BakimID AS TEXT) ILIKE @arama
            ORDER BY b.BakimID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@arama", "%" + txtAra.Text.Trim() + "%");

                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvBakimKayitlari.DataSource = tablo;
                }
            }

            dgvBakimKayitlari.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBakimKayitlari.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvBakimKayitlari.AllowUserToAddRows = false;
            dgvBakimKayitlari.ReadOnly = true;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();

            IstasyonlariComboBoxaGetir();
            CalisanlariComboBoxaGetir();

            BakimKayitlariniGetir();
        }
    }
}
