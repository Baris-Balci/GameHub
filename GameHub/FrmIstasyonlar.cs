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
    public partial class FrmIstasyonlar : Form
    {
        public FrmIstasyonlar()
        {
            InitializeComponent();
        }

        private void FrmIstasyonlar_Load(object sender, EventArgs e)
        {
            // İstasyon türlerini listeye ekler.
            cmbIstasyonTuru.Items.Clear();
            cmbIstasyonTuru.Items.Add("Bilgisayar");
            cmbIstasyonTuru.Items.Add("Konsol");

            // İstasyon durumlarını listeye ekler.
            cmbDurum.Items.Clear();
            cmbDurum.Items.Add("Aktif");
            cmbDurum.Items.Add("Bakımda");
            cmbDurum.Items.Add("Kullanım Dışı");

            // ComboBox alanlarının ilk seçimini yapar.
            cmbIstasyonTuru.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;

            IstasyonlariGetir();
        }
        private void IstasyonlariGetir()
        {
            // Veritabanından istasyon bilgilerini alır.
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT IstasyonID, IstasyonAdi, IstasyonTuru,
                   Durum, SaatlikUcret
            FROM Istasyonlar
            ORDER BY IstasyonID";

                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvIstasyonlar.DataSource = tablo;
                }
            }

            // Tablo sütunlarının genişliğini otomatik ayarlar.
            dgvIstasyonlar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Kullanıcının doğrudan yeni satır eklemesini engeller.
            dgvIstasyonlar.AllowUserToAddRows = false;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Zorunlu alanların doldurulup doldurulmadığını kontrol eder.
            if (string.IsNullOrWhiteSpace(txtIstasyonAdi.Text) ||
                cmbIstasyonTuru.SelectedIndex == -1 ||
                cmbDurum.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtSaatlikUcret.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // Saatlik ücretin sayısal olup olmadığını kontrol eder.
            if (!decimal.TryParse(txtSaatlikUcret.Text, out decimal saatlikUcret) ||
                saatlikUcret < 0)
            {
                MessageBox.Show("Geçerli ve negatif olmayan bir saatlik ücret girin.");
                return;
            }

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO Istasyonlar
            (IstasyonAdi, IstasyonTuru, Durum, SaatlikUcret)
            VALUES
            (@ad, @tur, @durum, @ucret)";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", txtIstasyonAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@tur", cmbIstasyonTuru.Text);
                    komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                    komut.Parameters.AddWithValue("@ucret", saatlikUcret);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("İstasyon başarıyla eklendi.");

            IstasyonlariGetir();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // Tablodan bir istasyon seçilip seçilmediğini kontrol eder.
            if (dgvIstasyonlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silmek istediğiniz istasyonu seçin.");
                return;
            }

            int istasyonID = Convert.ToInt32(
                dgvIstasyonlar.CurrentRow.Cells["IstasyonID"].Value);

            DialogResult sonuc = MessageBox.Show(
                "Seçilen istasyonu ve ilişkili kayıtlarını silmek istediğinize emin misiniz?",
                "İstasyon Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes)
                return;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = "DELETE FROM Istasyonlar WHERE IstasyonID = @id";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", istasyonID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("İstasyon başarıyla silindi.");

            IstasyonlariGetir();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // Tablodan bir istasyon seçilip seçilmediğini kontrol eder.
            if (dgvIstasyonlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek istasyonu seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIstasyonAdi.Text) ||
                cmbIstasyonTuru.SelectedIndex == -1 ||
                cmbDurum.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtSaatlikUcret.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // Saatlik ücretin geçerli ve negatif olmayan bir sayı olduğunu kontrol eder.
            if (!decimal.TryParse(txtSaatlikUcret.Text, out decimal saatlikUcret) ||
                saatlikUcret < 0)
            {
                MessageBox.Show("Geçerli ve negatif olmayan bir saatlik ücret girin.");
                return;
            }

            int istasyonID = Convert.ToInt32(
                dgvIstasyonlar.CurrentRow.Cells["IstasyonID"].Value);

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Istasyonlar
            SET IstasyonAdi = @ad,
                IstasyonTuru = @tur,
                Durum = @durum,
                SaatlikUcret = @ucret
            WHERE IstasyonID = @id";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", txtIstasyonAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@tur", cmbIstasyonTuru.Text);
                    komut.Parameters.AddWithValue("@durum", cmbDurum.Text);
                    komut.Parameters.AddWithValue("@ucret", saatlikUcret);
                    komut.Parameters.AddWithValue("@id", istasyonID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("İstasyon başarıyla güncellendi.");

            IstasyonlariGetir();
        }

        private void dgvIstasyonlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Başlık satırına tıklandığında işlem yapmaz.
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvIstasyonlar.Rows[e.RowIndex];

                txtIstasyonAdi.Text = satir.Cells["IstasyonAdi"].Value.ToString();
                cmbIstasyonTuru.Text = satir.Cells["IstasyonTuru"].Value.ToString();
                cmbDurum.Text = satir.Cells["Durum"].Value.ToString();
                txtSaatlikUcret.Text = satir.Cells["SaatlikUcret"].Value.ToString();
            }
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            // Arama kutusu boşsa bütün istasyonları listeler.
            if (string.IsNullOrWhiteSpace(txtAra.Text))
            {
                IstasyonlariGetir();
                return;
            }

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT IstasyonID, IstasyonAdi, IstasyonTuru,
                   Durum, SaatlikUcret
            FROM Istasyonlar
            WHERE IstasyonAdi ILIKE @ara
            ORDER BY IstasyonID";

                using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    adapter.SelectCommand.Parameters.AddWithValue(
                        "@ara", "%" + txtAra.Text.Trim() + "%");

                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvIstasyonlar.DataSource = tablo;
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            // Metin kutularını temizler.
            txtIstasyonAdi.Clear();
            txtSaatlikUcret.Clear();
            txtAra.Clear();

            // ComboBox seçimlerini varsayılan değerlere getirir.
            cmbIstasyonTuru.SelectedIndex = 0;
            cmbDurum.SelectedIndex = 0;

            // Tablodaki seçimi kaldırır.
            dgvIstasyonlar.ClearSelection();

            // Bütün istasyonları yeniden listeler.
            IstasyonlariGetir();
        }
    }
}
