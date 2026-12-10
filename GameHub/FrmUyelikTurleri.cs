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
    public partial class FrmUyelikTurleri : Form
    {
        public FrmUyelikTurleri()
        {
            InitializeComponent();
        }

        private void FrmUyelikTurleri_Load(object sender, EventArgs e)
        {
            chkAktif.Checked = true;
            UyelikTurleriniGetir();
        }
        private void UyelikTurleriniGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                UyelikTuruID,
                UyelikAdi,
                Aciklama,
                AylikUcret,
                AktifMi
            FROM UyelikTurleri
            ORDER BY UyelikTuruID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvUyelikTurleri.DataSource = tablo;
                }
            }

            dgvUyelikTurleri.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvUyelikTurleri.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvUyelikTurleri.AllowUserToAddRows = false;
            dgvUyelikTurleri.ReadOnly = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUyelikAdi.Text))
            {
                MessageBox.Show("Lütfen üyelik adı girin.");
                return;
            }

            if (!decimal.TryParse(txtAylikUcret.Text, out decimal aylikUcret)
                || aylikUcret < 0)
            {
                MessageBox.Show("Lütfen geçerli ve negatif olmayan bir aylık ücret girin.");
                return;
            }

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO UyelikTurleri
            (UyelikAdi, Aciklama, AylikUcret, AktifMi)
            VALUES
            (@uyelikAdi, @aciklama, @aylikUcret, @aktifMi)";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@uyelikAdi", txtUyelikAdi.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@aciklama",
                        string.IsNullOrWhiteSpace(txtAciklama.Text)
                            ? DBNull.Value
                            : txtAciklama.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@aylikUcret", aylikUcret);

                    komut.Parameters.AddWithValue(
                        "@aktifMi", chkAktif.Checked);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Üyelik türü başarıyla kaydedildi.");

            UyelikTurleriniGetir();
            Temizle();
        }
        private void Temizle()
        {
            txtUyelikAdi.Clear();
            txtAciklama.Clear();
            txtAylikUcret.Clear();

            chkAktif.Checked = true;

            dgvUyelikTurleri.ClearSelection();
        }
        private void dgvUyelikTurleri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvUyelikTurleri.Rows[e.RowIndex];

            txtUyelikAdi.Text = satir.Cells["UyelikAdi"].Value.ToString();

            txtAciklama.Text =
                satir.Cells["Aciklama"].Value == DBNull.Value
                    ? ""
                    : satir.Cells["Aciklama"].Value.ToString();

            txtAylikUcret.Text = satir.Cells["AylikUcret"].Value.ToString();

            chkAktif.Checked = Convert.ToBoolean(
                satir.Cells["AktifMi"].Value);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvUyelikTurleri.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek üyelik türünü seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUyelikAdi.Text))
            {
                MessageBox.Show("Lütfen üyelik adı girin.");
                return;
            }

            if (!decimal.TryParse(txtAylikUcret.Text, out decimal aylikUcret)
                || aylikUcret < 0)
            {
                MessageBox.Show("Lütfen geçerli ve negatif olmayan bir aylık ücret girin.");
                return;
            }

            int uyelikTuruID = Convert.ToInt32(
                dgvUyelikTurleri.CurrentRow.Cells["UyelikTuruID"].Value);

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE UyelikTurleri
            SET UyelikAdi = @uyelikAdi,
                Aciklama = @aciklama,
                AylikUcret = @aylikUcret,
                AktifMi = @aktifMi
            WHERE UyelikTuruID = @uyelikTuruID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@uyelikAdi", txtUyelikAdi.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@aciklama",
                        string.IsNullOrWhiteSpace(txtAciklama.Text)
                            ? DBNull.Value
                            : txtAciklama.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@aylikUcret", aylikUcret);

                    komut.Parameters.AddWithValue(
                        "@aktifMi", chkAktif.Checked);

                    komut.Parameters.AddWithValue(
                        "@uyelikTuruID", uyelikTuruID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Üyelik türü başarıyla güncellendi.");

            UyelikTurleriniGetir();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvUyelikTurleri.CurrentRow == null)
            {
                MessageBox.Show("Lütfen pasif hale getirilecek üyelik türünü seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili üyelik türünü pasif hale getirmek istiyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            int uyelikTuruID = Convert.ToInt32(
                dgvUyelikTurleri.CurrentRow.Cells["UyelikTuruID"].Value);

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE UyelikTurleri
            SET AktifMi = FALSE
            WHERE UyelikTuruID = @uyelikTuruID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@uyelikTuruID", uyelikTuruID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Üyelik türü pasif hale getirildi.");

            UyelikTurleriniGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                UyelikTuruID,
                UyelikAdi,
                Aciklama,
                AylikUcret,
                AktifMi
            FROM UyelikTurleri
            WHERE UyelikAdi ILIKE @aranan
            ORDER BY UyelikTuruID";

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

                    dgvUyelikTurleri.DataSource = tablo;
                }
            }

            dgvUyelikTurleri.ClearSelection();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtUyelikAdi.Clear();
            txtAciklama.Clear();
            txtAylikUcret.Clear();
            txtAra.Clear();

            chkAktif.Checked = true;

            dgvUyelikTurleri.ClearSelection();

            UyelikTurleriniGetir();
        }
    }
}
