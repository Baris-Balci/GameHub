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
    public partial class FrmKategoriler : Form
    {
        public FrmKategoriler()
        {
            InitializeComponent();
        }

        private void FrmKategoriler_Load(object sender, EventArgs e)
        {
            chkAktif.Checked = true;
            KategorileriGetir();
        }
        private void KategorileriGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                KategoriID,
                KategoriAdi,
                Aciklama,
                AktifMi
            FROM Kategoriler
            ORDER BY KategoriID";

                using (NpgsqlDataAdapter adapter =
                    new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvKategoriler.DataSource = tablo;
                }
            }

            dgvKategoriler.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvKategoriler.AllowUserToAddRows = false;
            dgvKategoriler.ReadOnly = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Kategori adının boş olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                MessageBox.Show("Lütfen kategori adını giriniz.");
                return;
            }

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO Kategoriler
            (KategoriAdi, Aciklama, AktifMi)
            VALUES
            (@kategoriAdi, @aciklama, @aktifMi)";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@kategoriAdi", txtKategoriAdi.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@aciklama",
                        string.IsNullOrWhiteSpace(txtAciklama.Text)
                            ? (object)DBNull.Value
                            : txtAciklama.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@aktifMi", chkAktif.Checked);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Kategori başarıyla eklendi.");

            KategorileriGetir();

            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            chkAktif.Checked = true;
        }
        private void dgvKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvKategoriler.Rows[e.RowIndex];

            txtKategoriAdi.Text = satir.Cells["KategoriAdi"].Value.ToString();

            txtAciklama.Text =
                satir.Cells["Aciklama"].Value == DBNull.Value
                ? ""
                : satir.Cells["Aciklama"].Value.ToString();

            chkAktif.Checked = Convert.ToBoolean(
                satir.Cells["AktifMi"].Value);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKategoriler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek kategoriyi seçiniz.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                MessageBox.Show("Kategori adı boş bırakılamaz.");
                return;
            }

            int kategoriID = Convert.ToInt32(
                dgvKategoriler.CurrentRow.Cells["KategoriID"].Value);

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Kategoriler
            SET KategoriAdi = @kategoriAdi,
                Aciklama = @aciklama,
                AktifMi = @aktifMi
            WHERE KategoriID = @kategoriID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@kategoriAdi", txtKategoriAdi.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@aciklama",
                        string.IsNullOrWhiteSpace(txtAciklama.Text)
                            ? (object)DBNull.Value
                            : txtAciklama.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@aktifMi", chkAktif.Checked);

                    komut.Parameters.AddWithValue("@kategoriID", kategoriID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Kategori başarıyla güncellendi.");

            KategorileriGetir();

            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            chkAktif.Checked = true;
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvKategoriler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek kategoriyi seçiniz.");
                return;
            }

            int kategoriID = Convert.ToInt32(
                dgvKategoriler.CurrentRow.Cells["KategoriID"].Value);

            DialogResult cevap = MessageBox.Show(
                "Seçili kategoriyi pasif hale getirmek istiyor musunuz?",
                "Kategori Pasifleştirme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Kategoriler
            SET AktifMi = FALSE
            WHERE KategoriID = @kategoriID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kategoriID", kategoriID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Kategori pasif hale getirildi.");

            KategorileriGetir();

            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            chkAktif.Checked = true;
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            string aranan = txtAra.Text.Trim();

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                KategoriID,
                KategoriAdi,
                Aciklama,
                AktifMi
            FROM Kategoriler
            WHERE KategoriAdi ILIKE @aranan
            ORDER BY KategoriID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@aranan", "%" + aranan + "%");

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(komut))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvKategoriler.DataSource = tablo;
                    }
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            txtAra.Clear();

            chkAktif.Checked = true;

            dgvKategoriler.ClearSelection();

            KategorileriGetir();
        }
    }
}
