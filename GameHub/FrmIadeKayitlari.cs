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
    public partial class FrmIadeKayitlari : Form
    {
        public FrmIadeKayitlari()
        {
            InitializeComponent();
        }

        private void FrmIadeKayitlari_Load(object sender, EventArgs e)
        {
            SatisDetaylariniComboBoxaGetir();
            CalisanlariComboBoxaGetir();

            dtpIadeTarihi.Format = DateTimePickerFormat.Custom;
            dtpIadeTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpIadeTarihi.ShowUpDown = true;

            IadeKayitlariniGetir();
        }
        private void SatisDetaylariniComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                sd.SatisDetayID,
                u.UrunAdi,
                sd.Miktar,
                sd.BirimFiyat,
                s.SatisTarihi
            FROM SatisDetaylari sd
            INNER JOIN Urunler u
                ON sd.UrunID = u.UrunID
            INNER JOIN Satislar s
                ON sd.SatisID = s.SatisID
            ORDER BY sd.SatisDetayID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu =
                           komut.ExecuteReader())
                    {
                        cmbSatisDetay.Items.Clear();

                        while (okuyucu.Read())
                        {
                            int satisDetayID =
                                Convert.ToInt32(okuyucu["SatisDetayID"]);

                            string urunAdi =
                                okuyucu["UrunAdi"].ToString();

                            int miktar =
                                Convert.ToInt32(okuyucu["Miktar"]);

                            string gorunenMetin =
                                satisDetayID + " - " + urunAdi +
                                " (Satılan miktar: " + miktar + ")";

                            cmbSatisDetay.Items.Add(
                                new KeyValuePair<int, string>(
                                    satisDetayID, gorunenMetin));
                        }
                    }
                }
            }

            cmbSatisDetay.DisplayMember = "Value";
            cmbSatisDetay.ValueMember = "Key";
            cmbSatisDetay.SelectedIndex = -1;
        }
        private void CalisanlariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT CalisanID, Ad, Soyad
            FROM Calisanlar
            WHERE AktifMi = TRUE
            ORDER BY Ad, Soyad";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu =
                           komut.ExecuteReader())
                    {
                        cmbCalisan.Items.Clear();

                        while (okuyucu.Read())
                        {
                            int calisanID =
                                Convert.ToInt32(okuyucu["CalisanID"]);

                            string adSoyad =
                                okuyucu["Ad"].ToString() + " " +
                                okuyucu["Soyad"].ToString();

                            cmbCalisan.Items.Add(
                                new KeyValuePair<int, string>(
                                    calisanID, adSoyad));
                        }
                    }
                }
            }

            cmbCalisan.DisplayMember = "Value";
            cmbCalisan.ValueMember = "Key";
            cmbCalisan.SelectedIndex = -1;
        }
        private void IadeKayitlariniGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                i.IadeID,
                i.SatisDetayID,
                u.UrunAdi,
                sd.Miktar AS SatilanMiktar,
                i.CalisanID,
                c.Ad || ' ' || c.Soyad AS Calisan,
                i.Miktar AS IadeMiktari,
                i.IadeNedeni,
                i.IadeTutari,
                i.IadeTarihi
            FROM IadeKayitlari i
            INNER JOIN SatisDetaylari sd
                ON i.SatisDetayID = sd.SatisDetayID
            INNER JOIN Urunler u
                ON sd.UrunID = u.UrunID
            INNER JOIN Calisanlar c
                ON i.CalisanID = c.CalisanID
            ORDER BY i.IadeID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvIadeKayitlari.DataSource = tablo;
                }
            }

            dgvIadeKayitlari.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvIadeKayitlari.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvIadeKayitlari.AllowUserToAddRows = false;
            dgvIadeKayitlari.ReadOnly = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbSatisDetay.SelectedItem == null)
            {
                MessageBox.Show("Lütfen satış detayı seçin.");
                return;
            }

            if (cmbCalisan.SelectedItem == null)
            {
                MessageBox.Show("Lütfen çalışan seçin.");
                return;
            }

            if (!int.TryParse(txtMiktar.Text, out int miktar) || miktar <= 0)
            {
                MessageBox.Show("İade miktarı pozitif bir tam sayı olmalıdır.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIadeNedeni.Text))
            {
                MessageBox.Show("Lütfen iade nedeni girin.");
                return;
            }

            if (!decimal.TryParse(txtIadeTutari.Text, out decimal iadeTutari) ||
                iadeTutari < 0)
            {
                MessageBox.Show("İade tutarı sıfır veya daha büyük olmalıdır.");
                return;
            }

            int satisDetayID =
                ((KeyValuePair<int, string>)cmbSatisDetay.SelectedItem).Key;

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO IadeKayitlari
            (SatisDetayID, CalisanID, Miktar,
             IadeNedeni, IadeTutari, IadeTarihi)
            VALUES
            (@satisDetayID, @calisanID, @miktar,
             @iadeNedeni, @iadeTutari, @iadeTarihi)";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@satisDetayID", satisDetayID);

                    komut.Parameters.AddWithValue(
                        "@calisanID", calisanID);

                    komut.Parameters.AddWithValue(
                        "@miktar", miktar);

                    komut.Parameters.AddWithValue(
                        "@iadeNedeni", txtIadeNedeni.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@iadeTutari", iadeTutari);

                    komut.Parameters.AddWithValue(
                        "@iadeTarihi", dtpIadeTarihi.Value);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("İade kaydı başarıyla eklendi.");

            IadeKayitlariniGetir();
            Temizle();
        }
        private void Temizle()
        {
            cmbSatisDetay.SelectedIndex = -1;
            cmbCalisan.SelectedIndex = -1;

            txtMiktar.Clear();
            txtIadeNedeni.Clear();
            txtIadeTutari.Clear();

            dtpIadeTarihi.Value = DateTime.Now;

            txtAra.Clear();

            dgvIadeKayitlari.ClearSelection();
        }
        private void dgvIadeKayitlari_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvIadeKayitlari.Rows[e.RowIndex];

            // Satış detayını seç.
            int satisDetayID = Convert.ToInt32(
                satir.Cells["SatisDetayID"].Value);

            for (int i = 0; i < cmbSatisDetay.Items.Count; i++)
            {
                KeyValuePair<int, string> satisDetay =
                    (KeyValuePair<int, string>)cmbSatisDetay.Items[i];

                if (satisDetay.Key == satisDetayID)
                {
                    cmbSatisDetay.SelectedIndex = i;
                    break;
                }
            }

            // Çalışanı seç.
            int calisanID = Convert.ToInt32(
                satir.Cells["CalisanID"].Value);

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

            txtMiktar.Text =
                satir.Cells["IadeMiktari"].Value.ToString();

            txtIadeNedeni.Text =
                satir.Cells["IadeNedeni"].Value.ToString();

            txtIadeTutari.Text =
                satir.Cells["IadeTutari"].Value.ToString();

            dtpIadeTarihi.Value =
                Convert.ToDateTime(satir.Cells["IadeTarihi"].Value);
        }
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvIadeKayitlari.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek iade kaydını seçin.");
                return;
            }

            if (cmbSatisDetay.SelectedItem == null ||
                cmbCalisan.SelectedItem == null)
            {
                MessageBox.Show("Lütfen satış detayı ve çalışan seçin.");
                return;
            }

            if (!int.TryParse(txtMiktar.Text, out int miktar) || miktar <= 0)
            {
                MessageBox.Show("İade miktarı pozitif bir tam sayı olmalıdır.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIadeNedeni.Text))
            {
                MessageBox.Show("Lütfen iade nedeni girin.");
                return;
            }

            if (!decimal.TryParse(txtIadeTutari.Text, out decimal iadeTutari) ||
                iadeTutari < 0)
            {
                MessageBox.Show("İade tutarı sıfır veya daha büyük olmalıdır.");
                return;
            }

            int iadeID = Convert.ToInt32(
                dgvIadeKayitlari.CurrentRow.Cells["IadeID"].Value);

            int satisDetayID =
                ((KeyValuePair<int, string>)cmbSatisDetay.SelectedItem).Key;

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE IadeKayitlari
            SET SatisDetayID = @satisDetayID,
                CalisanID = @calisanID,
                Miktar = @miktar,
                IadeNedeni = @iadeNedeni,
                IadeTutari = @iadeTutari,
                IadeTarihi = @iadeTarihi
            WHERE IadeID = @iadeID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@satisDetayID", satisDetayID);

                    komut.Parameters.AddWithValue(
                        "@calisanID", calisanID);

                    komut.Parameters.AddWithValue(
                        "@miktar", miktar);

                    komut.Parameters.AddWithValue(
                        "@iadeNedeni", txtIadeNedeni.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@iadeTutari", iadeTutari);

                    komut.Parameters.AddWithValue(
                        "@iadeTarihi", dtpIadeTarihi.Value);

                    komut.Parameters.AddWithValue(
                        "@iadeID", iadeID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("İade kaydı başarıyla güncellendi.");

            IadeKayitlariniGetir();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvIadeKayitlari.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek iade kaydını seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili iade kaydını silmek istediğinizden emin misiniz?",
                "İade Kaydı Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (cevap != DialogResult.Yes)
                return;

            int iadeID = Convert.ToInt32(
                dgvIadeKayitlari.CurrentRow.Cells["IadeID"].Value);

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            DELETE FROM IadeKayitlari
            WHERE IadeID = @iadeID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@iadeID", iadeID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("İade kaydı başarıyla silindi.");

            IadeKayitlariniGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                i.IadeID,
                i.SatisDetayID,
                u.UrunAdi,
                sd.Miktar AS SatilanMiktar,
                i.CalisanID,
                c.Ad || ' ' || c.Soyad AS Calisan,
                i.Miktar AS IadeMiktari,
                i.IadeNedeni,
                i.IadeTutari,
                i.IadeTarihi
            FROM IadeKayitlari i
            INNER JOIN SatisDetaylari sd
                ON i.SatisDetayID = sd.SatisDetayID
            INNER JOIN Urunler u
                ON sd.UrunID = u.UrunID
            INNER JOIN Calisanlar c
                ON i.CalisanID = c.CalisanID
            WHERE
                u.UrunAdi ILIKE @arama
                OR c.Ad ILIKE @arama
                OR c.Soyad ILIKE @arama
                OR (c.Ad || ' ' || c.Soyad) ILIKE @arama
                OR i.IadeNedeni ILIKE @arama
                OR CAST(i.IadeID AS TEXT) ILIKE @arama
            ORDER BY i.IadeID";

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

                    dgvIadeKayitlari.DataSource = tablo;
                }
            }

            dgvIadeKayitlari.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvIadeKayitlari.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvIadeKayitlari.AllowUserToAddRows = false;
            dgvIadeKayitlari.ReadOnly = true;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();

            SatisDetaylariniComboBoxaGetir();
            CalisanlariComboBoxaGetir();

            IadeKayitlariniGetir();
        }
    }
}
