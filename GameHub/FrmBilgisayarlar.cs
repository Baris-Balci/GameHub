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
    public partial class FrmBilgisayarlar : Form
    {
        public FrmBilgisayarlar()
        {
            InitializeComponent();
            BilgisayarlariGetir();
        }
        private void IstasyonlariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT IstasyonID, IstasyonAdi
            FROM Istasyonlar
            WHERE IstasyonTuru = 'Bilgisayar'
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
                            cmbIstasyon.Items.Add(new KeyValuePair<int, string>(
                                Convert.ToInt32(okuyucu["IstasyonID"]),
                                okuyucu["IstasyonAdi"].ToString()
                            ));
                        }
                    }
                }
            }

            cmbIstasyon.DisplayMember = "Value";
            cmbIstasyon.ValueMember = "Key";
            cmbIstasyon.SelectedIndex = -1;
        }
        private void BilgisayarlariGetir()
        {
            // Bilgisayar ve bağlı olduğu istasyon bilgilerini listeler.
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                b.IstasyonID,
                i.IstasyonAdi,
                b.Islemci,
                b.RAMGB,
                b.EkranKarti
            FROM Bilgisayarlar b
            INNER JOIN Istasyonlar i
                ON b.IstasyonID = i.IstasyonID
            ORDER BY b.IstasyonID";

                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvBilgisayarlar.DataSource = tablo;
                }
            }

            // Tablo görünümünü düzenler.
            dgvBilgisayarlar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBilgisayarlar.AllowUserToAddRows = false;
        }

        private void dgvBilgisayarlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlık satırına tıklanırsa işlem yapmaz.
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvBilgisayarlar.Rows[e.RowIndex];

            // Seçilen bilgisayarın bilgilerini alanlara aktarır.
            int istasyonID = Convert.ToInt32(satir.Cells["IstasyonID"].Value);

            txtIslemci.Text = satir.Cells["Islemci"].Value.ToString();
            txtRAM.Text = satir.Cells["RAMGB"].Value.ToString();
            txtEkranKarti.Text = satir.Cells["EkranKarti"].Value.ToString();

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
        private void FrmBilgisayarlar_Load(object sender, EventArgs e)
        {
            IstasyonlariComboBoxaGetir();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Gerekli alanların doldurulup doldurulmadığını kontrol eder.
            if (cmbIstasyon.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtIslemci.Text) ||
                string.IsNullOrWhiteSpace(txtRAM.Text) ||
                string.IsNullOrWhiteSpace(txtEkranKarti.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // RAM değerinin pozitif bir tam sayı olduğunu kontrol eder.
            if (!int.TryParse(txtRAM.Text, out int ram) || ram <= 0)
            {
                MessageBox.Show("RAM değeri pozitif bir tam sayı olmalıdır.");
                return;
            }

            int istasyonID = ((KeyValuePair<int, string>)cmbIstasyon.SelectedItem).Key;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO Bilgisayarlar
            (IstasyonID, Islemci, RAMGB, EkranKarti)
            VALUES
            (@istasyonID, @islemci, @ram, @ekranKarti)";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@istasyonID", istasyonID);
                    komut.Parameters.AddWithValue("@islemci", txtIslemci.Text.Trim());
                    komut.Parameters.AddWithValue("@ram", ram);
                    komut.Parameters.AddWithValue("@ekranKarti", txtEkranKarti.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Bilgisayar başarıyla eklendi.");

            BilgisayarlariGetir();
            IstasyonlariComboBoxaGetir();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // Güncellenecek bilgisayarın seçilip seçilmediğini kontrol eder.
            if (dgvBilgisayarlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek bilgisayarı seçin.");
                return;
            }

            // Gerekli alanların doldurulup doldurulmadığını kontrol eder.
            if (string.IsNullOrWhiteSpace(txtIslemci.Text) ||
                string.IsNullOrWhiteSpace(txtRAM.Text) ||
                string.IsNullOrWhiteSpace(txtEkranKarti.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // RAM değerinin pozitif bir tam sayı olduğunu kontrol eder.
            if (!int.TryParse(txtRAM.Text, out int ram) || ram <= 0)
            {
                MessageBox.Show("RAM değeri pozitif bir tam sayı olmalıdır.");
                return;
            }

            // Seçili bilgisayarın istasyon ID değerini alır.
            int istasyonID = Convert.ToInt32(
                dgvBilgisayarlar.CurrentRow.Cells["IstasyonID"].Value
            );

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Bilgisayarlar
            SET Islemci = @islemci,
                RAMGB = @ram,
                EkranKarti = @ekranKarti
            WHERE IstasyonID = @istasyonID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@islemci", txtIslemci.Text.Trim());
                    komut.Parameters.AddWithValue("@ram", ram);
                    komut.Parameters.AddWithValue("@ekranKarti", txtEkranKarti.Text.Trim());
                    komut.Parameters.AddWithValue("@istasyonID", istasyonID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Bilgisayar başarıyla güncellendi.");

            BilgisayarlariGetir();
            IstasyonlariComboBoxaGetir();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // Silinecek bilgisayarın seçilip seçilmediğini kontrol eder.
            if (dgvBilgisayarlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek bilgisayarı seçin.");
                return;
            }

            // Silme işlemi için kullanıcıdan onay alır.
            DialogResult sonuc = MessageBox.Show(
                "Seçili bilgisayarı silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc != DialogResult.Yes)
                return;

            // Seçilen bilgisayarın istasyon ID değerini alır.
            int istasyonID = Convert.ToInt32(
                dgvBilgisayarlar.CurrentRow.Cells["IstasyonID"].Value
            );

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            DELETE FROM Bilgisayarlar
            WHERE IstasyonID = @istasyonID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@istasyonID", istasyonID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Bilgisayar başarıyla silindi.");

            BilgisayarlariGetir();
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
                b.IstasyonID,
                i.IstasyonAdi,
                b.Islemci,
                b.RAMGB,
                b.EkranKarti
            FROM Bilgisayarlar b
            INNER JOIN Istasyonlar i
                ON b.IstasyonID = i.IstasyonID
            WHERE
                i.IstasyonAdi ILIKE @aranan
                OR b.Islemci ILIKE @aranan
                OR b.EkranKarti ILIKE @aranan
                OR CAST(b.RAMGB AS TEXT) ILIKE @aranan
            ORDER BY b.IstasyonID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@aranan", "%" + aranan + "%");

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(komut))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvBilgisayarlar.DataSource = tablo;
                    }
                }
            }

            dgvBilgisayarlar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBilgisayarlar.AllowUserToAddRows = false;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            // Giriş alanlarını temizler.
            cmbIstasyon.SelectedIndex = -1;
            txtIslemci.Clear();
            txtRAM.Clear();
            txtEkranKarti.Clear();
            txtAra.Clear();

            // Tablodaki seçimi kaldırır.
            dgvBilgisayarlar.ClearSelection();

            // Bilgisayar listesini yeniden yükler.
            BilgisayarlariGetir();
            IstasyonlariComboBoxaGetir();
        }
    }

}
