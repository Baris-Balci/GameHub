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
    public partial class FrmKonsollar : Form
    {
        public FrmKonsollar()
        {
            InitializeComponent();
        }

        private void FrmKonsollar_Load(object sender, EventArgs e)
        {
            IstasyonlariComboBoxaGetir();
            KonsollariGetir();
        }
        private void IstasyonlariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT IstasyonID, IstasyonAdi
            FROM Istasyonlar
            WHERE IstasyonTuru = 'Konsol'
            ORDER BY IstasyonAdi";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbIstasyon.DataSource = null;
                        cmbIstasyon.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbIstasyon.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["IstasyonID"]),
                                    okuyucu["IstasyonAdi"].ToString()
                                )
                            );
                        }
                    }
                }
            }

            cmbIstasyon.DisplayMember = "Value";
            cmbIstasyon.ValueMember = "Key";
            cmbIstasyon.SelectedIndex = -1;
        }
        private void KonsollariGetir()
        {
            // Konsol ve bağlı olduğu istasyon bilgilerini listeler.
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                k.IstasyonID,
                i.IstasyonAdi,
                k.KonsolModeli,
                k.KontrolcuSayisi,
                k.EkranBilgisi
            FROM Konsollar k
            INNER JOIN Istasyonlar i
                ON k.IstasyonID = i.IstasyonID
            ORDER BY k.IstasyonID";

                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvKonsollar.DataSource = tablo;
                }
            }

            // Tablo görünümünü düzenler.
            dgvKonsollar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvKonsollar.AllowUserToAddRows = false;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Gerekli alanların doldurulup doldurulmadığını kontrol eder.
            if (cmbIstasyon.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtKontrolcu.Text) ||
                string.IsNullOrWhiteSpace(txtEkran.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // Kontrolcü sayısının pozitif bir tam sayı olduğunu kontrol eder.
            if (!int.TryParse(txtKontrolcu.Text, out int kontrolcu) || kontrolcu <= 0)
            {
                MessageBox.Show("Kontrolcü sayısı pozitif bir tam sayı olmalıdır.");
                return;
            }

            // Seçilen istasyonun ID değerini alır.
            int istasyonID =
                ((KeyValuePair<int, string>)cmbIstasyon.SelectedItem).Key;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO Konsollar
            (IstasyonID, KonsolModeli, KontrolcuSayisi, EkranBilgisi)
            VALUES
            (@istasyonID, @model, @kontrolcu, @ekran)";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@istasyonID", istasyonID);
                    komut.Parameters.AddWithValue("@model", txtModel.Text.Trim());
                    komut.Parameters.AddWithValue("@kontrolcu", kontrolcu);
                    komut.Parameters.AddWithValue("@ekran", txtEkran.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Konsol başarıyla eklendi.");

            KonsollariGetir();
            IstasyonlariComboBoxaGetir();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // Güncellenecek konsolun seçilip seçilmediğini kontrol eder.
            if (dgvKonsollar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek konsolu seçin.");
                return;
            }

            // Gerekli alanların doldurulup doldurulmadığını kontrol eder.
            if (string.IsNullOrWhiteSpace(txtModel.Text) ||
                string.IsNullOrWhiteSpace(txtKontrolcu.Text) ||
                string.IsNullOrWhiteSpace(txtEkran.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // Kontrolcü sayısının pozitif bir tam sayı olduğunu kontrol eder.
            if (!int.TryParse(txtKontrolcu.Text, out int kontrolcu) || kontrolcu <= 0)
            {
                MessageBox.Show("Kontrolcü sayısı pozitif bir tam sayı olmalıdır.");
                return;
            }

            // Seçilen konsolun istasyon ID değerini alır.
            int istasyonID = Convert.ToInt32(
                dgvKonsollar.CurrentRow.Cells["IstasyonID"].Value
            );

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Konsollar
            SET KonsolModeli = @model,
                KontrolcuSayisi = @kontrolcu,
                EkranBilgisi = @ekran
            WHERE IstasyonID = @istasyonID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@model", txtModel.Text.Trim());
                    komut.Parameters.AddWithValue("@kontrolcu", kontrolcu);
                    komut.Parameters.AddWithValue("@ekran", txtEkran.Text.Trim());
                    komut.Parameters.AddWithValue("@istasyonID", istasyonID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Konsol başarıyla güncellendi.");

            KonsollariGetir();
            IstasyonlariComboBoxaGetir();
        }
        private void dgvKonsollar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlık satırına tıklanırsa işlem yapmaz.
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvKonsollar.Rows[e.RowIndex];

            // Seçilen konsolun bilgilerini alanlara aktarır.
            int istasyonID = Convert.ToInt32(
                satir.Cells["IstasyonID"].Value
            );

            txtModel.Text = satir.Cells["KonsolModeli"].Value.ToString();
            txtKontrolcu.Text = satir.Cells["KontrolcuSayisi"].Value.ToString();
            txtEkran.Text = satir.Cells["EkranBilgisi"].Value.ToString();

            // ComboBox içerisinde ilgili istasyonu seçer.
            for (int i = 0; i < cmbIstasyon.Items.Count; i++)
            {
                KeyValuePair<int, string> istasyon =
                    (KeyValuePair<int, string>)cmbIstasyon.Items[i];

                if (istasyon.Key == istasyonID)
                {
                    cmbIstasyon.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // Silinecek konsolun seçilip seçilmediğini kontrol eder.
            if (dgvKonsollar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek konsolu seçin.");
                return;
            }

            // Silme işlemi için kullanıcıdan onay alır.
            DialogResult sonuc = MessageBox.Show(
                "Seçili konsolu silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc != DialogResult.Yes)
                return;

            // Seçilen konsolun istasyon ID değerini alır.
            int istasyonID = Convert.ToInt32(
                dgvKonsollar.CurrentRow.Cells["IstasyonID"].Value
            );

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            DELETE FROM Konsollar
            WHERE IstasyonID = @istasyonID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@istasyonID", istasyonID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Konsol başarıyla silindi.");

            KonsollariGetir();
            IstasyonlariComboBoxaGetir();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            // Arama kutusundaki ifadeyi alır.
            string aranan = txtAra.Text.Trim();

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                k.IstasyonID,
                i.IstasyonAdi,
                k.KonsolModeli,
                k.KontrolcuSayisi,
                k.EkranBilgisi
            FROM Konsollar k
            INNER JOIN Istasyonlar i
                ON k.IstasyonID = i.IstasyonID
            WHERE
                i.IstasyonAdi ILIKE @aranan
                OR k.KonsolModeli ILIKE @aranan
                OR CAST(k.KontrolcuSayisi AS TEXT) ILIKE @aranan
                OR k.EkranBilgisi ILIKE @aranan
            ORDER BY k.IstasyonID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@aranan", "%" + aranan + "%");

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(komut))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvKonsollar.DataSource = tablo;
                    }
                }
            }

            dgvKonsollar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvKonsollar.AllowUserToAddRows = false;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            // Giriş alanlarını temizler.
            cmbIstasyon.SelectedIndex = -1;
            txtModel.Clear();
            txtKontrolcu.Clear();
            txtEkran.Clear();
            txtAra.Clear();

            // Tablodaki seçimi kaldırır.
            dgvKonsollar.ClearSelection();

            // Konsol listesini yeniden yükler.
            KonsollariGetir();
            IstasyonlariComboBoxaGetir();
        }
    }
}
