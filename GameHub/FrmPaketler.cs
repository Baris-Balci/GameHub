using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data;
using Npgsql;

namespace GameHub
{
    public partial class FrmPaketler : Form
    {
        public FrmPaketler()
        {
            InitializeComponent();
        }

        private void FrmPaketler_Load(object sender, EventArgs e)
        {
            PaketleriGetir();
        }
        private void PaketleriGetir()
        {
            // Paket bilgilerini veritabanından getirir.
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                PaketID,
                PaketAdi,
                SureSaat,
                Fiyat,
                AktifMi
            FROM Paketler
            ORDER BY PaketID";

                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvPaketler.DataSource = tablo;
                }
            }

            // Tablo görünümünü düzenler.
            dgvPaketler.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvPaketler.AllowUserToAddRows = false;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Gerekli alanların doldurulup doldurulmadığını kontrol eder.
            if (string.IsNullOrWhiteSpace(txtPaketAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSure.Text) ||
                string.IsNullOrWhiteSpace(txtFiyat.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // Sürenin pozitif bir tam sayı olduğunu kontrol eder.
            if (!int.TryParse(txtSure.Text, out int sure) || sure <= 0)
            {
                MessageBox.Show("Paket süresi pozitif bir tam sayı olmalıdır.");
                return;
            }

            // Fiyatın geçerli ve negatif olmayan bir sayı olduğunu kontrol eder.
            if (!decimal.TryParse(
                txtFiyat.Text,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.CurrentCulture,
                out decimal fiyat) || fiyat < 0)
            {
                MessageBox.Show("Lütfen geçerli ve negatif olmayan bir fiyat girin.");
                return;
            }

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO Paketler
            (PaketAdi, SureSaat, Fiyat, AktifMi)
            VALUES
            (@paketAdi, @sure, @fiyat, @aktifMi)";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@paketAdi", txtPaketAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@sure", sure);
                    komut.Parameters.AddWithValue("@fiyat", fiyat);
                    komut.Parameters.AddWithValue("@aktifMi", chkAktif.Checked);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Paket başarıyla eklendi.");

            PaketleriGetir();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // Güncellenecek paketin seçilip seçilmediğini kontrol eder.
            if (dgvPaketler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek paketi seçin.");
                return;
            }

            // Gerekli alanların doldurulup doldurulmadığını kontrol eder.
            if (string.IsNullOrWhiteSpace(txtPaketAdi.Text) ||
                string.IsNullOrWhiteSpace(txtSure.Text) ||
                string.IsNullOrWhiteSpace(txtFiyat.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // Sürenin pozitif bir tam sayı olduğunu kontrol eder.
            if (!int.TryParse(txtSure.Text, out int sure) || sure <= 0)
            {
                MessageBox.Show("Paket süresi pozitif bir tam sayı olmalıdır.");
                return;
            }

            // Fiyatın geçerli ve negatif olmayan bir sayı olduğunu kontrol eder.
            if (!decimal.TryParse(
                txtFiyat.Text,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.CurrentCulture,
                out decimal fiyat) || fiyat < 0)
            {
                MessageBox.Show("Lütfen geçerli ve negatif olmayan bir fiyat girin.");
                return;
            }

            // Seçilen paketin ID değerini alır.
            int paketID = Convert.ToInt32(
                dgvPaketler.CurrentRow.Cells["PaketID"].Value
            );

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Paketler
            SET PaketAdi = @paketAdi,
                SureSaat = @sure,
                Fiyat = @fiyat,
                AktifMi = @aktifMi
            WHERE PaketID = @paketID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@paketAdi", txtPaketAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@sure", sure);
                    komut.Parameters.AddWithValue("@fiyat", fiyat);
                    komut.Parameters.AddWithValue("@aktifMi", chkAktif.Checked);
                    komut.Parameters.AddWithValue("@paketID", paketID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Paket başarıyla güncellendi.");

            PaketleriGetir();
        }
        private void dgvPaketler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlık satırına tıklanırsa işlem yapmaz.
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvPaketler.Rows[e.RowIndex];

            // Seçilen paketin bilgilerini alanlara aktarır.
            txtPaketAdi.Text = satir.Cells["PaketAdi"].Value.ToString();
            txtSure.Text = satir.Cells["SureSaat"].Value.ToString();
            txtFiyat.Text = satir.Cells["Fiyat"].Value.ToString();

            // Paketin aktiflik durumunu CheckBox'a aktarır.
            chkAktif.Checked = Convert.ToBoolean(
                satir.Cells["AktifMi"].Value
            );
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // Silinecek paketin seçilip seçilmediğini kontrol eder.
            if (dgvPaketler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek paketi seçin.");
                return;
            }

            // Kullanıcıdan onay alır.
            DialogResult sonuc = MessageBox.Show(
                "Seçili paketi pasif hâle getirmek istediğinize emin misiniz?",
                "Paket Pasifleştirme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc != DialogResult.Yes)
                return;

            // Seçilen paketin ID değerini alır.
            int paketID = Convert.ToInt32(
                dgvPaketler.CurrentRow.Cells["PaketID"].Value
            );

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Paketler
            SET AktifMi = FALSE
            WHERE PaketID = @paketID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@paketID", paketID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Paket başarıyla pasifleştirildi.");

            PaketleriGetir();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            // Arama kutusundaki ifadeyi alır.
            string aranan = txtAra.Text.Trim();

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                PaketID,
                PaketAdi,
                SureSaat,
                Fiyat,
                AktifMi
            FROM Paketler
            WHERE
                PaketAdi ILIKE @aranan
                OR CAST(SureSaat AS TEXT) ILIKE @aranan
                OR CAST(Fiyat AS TEXT) ILIKE @aranan
            ORDER BY PaketID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@aranan", "%" + aranan + "%");

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(komut))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvPaketler.DataSource = tablo;
                    }
                }
            }

            dgvPaketler.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvPaketler.AllowUserToAddRows = false;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtPaketAdi.Clear();
            txtSure.Clear();
            txtFiyat.Clear();
            txtAra.Clear();

            chkAktif.Checked = true;

            dgvPaketler.ClearSelection();

            PaketleriGetir();
        }
    }
}
