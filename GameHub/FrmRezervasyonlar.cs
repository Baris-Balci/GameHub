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
    public partial class FrmRezervasyonlar : Form
    {
        public FrmRezervasyonlar()
        {
            InitializeComponent();
        }

        private void FrmRezervasyonlar_Load(object sender, EventArgs e)
        {
            MusterileriComboBoxaGetir();
            IstasyonlariComboBoxaGetir();
            PaketleriComboBoxaGetir();
            CalisanlariComboBoxaGetir();
            RezervasyonlariGetir();

            cmbDurum.Items.Clear();
            cmbDurum.Items.Add("Bekliyor");
            cmbDurum.Items.Add("Onaylandı");
            cmbDurum.Items.Add("Tamamlandı");
            cmbDurum.Items.Add("İptal Edildi");

            cmbDurum.SelectedIndex = 0;

            dtpBaslangic.Format = DateTimePickerFormat.Custom;
            dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpBaslangic.ShowUpDown = true;

            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpBitis.ShowUpDown = true;
        }
        private void MusterileriComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT MusteriID, Ad || ' ' || Soyad AS MusteriAdi
            FROM Musteriler
            WHERE AktifMi = TRUE
            ORDER BY Ad, Soyad";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbMusteri.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbMusteri.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["MusteriID"]),
                                    okuyucu["MusteriAdi"].ToString()
                                )
                            );
                        }
                    }
                }
            }

            cmbMusteri.DisplayMember = "Value";
            cmbMusteri.ValueMember = "Key";
            cmbMusteri.SelectedIndex = -1;
        }
        private void IstasyonlariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT IstasyonID, IstasyonAdi
            FROM Istasyonlar
            WHERE Durum = 'Aktif'
            ORDER BY IstasyonAdi";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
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
        private void PaketleriComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT PaketID, PaketAdi
            FROM Paketler
            WHERE AktifMi = TRUE
            ORDER BY PaketAdi";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbPaket.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbPaket.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["PaketID"]),
                                    okuyucu["PaketAdi"].ToString()
                                )
                            );
                        }
                    }
                }
            }

            cmbPaket.DisplayMember = "Value";
            cmbPaket.ValueMember = "Key";
            cmbPaket.SelectedIndex = -1;
        }
        private void CalisanlariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT CalisanID, Ad || ' ' || Soyad AS CalisanAdi
            FROM Calisanlar
            WHERE AktifMi = TRUE
            ORDER BY Ad, Soyad";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbCalisan.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbCalisan.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["CalisanID"]),
                                    okuyucu["CalisanAdi"].ToString()
                                )
                            );
                        }
                    }
                }
            }

            cmbCalisan.DisplayMember = "Value";
            cmbCalisan.ValueMember = "Key";
            cmbCalisan.SelectedIndex = -1;
        }
        private void RezervasyonlariGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                r.RezervasyonID,
                r.MusteriID,
                r.IstasyonID,
                r.PaketID,
                r.CalisanID,
                m.Ad || ' ' || m.Soyad AS Musteri,
                i.IstasyonAdi,
                p.PaketAdi,
                c.Ad || ' ' || c.Soyad AS Calisan,
                r.BaslangicZamani,
                r.BitisZamani,
                r.OlusturulmaZamani,
                r.Durum,
                r.PaketFiyati,
                r.RezervasyonFiyati
            FROM Rezervasyonlar r
            INNER JOIN Musteriler m ON r.MusteriID = m.MusteriID
            INNER JOIN Istasyonlar i ON r.IstasyonID = i.IstasyonID
            INNER JOIN Paketler p ON r.PaketID = p.PaketID
            INNER JOIN Calisanlar c ON r.CalisanID = c.CalisanID
            ORDER BY r.RezervasyonID";

                using (NpgsqlDataAdapter adapter =
                       new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);
                    dgvRezervasyonlar.DataSource = tablo;
                }
            }

            dgvRezervasyonlar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRezervasyonlar.AllowUserToAddRows = false;
            dgvRezervasyonlar.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Zorunlu alanların seçilip seçilmediğini kontrol et.
            if (cmbMusteri.SelectedItem == null ||
                cmbIstasyon.SelectedItem == null ||
                cmbPaket.SelectedItem == null ||
                cmbCalisan.SelectedItem == null ||
                cmbDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            // Başlangıç ve bitiş tarihlerini kontrol et.
            if (dtpBitis.Value <= dtpBaslangic.Value)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
                return;
            }

            int musteriID =
                ((KeyValuePair<int, string>)cmbMusteri.SelectedItem).Key;

            int istasyonID =
                ((KeyValuePair<int, string>)cmbIstasyon.SelectedItem).Key;

            int paketID =
                ((KeyValuePair<int, string>)cmbPaket.SelectedItem).Key;

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            string durum = cmbDurum.SelectedItem.ToString();

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                baglanti.Open();

                // Seçilen paketin süresini ve fiyatını getir.
                string paketSorgu = @"
            SELECT SureSaat, Fiyat
            FROM Paketler
            WHERE PaketID = @paketID";

                int sureSaat;
                decimal paketFiyati;

                using (NpgsqlCommand paketKomut =
                       new NpgsqlCommand(paketSorgu, baglanti))
                {
                    paketKomut.Parameters.AddWithValue("@paketID", paketID);

                    using (NpgsqlDataReader okuyucu = paketKomut.ExecuteReader())
                    {
                        if (!okuyucu.Read())
                        {
                            MessageBox.Show("Seçilen paket bulunamadı.");
                            return;
                        }

                        sureSaat = Convert.ToInt32(okuyucu["SureSaat"]);
                        paketFiyati = Convert.ToDecimal(okuyucu["Fiyat"]);
                    }
                }

                // Rezervasyon bitiş zamanını paket süresine göre hesapla.
                DateTime baslangic = dtpBaslangic.Value;
                DateTime bitis = baslangic.AddHours(sureSaat);

                // İstasyonun aynı zaman aralığında başka rezervasyonu var mı?
                string kontrolSorgu = @"
            SELECT COUNT(*)
            FROM Rezervasyonlar
            WHERE IstasyonID = @istasyonID
              AND Durum <> 'İptal Edildi'
              AND @baslangic < BitisZamani
              AND @bitis > BaslangicZamani";

                using (NpgsqlCommand kontrolKomut =
                       new NpgsqlCommand(kontrolSorgu, baglanti))
                {
                    kontrolKomut.Parameters.AddWithValue("@istasyonID", istasyonID);
                    kontrolKomut.Parameters.AddWithValue("@baslangic", baslangic);
                    kontrolKomut.Parameters.AddWithValue("@bitis", bitis);

                    int cakisanKayit = Convert.ToInt32(kontrolKomut.ExecuteScalar());

                    if (cakisanKayit > 0)
                    {
                        MessageBox.Show("Bu istasyon seçilen saatlerde rezerve edilmiş.");
                        return;
                    }
                }

                // Rezervasyonu veritabanına kaydet.
                string sorgu = @"
            INSERT INTO Rezervasyonlar
            (
                MusteriID,
                IstasyonID,
                PaketID,
                CalisanID,
                BaslangicZamani,
                BitisZamani,
                OlusturulmaZamani,
                Durum,
                PaketFiyati,
                RezervasyonFiyati
            )
            VALUES
            (
                @musteriID,
                @istasyonID,
                @paketID,
                @calisanID,
                @baslangic,
                @bitis,
                CURRENT_TIMESTAMP,
                @durum,
                @paketFiyati,
                @rezervasyonFiyati
            )";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@musteriID", musteriID);
                    komut.Parameters.AddWithValue("@istasyonID", istasyonID);
                    komut.Parameters.AddWithValue("@paketID", paketID);
                    komut.Parameters.AddWithValue("@calisanID", calisanID);
                    komut.Parameters.AddWithValue("@baslangic", baslangic);
                    komut.Parameters.AddWithValue("@bitis", bitis);
                    komut.Parameters.AddWithValue("@durum", durum);
                    komut.Parameters.AddWithValue("@paketFiyati", paketFiyati);
                    komut.Parameters.AddWithValue("@rezervasyonFiyati", paketFiyati);

                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Rezervasyon başarıyla kaydedildi.");

            RezervasyonlariGetir();
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek rezervasyonu seçin.");
                return;
            }

            if (cmbMusteri.SelectedItem == null ||
                cmbIstasyon.SelectedItem == null ||
                cmbPaket.SelectedItem == null ||
                cmbCalisan.SelectedItem == null ||
                cmbDurum.SelectedItem == null)
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.");
                return;
            }

            if (dtpBitis.Value <= dtpBaslangic.Value)
            {
                MessageBox.Show("Bitiş tarihi başlangıç tarihinden sonra olmalıdır.");
                return;
            }

            int rezervasyonID = Convert.ToInt32(
                dgvRezervasyonlar.CurrentRow.Cells["RezervasyonID"].Value
            );

            int musteriID =
                ((KeyValuePair<int, string>)cmbMusteri.SelectedItem).Key;

            int istasyonID =
                ((KeyValuePair<int, string>)cmbIstasyon.SelectedItem).Key;

            int paketID =
                ((KeyValuePair<int, string>)cmbPaket.SelectedItem).Key;

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            string durum = cmbDurum.SelectedItem.ToString();

            DateTime baslangic = dtpBaslangic.Value;
            DateTime bitis = dtpBitis.Value;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                baglanti.Open();

                string paketSorgu = @"
            SELECT SureSaat, Fiyat
            FROM Paketler
            WHERE PaketID = @paketID";

                int sureSaat;
                decimal paketFiyati;

                using (NpgsqlCommand paketKomut =
                       new NpgsqlCommand(paketSorgu, baglanti))
                {
                    paketKomut.Parameters.AddWithValue("@paketID", paketID);

                    using (NpgsqlDataReader okuyucu = paketKomut.ExecuteReader())
                    {
                        if (!okuyucu.Read())
                        {
                            MessageBox.Show("Seçilen paket bulunamadı.");
                            return;
                        }

                        sureSaat = Convert.ToInt32(okuyucu["SureSaat"]);
                        paketFiyati = Convert.ToDecimal(okuyucu["Fiyat"]);
                    }
                }

                // Bitiş zamanını paket süresine göre hesapla.
                bitis = baslangic.AddHours(sureSaat);

                // Başka rezervasyonla saat çakışması olup olmadığını kontrol et.
                string kontrolSorgu = @"
            SELECT COUNT(*)
            FROM Rezervasyonlar
            WHERE IstasyonID = @istasyonID
              AND RezervasyonID <> @rezervasyonID
              AND Durum <> 'İptal Edildi'
              AND @baslangic < BitisZamani
              AND @bitis > BaslangicZamani";

                using (NpgsqlCommand kontrolKomut =
                       new NpgsqlCommand(kontrolSorgu, baglanti))
                {
                    kontrolKomut.Parameters.AddWithValue("@istasyonID", istasyonID);
                    kontrolKomut.Parameters.AddWithValue("@rezervasyonID", rezervasyonID);
                    kontrolKomut.Parameters.AddWithValue("@baslangic", baslangic);
                    kontrolKomut.Parameters.AddWithValue("@bitis", bitis);

                    int cakisanKayit = Convert.ToInt32(
                        kontrolKomut.ExecuteScalar()
                    );

                    if (cakisanKayit > 0)
                    {
                        MessageBox.Show("Bu istasyon seçilen saatlerde rezerve edilmiş.");
                        return;
                    }
                }

                string sorgu = @"
            UPDATE Rezervasyonlar
            SET MusteriID = @musteriID,
                IstasyonID = @istasyonID,
                PaketID = @paketID,
                CalisanID = @calisanID,
                BaslangicZamani = @baslangic,
                BitisZamani = @bitis,
                Durum = @durum,
                PaketFiyati = @paketFiyati,
                RezervasyonFiyati = @rezervasyonFiyati
            WHERE RezervasyonID = @rezervasyonID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@musteriID", musteriID);
                    komut.Parameters.AddWithValue("@istasyonID", istasyonID);
                    komut.Parameters.AddWithValue("@paketID", paketID);
                    komut.Parameters.AddWithValue("@calisanID", calisanID);
                    komut.Parameters.AddWithValue("@baslangic", baslangic);
                    komut.Parameters.AddWithValue("@bitis", bitis);
                    komut.Parameters.AddWithValue("@durum", durum);
                    komut.Parameters.AddWithValue("@paketFiyati", paketFiyati);
                    komut.Parameters.AddWithValue("@rezervasyonFiyati", paketFiyati);
                    komut.Parameters.AddWithValue("@rezervasyonID", rezervasyonID);

                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Rezervasyon başarıyla güncellendi.");
            RezervasyonlariGetir();
        }
        private void dgvRezervasyonlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvRezervasyonlar.Rows[e.RowIndex];

            int musteriID = Convert.ToInt32(satir.Cells["MusteriID"].Value);
            int istasyonID = Convert.ToInt32(satir.Cells["IstasyonID"].Value);
            int paketID = Convert.ToInt32(satir.Cells["PaketID"].Value);
            int calisanID = Convert.ToInt32(satir.Cells["CalisanID"].Value);

            // Müşteri seçimini yap.
            foreach (KeyValuePair<int, string> item in cmbMusteri.Items)
            {
                if (item.Key == musteriID)
                {
                    cmbMusteri.SelectedItem = item;
                    break;
                }
            }

            // İstasyon seçimini yap.
            foreach (KeyValuePair<int, string> item in cmbIstasyon.Items)
            {
                if (item.Key == istasyonID)
                {
                    cmbIstasyon.SelectedItem = item;
                    break;
                }
            }

            // Paket seçimini yap.
            foreach (KeyValuePair<int, string> item in cmbPaket.Items)
            {
                if (item.Key == paketID)
                {
                    cmbPaket.SelectedItem = item;
                    break;
                }
            }

            // Çalışan seçimini yap.
            foreach (KeyValuePair<int, string> item in cmbCalisan.Items)
            {
                if (item.Key == calisanID)
                {
                    cmbCalisan.SelectedItem = item;
                    break;
                }
            }

            // Tarih ve durum bilgilerini aktar.
            dtpBaslangic.Value = Convert.ToDateTime(
                satir.Cells["BaslangicZamani"].Value
            );

            dtpBitis.Value = Convert.ToDateTime(
                satir.Cells["BitisZamani"].Value
            );

            cmbDurum.SelectedItem = satir.Cells["Durum"].Value.ToString();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvRezervasyonlar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen iptal edilecek rezervasyonu seçin.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Seçili rezervasyonu iptal etmek istediğinize emin misiniz?",
                "Rezervasyon İptali",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (sonuc != DialogResult.Yes)
                return;

            int rezervasyonID = Convert.ToInt32(
                dgvRezervasyonlar.CurrentRow.Cells["RezervasyonID"].Value
            );

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Rezervasyonlar
            SET Durum = 'İptal Edildi'
            WHERE RezervasyonID = @rezervasyonID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@rezervasyonID", rezervasyonID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Rezervasyon başarıyla iptal edildi.");

            RezervasyonlariGetir();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            string aranan = txtAra.Text.Trim();

            if (string.IsNullOrEmpty(aranan))
            {
                RezervasyonlariGetir();
                return;
            }

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                r.RezervasyonID,
                r.MusteriID,
                r.IstasyonID,
                r.PaketID,
                r.CalisanID,
                m.Ad || ' ' || m.Soyad AS Musteri,
                i.IstasyonAdi,
                p.PaketAdi,
                c.Ad || ' ' || c.Soyad AS Calisan,
                r.BaslangicZamani,
                r.BitisZamani,
                r.OlusturulmaZamani,
                r.Durum,
                r.PaketFiyati,
                r.RezervasyonFiyati
            FROM Rezervasyonlar r
            INNER JOIN Musteriler m ON r.MusteriID = m.MusteriID
            INNER JOIN Istasyonlar i ON r.IstasyonID = i.IstasyonID
            INNER JOIN Paketler p ON r.PaketID = p.PaketID
            INNER JOIN Calisanlar c ON r.CalisanID = c.CalisanID
            WHERE
                (m.Ad || ' ' || m.Soyad) ILIKE @aranan
                OR i.IstasyonAdi ILIKE @aranan
                OR p.PaketAdi ILIKE @aranan
                OR (c.Ad || ' ' || c.Soyad) ILIKE @aranan
                OR r.Durum ILIKE @aranan
                OR CAST(r.RezervasyonID AS TEXT) ILIKE @aranan
            ORDER BY r.RezervasyonID";

                using (NpgsqlDataAdapter adapter =
                       new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    adapter.SelectCommand.Parameters.AddWithValue(
                        "@aranan", "%" + aranan + "%"
                    );

                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);
                    dgvRezervasyonlar.DataSource = tablo;
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            // ComboBox seçimlerini temizle.
            cmbMusteri.SelectedIndex = -1;
            cmbIstasyon.SelectedIndex = -1;
            cmbPaket.SelectedIndex = -1;
            cmbCalisan.SelectedIndex = -1;

            // Durumu varsayılan değere getir.
            cmbDurum.SelectedIndex = 0;

            // Tarih alanlarını mevcut zamana getir.
            dtpBaslangic.Value = DateTime.Now;
            dtpBitis.Value = DateTime.Now.AddHours(1);

            // Arama kutusunu temizle.
            txtAra.Clear();

            // Tablo seçimini kaldır.
            dgvRezervasyonlar.ClearSelection();

            // Tüm rezervasyonları yeniden listele.
            RezervasyonlariGetir();
        }
    }
}
