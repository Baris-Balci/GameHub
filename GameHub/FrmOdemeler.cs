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
    public partial class FrmOdemeler : Form
    {
        public FrmOdemeler()
        {
            InitializeComponent();
        }

        private void FrmOdemeler_Load(object sender, EventArgs e)
        {
            RezervasyonlariComboBoxaGetir();
            SatislariComboBoxaGetir();
            OdemeleriGetir();

            cmbYontem.Items.Clear();
            cmbYontem.Items.Add("Nakit");
            cmbYontem.Items.Add("Kart");

            cmbDurum.Items.Clear();
            cmbDurum.Items.Add("Bekliyor");
            cmbDurum.Items.Add("Tamamlandı");
            cmbDurum.Items.Add("Başarısız");
            cmbDurum.Items.Add("İade Edildi");

            cmbYontem.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;

            dtpTarih.Format = DateTimePickerFormat.Custom;
            dtpTarih.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpTarih.ShowUpDown = true;
        }
        private void RezervasyonlariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT RezervasyonID
            FROM Rezervasyonlar
            ORDER BY RezervasyonID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu =
                           komut.ExecuteReader())
                    {
                        cmbRezervasyon.Items.Clear();

                        while (okuyucu.Read())
                        {
                            int id = Convert.ToInt32(
                                okuyucu["RezervasyonID"]);

                            cmbRezervasyon.Items.Add(
                                new KeyValuePair<int, string>(
                                    id, "Rezervasyon " + id));
                        }
                    }
                }
            }

            cmbRezervasyon.DisplayMember = "Value";
            cmbRezervasyon.ValueMember = "Key";
            cmbRezervasyon.SelectedIndex = -1;
        }
        private void SatislariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT SatisID, SatisTarihi
            FROM Satislar
            ORDER BY SatisID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu =
                           komut.ExecuteReader())
                    {
                        cmbSatis.Items.Clear();

                        while (okuyucu.Read())
                        {
                            int id = Convert.ToInt32(
                                okuyucu["SatisID"]);

                            string tarih = Convert.ToDateTime(
                                okuyucu["SatisTarihi"])
                                .ToString("dd.MM.yyyy HH:mm");

                            cmbSatis.Items.Add(
                                new KeyValuePair<int, string>(
                                    id, id + " - " + tarih));
                        }
                    }
                }
            }

            cmbSatis.DisplayMember = "Value";
            cmbSatis.ValueMember = "Key";
            cmbSatis.SelectedIndex = -1;
        }

        private void OdemeleriGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                o.OdemeID,
                o.RezervasyonID,
                o.SatisID,
                CASE
                    WHEN o.RezervasyonID IS NOT NULL
                        THEN 'Rezervasyon'
                    ELSE 'Ürün Satışı'
                END AS OdemeTuru,
                o.OdemeTutari,
                o.OdemeYontemi,
                o.OdemeTarihi,
                o.Durum
            FROM Odemeler o
            ORDER BY o.OdemeID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvOdemeler.DataSource = tablo;
                }
            }

            dgvOdemeler.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOdemeler.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvOdemeler.AllowUserToAddRows = false;
            dgvOdemeler.ReadOnly = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Rezervasyon veya ürün satışından yalnızca biri seçilmeli.
            bool rezervasyonSecildi = cmbRezervasyon.SelectedItem != null;
            bool satisSecildi = cmbSatis.SelectedItem != null;

            if (rezervasyonSecildi == satisSecildi)
            {
                MessageBox.Show(
                    "Lütfen yalnızca bir rezervasyon veya ürün satışı seçin.");
                return;
            }

            if (!decimal.TryParse(txtTutar.Text, out decimal tutar) ||
                tutar < 0)
            {
                MessageBox.Show("Geçerli ve negatif olmayan bir ödeme tutarı girin.");
                return;
            }

            if (cmbYontem.SelectedItem == null ||
                cmbDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ödeme yöntemi ve durumunu seçin.");
                return;
            }

            int? rezervasyonID = null;
            int? satisID = null;

            if (rezervasyonSecildi)
            {
                rezervasyonID =
                    ((KeyValuePair<int, string>)cmbRezervasyon.SelectedItem).Key;
            }
            else
            {
                satisID =
                    ((KeyValuePair<int, string>)cmbSatis.SelectedItem).Key;
            }

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO Odemeler
            (RezervasyonID, SatisID, OdemeTutari,
             OdemeYontemi, OdemeTarihi, Durum)
            VALUES
            (@rezervasyonID, @satisID, @tutar,
             @yontem, @tarih, @durum)";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@rezervasyonID",
                        rezervasyonID.HasValue
                            ? (object)rezervasyonID.Value
                            : DBNull.Value);

                    komut.Parameters.AddWithValue(
                        "@satisID",
                        satisID.HasValue
                            ? (object)satisID.Value
                            : DBNull.Value);

                    komut.Parameters.AddWithValue("@tutar", tutar);
                    komut.Parameters.AddWithValue(
                        "@yontem", cmbYontem.SelectedItem.ToString());
                    komut.Parameters.AddWithValue(
                        "@tarih", dtpTarih.Value);
                    komut.Parameters.AddWithValue(
                        "@durum", cmbDurum.SelectedItem.ToString());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Ödeme başarıyla eklendi.");

            OdemeleriGetir();
            Temizle();
        }
        private void Temizle()
        {
            cmbRezervasyon.SelectedIndex = -1;
            cmbSatis.SelectedIndex = -1;

            txtTutar.Clear();

            cmbYontem.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;

            dtpTarih.Value = DateTime.Now;

            txtAra.Clear();

            dgvOdemeler.ClearSelection();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvOdemeler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek bir ödeme seçin.");
                return;
            }

            bool rezervasyonSecildi = cmbRezervasyon.SelectedItem != null;
            bool satisSecildi = cmbSatis.SelectedItem != null;

            if (rezervasyonSecildi == satisSecildi)
            {
                MessageBox.Show(
                    "Lütfen yalnızca bir rezervasyon veya ürün satışı seçin.");
                return;
            }

            if (!decimal.TryParse(txtTutar.Text, out decimal tutar) ||
                tutar < 0)
            {
                MessageBox.Show("Geçerli ve negatif olmayan bir ödeme tutarı girin.");
                return;
            }

            if (cmbYontem.SelectedItem == null ||
                cmbDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ödeme yöntemi ve durumunu seçin.");
                return;
            }

            int odemeID = Convert.ToInt32(
                dgvOdemeler.CurrentRow.Cells["OdemeID"].Value);

            int? rezervasyonID = null;
            int? satisID = null;

            if (rezervasyonSecildi)
            {
                rezervasyonID =
                    ((KeyValuePair<int, string>)cmbRezervasyon.SelectedItem).Key;
            }
            else
            {
                satisID =
                    ((KeyValuePair<int, string>)cmbSatis.SelectedItem).Key;
            }

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Odemeler
            SET
                RezervasyonID = @rezervasyonID,
                SatisID = @satisID,
                OdemeTutari = @tutar,
                OdemeYontemi = @yontem,
                OdemeTarihi = @tarih,
                Durum = @durum
            WHERE OdemeID = @odemeID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@rezervasyonID",
                        rezervasyonID.HasValue
                            ? (object)rezervasyonID.Value
                            : DBNull.Value);

                    komut.Parameters.AddWithValue(
                        "@satisID",
                        satisID.HasValue
                            ? (object)satisID.Value
                            : DBNull.Value);

                    komut.Parameters.AddWithValue("@tutar", tutar);
                    komut.Parameters.AddWithValue(
                        "@yontem", cmbYontem.SelectedItem.ToString());
                    komut.Parameters.AddWithValue(
                        "@tarih", dtpTarih.Value);
                    komut.Parameters.AddWithValue(
                        "@durum", cmbDurum.SelectedItem.ToString());
                    komut.Parameters.AddWithValue("@odemeID", odemeID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Ödeme başarıyla güncellendi.");

            OdemeleriGetir();
            Temizle();
        }
        private void dgvOdemeler_CellClick(
    object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir =
                dgvOdemeler.Rows[e.RowIndex];

            // Rezervasyon seçimini kontrol et.
            if (satir.Cells["RezervasyonID"].Value == DBNull.Value)
            {
                cmbRezervasyon.SelectedIndex = -1;
            }
            else
            {
                int rezervasyonID =
                    Convert.ToInt32(satir.Cells["RezervasyonID"].Value);

                for (int i = 0; i < cmbRezervasyon.Items.Count; i++)
                {
                    KeyValuePair<int, string> rezervasyon =
                        (KeyValuePair<int, string>)cmbRezervasyon.Items[i];

                    if (rezervasyon.Key == rezervasyonID)
                    {
                        cmbRezervasyon.SelectedIndex = i;
                        break;
                    }
                }
            }

            // Ürün satışını kontrol et.
            if (satir.Cells["SatisID"].Value == DBNull.Value)
            {
                cmbSatis.SelectedIndex = -1;
            }
            else
            {
                int satisID =
                    Convert.ToInt32(satir.Cells["SatisID"].Value);

                for (int i = 0; i < cmbSatis.Items.Count; i++)
                {
                    KeyValuePair<int, string> satis =
                        (KeyValuePair<int, string>)cmbSatis.Items[i];

                    if (satis.Key == satisID)
                    {
                        cmbSatis.SelectedIndex = i;
                        break;
                    }
                }
            }

            txtTutar.Text =
                satir.Cells["OdemeTutari"].Value.ToString();

            cmbYontem.SelectedItem =
                satir.Cells["OdemeYontemi"].Value.ToString();

            cmbDurum.SelectedItem =
                satir.Cells["Durum"].Value.ToString();

            dtpTarih.Value =
                Convert.ToDateTime(satir.Cells["OdemeTarihi"].Value);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvOdemeler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek bir ödeme seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili ödeme kaydını silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            int odemeID = Convert.ToInt32(
                dgvOdemeler.CurrentRow.Cells["OdemeID"].Value);

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            DELETE FROM Odemeler
            WHERE OdemeID = @odemeID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@odemeID", odemeID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Ödeme kaydı başarıyla silindi.");

            OdemeleriGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                o.OdemeID,
                o.RezervasyonID,
                o.SatisID,
                CASE
                    WHEN o.RezervasyonID IS NOT NULL
                        THEN 'Rezervasyon'
                    ELSE 'Ürün Satışı'
                END AS OdemeTuru,
                o.OdemeTutari,
                o.OdemeYontemi,
                o.OdemeTarihi,
                o.Durum
            FROM Odemeler o
            WHERE
                CAST(o.OdemeID AS TEXT) ILIKE @arama
                OR CAST(o.RezervasyonID AS TEXT) ILIKE @arama
                OR CAST(o.SatisID AS TEXT) ILIKE @arama
                OR CAST(o.OdemeTutari AS TEXT) ILIKE @arama
                OR o.OdemeYontemi ILIKE @arama
                OR o.Durum ILIKE @arama
                OR CASE
                    WHEN o.RezervasyonID IS NOT NULL
                        THEN 'Rezervasyon'
                    ELSE 'Ürün Satışı'
                   END ILIKE @arama
            ORDER BY o.OdemeID";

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

                    dgvOdemeler.DataSource = tablo;
                }
            }

            dgvOdemeler.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOdemeler.AllowUserToAddRows = false;
            dgvOdemeler.ReadOnly = true;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();

            RezervasyonlariComboBoxaGetir();
            SatislariComboBoxaGetir();

            OdemeleriGetir();
        }
    }
}
