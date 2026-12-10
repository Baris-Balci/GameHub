using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GameHub
{
    public partial class FrmCalisanlar : Form
    {
        public FrmCalisanlar()
        {
            InitializeComponent();
        }

        private void FrmCalisanlar_Load(object sender, EventArgs e)
        {
            chkAktif.Checked = true;
            CalisanlariGetir();
        }
        private void CalisanlariGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                CalisanID,
                Ad,
                Soyad,
                Telefon,
                Gorev,
                IseBaslamaTarihi,
                AktifMi
            FROM Calisanlar
            ORDER BY CalisanID";

                using (NpgsqlDataAdapter adapter =
                       new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);
                    dgvCalisanlar.DataSource = tablo;
                }
            }

            dgvCalisanlar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCalisanlar.AllowUserToAddRows = false;
            dgvCalisanlar.ReadOnly = true;
            dgvCalisanlar.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Lütfen çalışan adını girin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen çalışan soyadını girin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtGorev.Text))
            {
                MessageBox.Show("Lütfen çalışanın görevini girin.");
                return;
            }

            if (dtpIseBaslama.Value.Date > DateTime.Today)
            {
                MessageBox.Show("İşe başlama tarihi gelecek bir tarih olamaz.");
                return;
            }

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO Calisanlar
            (Ad, Soyad, Telefon, Gorev, IseBaslamaTarihi, AktifMi)
            VALUES
            (@ad, @soyad, @telefon, @gorev, @tarih, @aktifMi)";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                    komut.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@telefon",
                        string.IsNullOrWhiteSpace(txtTelefon.Text)
                            ? (object)DBNull.Value
                            : txtTelefon.Text.Trim());

                    komut.Parameters.AddWithValue("@gorev", txtGorev.Text.Trim());
                    komut.Parameters.AddWithValue("@tarih", dtpIseBaslama.Value.Date);
                    komut.Parameters.AddWithValue("@aktifMi", chkAktif.Checked);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Çalışan başarıyla kaydedildi.");

            CalisanlariGetir();
            Temizle();
        }
        private void Temizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtGorev.Clear();
            dtpIseBaslama.Value = DateTime.Today;
            chkAktif.Checked = true;
            dgvCalisanlar.ClearSelection();
        }
        private void dgvCalisanlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvCalisanlar.Rows[e.RowIndex];

            txtAd.Text = satir.Cells["Ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["Soyad"].Value.ToString();

            txtTelefon.Text = satir.Cells["Telefon"].Value == DBNull.Value
                ? ""
                : satir.Cells["Telefon"].Value.ToString();

            txtGorev.Text = satir.Cells["Gorev"].Value.ToString();

            dtpIseBaslama.Value = ((DateOnly)
    satir.Cells["IseBaslamaTarihi"].Value).ToDateTime(TimeOnly.MinValue);

            chkAktif.Checked = Convert.ToBoolean(
                satir.Cells["AktifMi"].Value);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvCalisanlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek çalışanı seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtGorev.Text))
            {
                MessageBox.Show("Ad, soyad ve görev alanları boş bırakılamaz.");
                return;
            }

            int calisanID = Convert.ToInt32(
                dgvCalisanlar.CurrentRow.Cells["CalisanID"].Value);

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Calisanlar
            SET Ad = @ad,
                Soyad = @soyad,
                Telefon = @telefon,
                Gorev = @gorev,
                IseBaslamaTarihi = @tarih,
                AktifMi = @aktifMi
            WHERE CalisanID = @calisanID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                    komut.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@telefon",
                        string.IsNullOrWhiteSpace(txtTelefon.Text)
                            ? (object)DBNull.Value
                            : txtTelefon.Text.Trim());

                    komut.Parameters.AddWithValue("@gorev", txtGorev.Text.Trim());
                    komut.Parameters.AddWithValue("@tarih", dtpIseBaslama.Value.Date);
                    komut.Parameters.AddWithValue("@aktifMi", chkAktif.Checked);
                    komut.Parameters.AddWithValue("@calisanID", calisanID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Çalışan başarıyla güncellendi.");

            CalisanlariGetir();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvCalisanlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen pasifleştirilecek çalışanı seçin.");
                return;
            }

            int calisanID = Convert.ToInt32(
                dgvCalisanlar.CurrentRow.Cells["CalisanID"].Value);

            DialogResult cevap = MessageBox.Show(
                "Seçili çalışanı pasifleştirmek istiyor musunuz?",
                "Çalışan Pasifleştirme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Calisanlar
            SET AktifMi = FALSE
            WHERE CalisanID = @calisanID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@calisanID", calisanID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Çalışan pasifleştirildi.");

            CalisanlariGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                CalisanID,
                Ad,
                Soyad,
                Telefon,
                Gorev,
                IseBaslamaTarihi,
                AktifMi
            FROM Calisanlar
            WHERE Ad ILIKE @aranan
               OR Soyad ILIKE @aranan
               OR Telefon ILIKE @aranan
               OR Gorev ILIKE @aranan
            ORDER BY CalisanID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@aranan", "%" + txtAra.Text.Trim() + "%");

                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvCalisanlar.DataSource = tablo;
                }
            }

            dgvCalisanlar.ClearSelection();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtGorev.Clear();

            dtpIseBaslama.Value = DateTime.Today;
            chkAktif.Checked = true;

            txtAra.Clear();
            dgvCalisanlar.ClearSelection();

            CalisanlariGetir();
        }
    }
}
