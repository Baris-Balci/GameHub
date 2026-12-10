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
    public partial class FrmUrunler : Form
    {
        public FrmUrunler()
        {
            InitializeComponent();
        }

        private void FrmUrunler_Load(object sender, EventArgs e)
        {
            chkAktif.Checked = true;

            KategorileriComboBoxaGetir();
            UrunleriGetir();
        }
        private void KategorileriComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT KategoriID, KategoriAdi
            FROM Kategoriler
            WHERE AktifMi = TRUE
            ORDER BY KategoriAdi";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbKategori.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbKategori.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["KategoriID"]),
                                    okuyucu["KategoriAdi"].ToString()
                                )
                            );
                        }
                    }
                }
            }

            cmbKategori.DisplayMember = "Value";
            cmbKategori.ValueMember = "Key";
            cmbKategori.SelectedIndex = -1;
        }
        private void UrunleriGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                u.UrunID,
                u.KategoriID,
                k.KategoriAdi,
                u.UrunAdi,
                u.SatisFiyati,
                u.StokMiktari,
                u.AktifMi
            FROM Urunler u
            INNER JOIN Kategoriler k
                ON u.KategoriID = k.KategoriID
            ORDER BY u.UrunID";

                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvUrunler.DataSource = tablo;
                }
            }

            dgvUrunler.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvUrunler.AllowUserToAddRows = false;
            dgvUrunler.ReadOnly = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbKategori.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir kategori seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text))
            {
                MessageBox.Show("Lütfen ürün adını girin.");
                return;
            }

            if (!decimal.TryParse(txtFiyat.Text, out decimal fiyat) || fiyat < 0)
            {
                MessageBox.Show("Lütfen geçerli ve negatif olmayan bir fiyat girin.");
                return;
            }

            if (!int.TryParse(txtStok.Text, out int stok) || stok < 0)
            {
                MessageBox.Show("Lütfen geçerli ve negatif olmayan bir stok miktarı girin.");
                return;
            }

            int kategoriID =
                ((KeyValuePair<int, string>)cmbKategori.SelectedItem).Key;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO Urunler
            (KategoriID, UrunAdi, SatisFiyati, StokMiktari, AktifMi)
            VALUES
            (@kategoriID, @urunAdi, @fiyat, @stok, @aktifMi)";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kategoriID", kategoriID);
                    komut.Parameters.AddWithValue("@urunAdi", txtUrunAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@fiyat", fiyat);
                    komut.Parameters.AddWithValue("@stok", stok);
                    komut.Parameters.AddWithValue("@aktifMi", chkAktif.Checked);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Ürün başarıyla kaydedildi.");

            UrunleriGetir();
            Temizle();
        }
        private void Temizle()
        {
            cmbKategori.SelectedIndex = -1;
            txtUrunAdi.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
            chkAktif.Checked = true;
            dgvUrunler.ClearSelection();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek ürünü seçin.");
                return;
            }

            if (cmbKategori.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir kategori seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text))
            {
                MessageBox.Show("Lütfen ürün adını girin.");
                return;
            }

            if (!decimal.TryParse(txtFiyat.Text, out decimal fiyat) || fiyat < 0)
            {
                MessageBox.Show("Geçerli ve negatif olmayan bir fiyat girin.");
                return;
            }

            if (!int.TryParse(txtStok.Text, out int stok) || stok < 0)
            {
                MessageBox.Show("Geçerli ve negatif olmayan bir stok miktarı girin.");
                return;
            }

            int urunID = Convert.ToInt32(
                dgvUrunler.CurrentRow.Cells["UrunID"].Value);

            int kategoriID =
                ((KeyValuePair<int, string>)cmbKategori.SelectedItem).Key;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Urunler
            SET KategoriID = @kategoriID,
                UrunAdi = @urunAdi,
                SatisFiyati = @fiyat,
                StokMiktari = @stok,
                AktifMi = @aktifMi
            WHERE UrunID = @urunID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kategoriID", kategoriID);
                    komut.Parameters.AddWithValue("@urunAdi", txtUrunAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@fiyat", fiyat);
                    komut.Parameters.AddWithValue("@stok", stok);
                    komut.Parameters.AddWithValue("@aktifMi", chkAktif.Checked);
                    komut.Parameters.AddWithValue("@urunID", urunID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Ürün başarıyla güncellendi.");

            UrunleriGetir();
            Temizle();
        }
        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvUrunler.Rows[e.RowIndex];

            txtUrunAdi.Text = satir.Cells["UrunAdi"].Value.ToString();
            txtFiyat.Text = satir.Cells["SatisFiyati"].Value.ToString();
            txtStok.Text = satir.Cells["StokMiktari"].Value.ToString();

            chkAktif.Checked = Convert.ToBoolean(
                satir.Cells["AktifMi"].Value);

            int kategoriID = Convert.ToInt32(
                satir.Cells["KategoriID"].Value);

            for (int i = 0; i < cmbKategori.Items.Count; i++)
            {
                KeyValuePair<int, string> kategori =
                    (KeyValuePair<int, string>)cmbKategori.Items[i];

                if (kategori.Key == kategoriID)
                {
                    cmbKategori.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen pasif hâle getirilecek ürünü seçin.");
                return;
            }

            int urunID = Convert.ToInt32(
                dgvUrunler.CurrentRow.Cells["UrunID"].Value);

            DialogResult cevap = MessageBox.Show(
                "Seçili ürünü pasif hâle getirmek istiyor musunuz?",
                "Ürün Pasifleştirme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Urunler
            SET AktifMi = FALSE
            WHERE UrunID = @urunID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@urunID", urunID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Ürün pasif hâle getirildi.");

            UrunleriGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                u.UrunID,
                u.KategoriID,
                k.KategoriAdi,
                u.UrunAdi,
                u.SatisFiyati,
                u.StokMiktari,
                u.AktifMi
            FROM Urunler u
            INNER JOIN Kategoriler k ON u.KategoriID = k.KategoriID
            WHERE u.UrunAdi ILIKE @aranan
               OR k.KategoriAdi ILIKE @aranan
            ORDER BY u.UrunID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@aranan", "%" + txtAra.Text.Trim() + "%");

                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvUrunler.DataSource = tablo;
                }
            }

            dgvUrunler.ClearSelection();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            cmbKategori.SelectedIndex = -1;
            txtUrunAdi.Clear();
            txtFiyat.Clear();
            txtStok.Clear();
            chkAktif.Checked = true;
            txtAra.Clear();

            dgvUrunler.ClearSelection();

            KategorileriComboBoxaGetir();
            UrunleriGetir();
        }
    }
}
