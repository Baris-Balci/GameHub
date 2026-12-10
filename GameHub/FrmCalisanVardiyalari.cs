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
    public partial class FrmCalisanVardiyalari : Form
    {
        public FrmCalisanVardiyalari()
        {
            InitializeComponent();
        }

        private void FrmCalisanVardiyalari_Load(object sender, EventArgs e)
        {
            CalisanlariComboBoxaGetir();
            VardiyalariComboBoxaGetir();
            CalisanVardiyalariniGetir();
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

                    using (NpgsqlDataReader okuyucu =
                           komut.ExecuteReader())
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
        private void VardiyalariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT VardiyaID, VardiyaAdi
            FROM Vardiyalar
            ORDER BY VardiyaAdi";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu =
                           komut.ExecuteReader())
                    {
                        cmbVardiya.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbVardiya.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["VardiyaID"]),
                                    okuyucu["VardiyaAdi"].ToString()
                                ));
                        }
                    }
                }
            }

            cmbVardiya.DisplayMember = "Value";
            cmbVardiya.ValueMember = "Key";
            cmbVardiya.SelectedIndex = -1;
        }
        private void CalisanVardiyalariniGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                cv.CalisanVardiyaID,
                cv.CalisanID,
                c.Ad || ' ' || c.Soyad AS Calisan,
                cv.VardiyaID,
                v.VardiyaAdi,
                cv.Tarih
            FROM CalisanVardiyalari cv
            INNER JOIN Calisanlar c
                ON cv.CalisanID = c.CalisanID
            INNER JOIN Vardiyalar v
                ON cv.VardiyaID = v.VardiyaID
            ORDER BY cv.Tarih DESC, cv.CalisanVardiyaID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvCalisanVardiyalari.DataSource = tablo;
                }
            }

            dgvCalisanVardiyalari.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvCalisanVardiyalari.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvCalisanVardiyalari.AllowUserToAddRows = false;
            dgvCalisanVardiyalari.ReadOnly = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbCalisan.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir çalışan seçin.");
                return;
            }

            if (cmbVardiya.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir vardiya seçin.");
                return;
            }

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            int vardiyaID =
                ((KeyValuePair<int, string>)cmbVardiya.SelectedItem).Key;

            DateTime tarih = dtpTarih.Value.Date;

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                baglanti.Open();

                // Aynı çalışana aynı tarihte aynı vardiyanın
                // ikinci kez atanmasını engelle.
                string kontrolSorgusu = @"
            SELECT COUNT(*)
            FROM CalisanVardiyalari
            WHERE CalisanID = @calisanID
              AND VardiyaID = @vardiyaID
              AND Tarih = @tarih";

                using (NpgsqlCommand kontrolKomutu =
                       new NpgsqlCommand(kontrolSorgusu, baglanti))
                {
                    kontrolKomutu.Parameters.AddWithValue(
                        "@calisanID", calisanID);

                    kontrolKomutu.Parameters.AddWithValue(
                        "@vardiyaID", vardiyaID);

                    kontrolKomutu.Parameters.AddWithValue(
                        "@tarih", tarih);

                    int kayitSayisi = Convert.ToInt32(
                        kontrolKomutu.ExecuteScalar());

                    if (kayitSayisi > 0)
                    {
                        MessageBox.Show(
                            "Bu çalışana aynı vardiya bu tarihte zaten atanmış.");
                        return;
                    }
                }

                string sorgu = @"
            INSERT INTO CalisanVardiyalari
            (CalisanID, VardiyaID, Tarih)
            VALUES
            (@calisanID, @vardiyaID, @tarih)";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@calisanID", calisanID);

                    komut.Parameters.AddWithValue(
                        "@vardiyaID", vardiyaID);

                    komut.Parameters.AddWithValue(
                        "@tarih", tarih);

                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Çalışana vardiya başarıyla atandı.");

            CalisanVardiyalariniGetir();
            Temizle();
        }
        private void Temizle()
        {
            cmbCalisan.SelectedIndex = -1;
            cmbVardiya.SelectedIndex = -1;

            dtpTarih.Value = DateTime.Today;

            dgvCalisanVardiyalari.ClearSelection();
        }
        private void dgvCalisanVardiyalari_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir =
                dgvCalisanVardiyalari.Rows[e.RowIndex];

            int calisanID =
                Convert.ToInt32(satir.Cells["CalisanID"].Value);

            int vardiyaID =
                Convert.ToInt32(satir.Cells["VardiyaID"].Value);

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

            for (int i = 0; i < cmbVardiya.Items.Count; i++)
            {
                KeyValuePair<int, string> vardiya =
                    (KeyValuePair<int, string>)cmbVardiya.Items[i];

                if (vardiya.Key == vardiyaID)
                {
                    cmbVardiya.SelectedIndex = i;
                    break;
                }
            }

            DateOnly tarih =
    (DateOnly)satir.Cells["Tarih"].Value;

            dtpTarih.Value = tarih.ToDateTime(TimeOnly.MinValue);
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvCalisanVardiyalari.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek kaydı seçin.");
                return;
            }

            if (cmbCalisan.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir çalışan seçin.");
                return;
            }

            if (cmbVardiya.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir vardiya seçin.");
                return;
            }

            int kayitID = Convert.ToInt32(
                dgvCalisanVardiyalari.CurrentRow.Cells["CalisanVardiyaID"].Value);

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            int vardiyaID =
                ((KeyValuePair<int, string>)cmbVardiya.SelectedItem).Key;

            DateTime tarih = dtpTarih.Value.Date;

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                baglanti.Open();

                string kontrolSorgusu = @"
            SELECT COUNT(*)
            FROM CalisanVardiyalari
            WHERE CalisanID = @calisanID
              AND VardiyaID = @vardiyaID
              AND Tarih = @tarih
              AND CalisanVardiyaID <> @kayitID";

                using (NpgsqlCommand kontrolKomutu =
                       new NpgsqlCommand(kontrolSorgusu, baglanti))
                {
                    kontrolKomutu.Parameters.AddWithValue("@calisanID", calisanID);
                    kontrolKomutu.Parameters.AddWithValue("@vardiyaID", vardiyaID);
                    kontrolKomutu.Parameters.AddWithValue("@tarih", tarih);
                    kontrolKomutu.Parameters.AddWithValue("@kayitID", kayitID);

                    int kayitSayisi = Convert.ToInt32(
                        kontrolKomutu.ExecuteScalar());

                    if (kayitSayisi > 0)
                    {
                        MessageBox.Show(
                            "Bu çalışana aynı vardiya bu tarihte zaten atanmış.");
                        return;
                    }
                }

                string sorgu = @"
            UPDATE CalisanVardiyalari
            SET CalisanID = @calisanID,
                VardiyaID = @vardiyaID,
                Tarih = @tarih
            WHERE CalisanVardiyaID = @kayitID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@calisanID", calisanID);
                    komut.Parameters.AddWithValue("@vardiyaID", vardiyaID);
                    komut.Parameters.AddWithValue("@tarih", tarih);
                    komut.Parameters.AddWithValue("@kayitID", kayitID);

                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Vardiya ataması başarıyla güncellendi.");

            CalisanVardiyalariniGetir();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvCalisanVardiyalari.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek vardiya atamasını seçin.");
                return;
            }

            int kayitID = Convert.ToInt32(
                dgvCalisanVardiyalari.CurrentRow.Cells["CalisanVardiyaID"].Value);

            DialogResult cevap = MessageBox.Show(
                "Seçili vardiya atamasını silmek istiyor musunuz?",
                "Vardiya Ataması Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            DELETE FROM CalisanVardiyalari
            WHERE CalisanVardiyaID = @kayitID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kayitID", kayitID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Vardiya ataması başarıyla silindi.");

            CalisanVardiyalariniGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                cv.CalisanVardiyaID,
                cv.CalisanID,
                c.Ad || ' ' || c.Soyad AS Calisan,
                cv.VardiyaID,
                v.VardiyaAdi,
                cv.Tarih
            FROM CalisanVardiyalari cv
            INNER JOIN Calisanlar c
                ON cv.CalisanID = c.CalisanID
            INNER JOIN Vardiyalar v
                ON cv.VardiyaID = v.VardiyaID
            WHERE
                c.Ad ILIKE @aranan
                OR c.Soyad ILIKE @aranan
                OR v.VardiyaAdi ILIKE @aranan
            ORDER BY cv.Tarih DESC";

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

                    dgvCalisanVardiyalari.DataSource = tablo;
                }
            }

            dgvCalisanVardiyalari.ClearSelection();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            cmbCalisan.SelectedIndex = -1;
            cmbVardiya.SelectedIndex = -1;

            dtpTarih.Value = DateTime.Today;

            txtAra.Clear();

            dgvCalisanVardiyalari.ClearSelection();

            CalisanlariComboBoxaGetir();
            VardiyalariComboBoxaGetir();
            CalisanVardiyalariniGetir();
        }
    }
}
