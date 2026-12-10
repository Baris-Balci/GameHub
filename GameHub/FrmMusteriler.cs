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
    public partial class FrmMusteriler : Form
    {
        public FrmMusteriler()
        {
            InitializeComponent();
            MusterileriGetir();
        }


        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string eposta = txtEposta.Text.Trim();

            if (ad == "" || soyad == "")
            {
                MessageBox.Show("Lütfen ad ve soyad giriniz.");
                return;
            }

            if (telefon == "" && eposta == "")
            {
                MessageBox.Show("Telefon veya e-posta bilgilerinden en az biri girilmelidir.");
                return;
            }

            try
            {
                Veritabani vt = new Veritabani();

                using (var baglanti = vt.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"INSERT INTO Musteriler
                            (Ad, Soyad, Telefon, Eposta)
                            VALUES (@ad, @soyad, @telefon, @eposta)";

                    using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("ad", ad);
                        komut.Parameters.AddWithValue("soyad", soyad);
                        komut.Parameters.AddWithValue("telefon",
                            telefon == "" ? DBNull.Value : telefon);
                        komut.Parameters.AddWithValue("eposta",
                            eposta == "" ? DBNull.Value : eposta);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Müşteri başarıyla kaydedildi.");

                MusterileriGetir();

                txtAd.Clear();
                txtSoyad.Clear();
                txtTelefon.Clear();
                txtEposta.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message);
            }
        }



        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek müşteriyi seçiniz.");
                return;
            }

            int musteriID = Convert.ToInt32(
                dgvMusteriler.CurrentRow.Cells["MusteriID"].Value);

            DialogResult cevap = MessageBox.Show(
                "Seçili müşteriyi pasif yapmak istiyor musunuz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                try
                {
                    Veritabani vt = new Veritabani();

                    using (var baglanti = vt.BaglantiOlustur())
                    {
                        baglanti.Open();

                        string sorgu = @"UPDATE Musteriler
                                 SET AktifMi = FALSE
                                 WHERE MusteriID = @id";

                        using (NpgsqlCommand komut =
                               new NpgsqlCommand(sorgu, baglanti))
                        {
                            komut.Parameters.AddWithValue("id", musteriID);
                            komut.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Müşteri pasif hâle getirildi.");

                    MusterileriGetir();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme sırasında hata oluştu: " + ex.Message);
                }
            }
        }



        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvMusteriler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek müşteriyi seçiniz.");
                return;
            }

            int musteriID = Convert.ToInt32(
                dgvMusteriler.CurrentRow.Cells["MusteriID"].Value);

            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string eposta = txtEposta.Text.Trim();

            if (ad == "" || soyad == "")
            {
                MessageBox.Show("Ad ve soyad boş bırakılamaz.");
                return;
            }

            if (telefon == "" && eposta == "")
            {
                MessageBox.Show("Telefon veya e-posta bilgilerinden en az biri girilmelidir.");
                return;
            }

            try
            {
                Veritabani vt = new Veritabani();

                using (var baglanti = vt.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"UPDATE Musteriler
                             SET Ad = @ad,
                                 Soyad = @soyad,
                                 Telefon = @telefon,
                                 Eposta = @eposta
                             WHERE MusteriID = @id";

                    using (NpgsqlCommand komut =
                           new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("ad", ad);
                        komut.Parameters.AddWithValue("soyad", soyad);
                        komut.Parameters.AddWithValue("telefon",
                            telefon == "" ? DBNull.Value : telefon);
                        komut.Parameters.AddWithValue("eposta",
                            eposta == "" ? DBNull.Value : eposta);
                        komut.Parameters.AddWithValue("id", musteriID);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Müşteri bilgileri güncellendi.");

                MusterileriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + ex.Message);
            }
        }


        private void btnAra_Click(object sender, EventArgs e)
        {
            string aranan = txtAra.Text.Trim();

            if (aranan == "")
            {
                MessageBox.Show("Lütfen aramak istediğiniz müşteriyi yazınız.");
                MusterileriGetir();
                return;
            }

            try
            {
                Veritabani vt = new Veritabani();

                using (var baglanti = vt.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT
                                MusteriID,
                                Ad,
                                Soyad,
                                Telefon,
                                Eposta,
                                KayitTarihi,
                                AktifMi
                             FROM Musteriler
                             WHERE AktifMi = TRUE
                             AND (Ad ILIKE @aranan
                                  OR Soyad ILIKE @aranan
                                  OR Telefon ILIKE @aranan)
                             ORDER BY MusteriID";

                    using (NpgsqlDataAdapter da =
                           new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        da.SelectCommand.Parameters.AddWithValue(
                            "aranan", "%" + aranan + "%");

                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvMusteriler.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Aranan müşteri bulunamadı.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Arama sırasında hata oluştu: " + ex.Message);
            }
        }

        private void dgvMusteriler_CellContentClick(object sender, DataGridViewCellEventArgs e)
{
    if (e.RowIndex >= 0)
    {
        txtAd.Text = dgvMusteriler.Rows[e.RowIndex].Cells["Ad"].Value.ToString();
        txtSoyad.Text = dgvMusteriler.Rows[e.RowIndex].Cells["Soyad"].Value.ToString();
        txtTelefon.Text = dgvMusteriler.Rows[e.RowIndex].Cells["Telefon"].Value.ToString();
        txtEposta.Text = dgvMusteriler.Rows[e.RowIndex].Cells["Eposta"].Value.ToString();
    }
}
        private void MusterileriGetir()
        {
            try
            {
                Veritabani vt = new Veritabani();

                using (var baglanti = vt.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"SELECT
                                MusteriID,
                                Ad,
                                Soyad,
                                Telefon,
                                Eposta,
                                KayitTarihi,
                                AktifMi
                                FROM Musteriler
                                WHERE AktifMi = TRUE
                                ORDER BY MusteriID";

                    using (NpgsqlDataAdapter da =
                           new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvMusteriler.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteriler yüklenirken hata oluştu: " + ex.Message);
            }
        }


    }
}
