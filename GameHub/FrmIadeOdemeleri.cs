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
    public partial class FrmIadeOdemeleri : Form
    {
        public FrmIadeOdemeleri()
        {
            InitializeComponent();
        }

        private void FrmIadeOdemeleri_Load(object sender, EventArgs e)
        {
            OdemeleriComboBoxaGetir();
            CalisanlariComboBoxaGetir();

            dtpIadeTarihi.Format = DateTimePickerFormat.Custom;
            dtpIadeTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpIadeTarihi.ShowUpDown = true;

            IadeOdemeleriniGetir();
        }
        private void OdemeleriComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                o.OdemeID,
                o.OdemeTutari,
                o.OdemeYontemi,
                o.OdemeTarihi
            FROM Odemeler o
            ORDER BY o.OdemeID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu =
                           komut.ExecuteReader())
                    {
                        cmbOdeme.Items.Clear();

                        while (okuyucu.Read())
                        {
                            int odemeID =
                                Convert.ToInt32(okuyucu["OdemeID"]);

                            string yontem =
                                okuyucu["OdemeYontemi"].ToString();

                            decimal tutar =
                                Convert.ToDecimal(okuyucu["OdemeTutari"]);

                            string gorunenMetin =
                                odemeID + " - " + yontem +
                                " - " + tutar.ToString("N2") + " TL";

                            cmbOdeme.Items.Add(
                                new KeyValuePair<int, string>(
                                    odemeID, gorunenMetin));
                        }
                    }
                }
            }

            cmbOdeme.DisplayMember = "Value";
            cmbOdeme.ValueMember = "Key";
            cmbOdeme.SelectedIndex = -1;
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
        private void IadeOdemeleriniGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                io.IadeOdemeID,
                io.OdemeID,
                o.OdemeYontemi,
                o.OdemeTutari AS OrijinalOdemeTutari,
                io.CalisanID,
                c.Ad || ' ' || c.Soyad AS Calisan,
                io.IadeTutari,
                io.IadeNedeni,
                io.IadeTarihi
            FROM IadeOdemeleri io
            INNER JOIN Odemeler o
                ON io.OdemeID = o.OdemeID
            INNER JOIN Calisanlar c
                ON io.CalisanID = c.CalisanID
            ORDER BY io.IadeOdemeID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvIadeOdemeleri.DataSource = tablo;
                }
            }

            dgvIadeOdemeleri.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvIadeOdemeleri.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvIadeOdemeleri.AllowUserToAddRows = false;
            dgvIadeOdemeleri.ReadOnly = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbOdeme.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ödeme seçin.");
                return;
            }

            if (cmbCalisan.SelectedItem == null)
            {
                MessageBox.Show("Lütfen çalışan seçin.");
                return;
            }

            if (!decimal.TryParse(txtIadeTutari.Text, out decimal iadeTutari) ||
                iadeTutari <= 0)
            {
                MessageBox.Show("İade tutarı sıfırdan büyük olmalıdır.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIadeNedeni.Text))
            {
                MessageBox.Show("Lütfen iade nedeni girin.");
                return;
            }

            int odemeID =
                ((KeyValuePair<int, string>)cmbOdeme.SelectedItem).Key;

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO IadeOdemeleri
            (OdemeID, CalisanID, IadeTutari,
             IadeNedeni, IadeTarihi)
            VALUES
            (@odemeID, @calisanID, @iadeTutari,
             @iadeNedeni, @iadeTarihi)";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@odemeID", odemeID);

                    komut.Parameters.AddWithValue(
                        "@calisanID", calisanID);

                    komut.Parameters.AddWithValue(
                        "@iadeTutari", iadeTutari);

                    komut.Parameters.AddWithValue(
                        "@iadeNedeni", txtIadeNedeni.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@iadeTarihi", dtpIadeTarihi.Value);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("İade ödemesi başarıyla eklendi.");

            IadeOdemeleriniGetir();
            Temizle();
        }
        private void Temizle()
        {
            cmbOdeme.SelectedIndex = -1;
            cmbCalisan.SelectedIndex = -1;

            txtIadeTutari.Clear();
            txtIadeNedeni.Clear();

            dtpIadeTarihi.Value = DateTime.Now;

            txtAra.Clear();

            dgvIadeOdemeleri.ClearSelection();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvIadeOdemeleri.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek kaydı seçin.");
                return;
            }

            if (cmbOdeme.SelectedItem == null)
            {
                MessageBox.Show("Lütfen ödeme seçin.");
                return;
            }

            if (cmbCalisan.SelectedItem == null)
            {
                MessageBox.Show("Lütfen çalışan seçin.");
                return;
            }

            if (!decimal.TryParse(txtIadeTutari.Text, out decimal iadeTutari) ||
                iadeTutari <= 0)
            {
                MessageBox.Show("İade tutarı sıfırdan büyük olmalıdır.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIadeNedeni.Text))
            {
                MessageBox.Show("Lütfen iade nedeni girin.");
                return;
            }

            int iadeOdemeID =
                Convert.ToInt32(
                    dgvIadeOdemeleri.CurrentRow.Cells["IadeOdemeID"].Value);

            int odemeID =
                ((KeyValuePair<int, string>)cmbOdeme.SelectedItem).Key;

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE IadeOdemeleri
            SET
                OdemeID = @odemeID,
                CalisanID = @calisanID,
                IadeTutari = @iadeTutari,
                IadeNedeni = @iadeNedeni,
                IadeTarihi = @iadeTarihi
            WHERE IadeOdemeID = @iadeOdemeID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@odemeID", odemeID);
                    komut.Parameters.AddWithValue("@calisanID", calisanID);
                    komut.Parameters.AddWithValue("@iadeTutari", iadeTutari);
                    komut.Parameters.AddWithValue(
                        "@iadeNedeni", txtIadeNedeni.Text.Trim());
                    komut.Parameters.AddWithValue(
                        "@iadeTarihi", dtpIadeTarihi.Value);
                    komut.Parameters.AddWithValue(
                        "@iadeOdemeID", iadeOdemeID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("İade ödemesi başarıyla güncellendi.");

            IadeOdemeleriniGetir();
            Temizle();
        }
        private void dgvIadeOdemeleri_CellClick(
    object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir =
                dgvIadeOdemeleri.Rows[e.RowIndex];

            int odemeID =
                Convert.ToInt32(satir.Cells["OdemeID"].Value);

            for (int i = 0; i < cmbOdeme.Items.Count; i++)
            {
                KeyValuePair<int, string> odeme =
                    (KeyValuePair<int, string>)cmbOdeme.Items[i];

                if (odeme.Key == odemeID)
                {
                    cmbOdeme.SelectedIndex = i;
                    break;
                }
            }

            int calisanID =
                Convert.ToInt32(satir.Cells["CalisanID"].Value);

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

            txtIadeTutari.Text =
                satir.Cells["IadeTutari"].Value.ToString();

            txtIadeNedeni.Text =
                satir.Cells["IadeNedeni"].Value.ToString();

            dtpIadeTarihi.Value =
                Convert.ToDateTime(satir.Cells["IadeTarihi"].Value);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvIadeOdemeleri.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek kaydı seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Seçili iade ödemesini silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            int iadeOdemeID =
                Convert.ToInt32(
                    dgvIadeOdemeleri.CurrentRow.Cells["IadeOdemeID"].Value);

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            DELETE FROM IadeOdemeleri
            WHERE IadeOdemeID = @iadeOdemeID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@iadeOdemeID", iadeOdemeID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("İade ödemesi başarıyla silindi.");

            IadeOdemeleriniGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                io.IadeOdemeID,
                io.OdemeID,
                o.OdemeYontemi,
                o.OdemeTutari AS OrijinalOdemeTutari,
                io.CalisanID,
                c.Ad || ' ' || c.Soyad AS Calisan,
                io.IadeTutari,
                io.IadeNedeni,
                io.IadeTarihi
            FROM IadeOdemeleri io
            INNER JOIN Odemeler o
                ON io.OdemeID = o.OdemeID
            INNER JOIN Calisanlar c
                ON io.CalisanID = c.CalisanID
            WHERE
                CAST(io.IadeOdemeID AS TEXT) ILIKE @arama
                OR CAST(io.OdemeID AS TEXT) ILIKE @arama
                OR o.OdemeYontemi ILIKE @arama
                OR c.Ad ILIKE @arama
                OR c.Soyad ILIKE @arama
                OR (c.Ad || ' ' || c.Soyad) ILIKE @arama
                OR io.IadeNedeni ILIKE @arama
                OR CAST(io.IadeTutari AS TEXT) ILIKE @arama
            ORDER BY io.IadeOdemeID";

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

                    dgvIadeOdemeleri.DataSource = tablo;
                }
            }

            dgvIadeOdemeleri.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvIadeOdemeleri.AllowUserToAddRows = false;
            dgvIadeOdemeleri.ReadOnly = true;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();

            OdemeleriComboBoxaGetir();
            CalisanlariComboBoxaGetir();

            IadeOdemeleriniGetir();
        }
    }
}
