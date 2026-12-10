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
    public partial class FrmUyelikler : Form
    {
        public FrmUyelikler()
        {
            InitializeComponent();
        }

        private void FrmUyelikler_Load(object sender, EventArgs e)
        {
            MusterileriComboBoxaGetir();
            UyelikTurleriniComboBoxaGetir();
            UyelikleriGetir();

            cmbDurum.Items.Clear();
            cmbDurum.Items.Add("Aktif");
            cmbDurum.Items.Add("Pasif");
            cmbDurum.Items.Add("İptal Edildi");

            cmbDurum.SelectedIndex = 0;

            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.ShowCheckBox = true;
            dtpBitis.Checked = false;
        }
        private void MusterileriComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT MusteriID, Ad || ' ' || Soyad AS AdSoyad
            FROM Musteriler
            WHERE AktifMi = TRUE
            ORDER BY Ad";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbMusteri.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbMusteri.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["MusteriID"]),
                                    okuyucu["AdSoyad"].ToString()
                                ));
                        }
                    }
                }
            }

            cmbMusteri.DisplayMember = "Value";
            cmbMusteri.ValueMember = "Key";
            cmbMusteri.SelectedIndex = -1;
        }
        private void UyelikTurleriniComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT UyelikTuruID, UyelikAdi
            FROM UyelikTurleri
            WHERE AktifMi = TRUE
            ORDER BY UyelikAdi";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbUyelikTuru.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbUyelikTuru.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["UyelikTuruID"]),
                                    okuyucu["UyelikAdi"].ToString()
                                ));
                        }
                    }
                }
            }

            cmbUyelikTuru.DisplayMember = "Value";
            cmbUyelikTuru.ValueMember = "Key";
            cmbUyelikTuru.SelectedIndex = -1;
        }
        private void UyelikleriGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                u.UyelikID,
                u.MusteriID,
                m.Ad || ' ' || m.Soyad AS Musteri,
                u.UyelikTuruID,
                ut.UyelikAdi,
                u.BaslangicTarihi,
                u.BitisTarihi,
                u.Durum
            FROM Uyelikler u
            INNER JOIN Musteriler m
                ON u.MusteriID = m.MusteriID
            INNER JOIN UyelikTurleri ut
                ON u.UyelikTuruID = ut.UyelikTuruID
            ORDER BY u.UyelikID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvUyelikler.DataSource = tablo;
                }
            }

            dgvUyelikler.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvUyelikler.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvUyelikler.AllowUserToAddRows = false;
            dgvUyelikler.ReadOnly = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedItem == null)
            {
                MessageBox.Show("Lütfen müşteri seçin.");
                return;
            }

            if (cmbUyelikTuru.SelectedItem == null)
            {
                MessageBox.Show("Lütfen üyelik türü seçin.");
                return;
            }

            if (cmbDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen üyelik durumu seçin.");
                return;
            }

            if (dtpBitis.Checked &&
                dtpBitis.Value.Date < dtpBaslangic.Value.Date)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz.");
                return;
            }

            int musteriID =
                ((KeyValuePair<int, string>)cmbMusteri.SelectedItem).Key;

            int uyelikTuruID =
                ((KeyValuePair<int, string>)cmbUyelikTuru.SelectedItem).Key;

            DateTime baslangicTarihi = dtpBaslangic.Value.Date;

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO Uyelikler
            (MusteriID, UyelikTuruID, BaslangicTarihi, BitisTarihi, Durum)
            VALUES
            (@musteriID, @uyelikTuruID, @baslangicTarihi, @bitisTarihi, @durum)";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@musteriID", musteriID);
                    komut.Parameters.AddWithValue("@uyelikTuruID", uyelikTuruID);
                    komut.Parameters.AddWithValue("@baslangicTarihi", baslangicTarihi);

                    komut.Parameters.AddWithValue(
                        "@bitisTarihi",
                        dtpBitis.Checked
                            ? (object)dtpBitis.Value.Date
                            : DBNull.Value);

                    komut.Parameters.AddWithValue(
                        "@durum", cmbDurum.SelectedItem.ToString());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Üyelik başarıyla kaydedildi.");

            UyelikleriGetir();
            Temizle();
        }
        private void Temizle()
        {
            cmbMusteri.SelectedIndex = -1;
            cmbUyelikTuru.SelectedIndex = -1;
            cmbDurum.SelectedIndex = 0;

            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today;
            dtpBitis.Checked = false;

            txtAra.Clear();

            dgvUyelikler.ClearSelection();
        }
        private void dgvUyelikler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvUyelikler.Rows[e.RowIndex];

            // Seçilen müşteriyi ComboBox'ta bul.
            int musteriID = Convert.ToInt32(
                satir.Cells["MusteriID"].Value);

            for (int i = 0; i < cmbMusteri.Items.Count; i++)
            {
                KeyValuePair<int, string> musteri =
                    (KeyValuePair<int, string>)cmbMusteri.Items[i];

                if (musteri.Key == musteriID)
                {
                    cmbMusteri.SelectedIndex = i;
                    break;
                }
            }

            // Seçilen üyelik türünü ComboBox'ta bul.
            int uyelikTuruID = Convert.ToInt32(
                satir.Cells["UyelikTuruID"].Value);

            for (int i = 0; i < cmbUyelikTuru.Items.Count; i++)
            {
                KeyValuePair<int, string> uyelikTuru =
                    (KeyValuePair<int, string>)cmbUyelikTuru.Items[i];

                if (uyelikTuru.Key == uyelikTuruID)
                {
                    cmbUyelikTuru.SelectedIndex = i;
                    break;
                }
            }

            // Başlangıç tarihini DateOnly türünden dönüştür.
            DateOnly baslangicTarihi =
                (DateOnly)satir.Cells["BaslangicTarihi"].Value;

            dtpBaslangic.Value =
                baslangicTarihi.ToDateTime(TimeOnly.MinValue);

            // Bitiş tarihini kontrol et.
            if (satir.Cells["BitisTarihi"].Value == DBNull.Value)
            {
                dtpBitis.Checked = false;
            }
            else
            {
                DateOnly bitisTarihi =
                    (DateOnly)satir.Cells["BitisTarihi"].Value;

                dtpBitis.Value =
                    bitisTarihi.ToDateTime(TimeOnly.MinValue);

                dtpBitis.Checked = true;
            }

            // Üyelik durumunu seç.
            cmbDurum.SelectedItem =
                satir.Cells["Durum"].Value.ToString();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvUyelikler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek üyeliği seçin.");
                return;
            }

            if (cmbMusteri.SelectedItem == null ||
                cmbUyelikTuru.SelectedItem == null ||
                cmbDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen müşteri, üyelik türü ve durum seçin.");
                return;
            }

            if (dtpBitis.Checked &&
                dtpBitis.Value.Date < dtpBaslangic.Value.Date)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden önce olamaz.");
                return;
            }

            int uyelikID = Convert.ToInt32(
                dgvUyelikler.CurrentRow.Cells["UyelikID"].Value);

            int musteriID =
                ((KeyValuePair<int, string>)cmbMusteri.SelectedItem).Key;

            int uyelikTuruID =
                ((KeyValuePair<int, string>)cmbUyelikTuru.SelectedItem).Key;

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Uyelikler
            SET MusteriID = @musteriID,
                UyelikTuruID = @uyelikTuruID,
                BaslangicTarihi = @baslangicTarihi,
                BitisTarihi = @bitisTarihi,
                Durum = @durum
            WHERE UyelikID = @uyelikID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@musteriID", musteriID);
                    komut.Parameters.AddWithValue("@uyelikTuruID", uyelikTuruID);
                    komut.Parameters.AddWithValue(
                        "@baslangicTarihi", dtpBaslangic.Value.Date);

                    komut.Parameters.AddWithValue(
                        "@bitisTarihi",
                        dtpBitis.Checked
                            ? (object)dtpBitis.Value.Date
                            : DBNull.Value);

                    komut.Parameters.AddWithValue(
                        "@durum", cmbDurum.SelectedItem.ToString());

                    komut.Parameters.AddWithValue("@uyelikID", uyelikID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Üyelik başarıyla güncellendi.");

            UyelikleriGetir();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvUyelikler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen iptal edilecek üyeliği seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili üyeliği iptal etmek istiyor musunuz?",
                "İptal Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            int uyelikID = Convert.ToInt32(
                dgvUyelikler.CurrentRow.Cells["UyelikID"].Value);

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Uyelikler
            SET Durum = 'İptal Edilmiş'
            WHERE UyelikID = @uyelikID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@uyelikID", uyelikID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Üyelik başarıyla iptal edildi.");

            UyelikleriGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                u.UyelikID,
                u.MusteriID,
                m.Ad || ' ' || m.Soyad AS Musteri,
                u.UyelikTuruID,
                ut.UyelikAdi,
                u.BaslangicTarihi,
                u.BitisTarihi,
                u.Durum
            FROM Uyelikler u
            INNER JOIN Musteriler m
                ON u.MusteriID = m.MusteriID
            INNER JOIN UyelikTurleri ut
                ON u.UyelikTuruID = ut.UyelikTuruID
            WHERE
                m.Ad ILIKE @aranan
                OR m.Soyad ILIKE @aranan
                OR (m.Ad || ' ' || m.Soyad) ILIKE @aranan
                OR ut.UyelikAdi ILIKE @aranan
                OR u.Durum ILIKE @aranan
                OR CAST(u.UyelikID AS TEXT) ILIKE @aranan
            ORDER BY u.UyelikID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@aranan", "%" + txtAra.Text.Trim() + "%");

                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvUyelikler.DataSource = tablo;
                }
            }

            dgvUyelikler.ClearSelection();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            cmbMusteri.SelectedIndex = -1;
            cmbUyelikTuru.SelectedIndex = -1;
            cmbDurum.SelectedIndex = 0;

            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today;
            dtpBitis.Checked = false;

            txtAra.Clear();

            dgvUyelikler.ClearSelection();

            UyelikleriGetir();
            MusterileriComboBoxaGetir();
            UyelikTurleriniComboBoxaGetir();
        }
    }
}
