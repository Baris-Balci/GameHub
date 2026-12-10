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
    public partial class FrmUrunSatislari : Form
    {
        public FrmUrunSatislari()
        {
            InitializeComponent();
        }

        private void FrmUrunSatislari_Load(object sender, EventArgs e)
        {
            CalisanlariComboBoxaGetir();
            MusterileriComboBoxaGetir();
            UrunleriComboBoxaGetir();
            OdemeYontemleriniGetir();

            SatislariGetir();
        }
        private void OdemeYontemleriniGetir()
        {
            cmbOdemeYontemi.Items.Clear();

            cmbOdemeYontemi.Items.Add("Nakit");
            cmbOdemeYontemi.Items.Add("Kart");

            cmbOdemeYontemi.SelectedIndex = 0;
        }
        private void CalisanlariComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT CalisanID, Ad || ' ' || Soyad AS AdSoyad
            FROM Calisanlar
            WHERE AktifMi = TRUE
            ORDER BY Ad";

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
                                    okuyucu["AdSoyad"].ToString()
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
        private void MusterileriComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT MusteriID, Ad || ' ' || Soyad AS AdSoyad
            FROM Musteriler
            WHERE AktifMi = TRUE
            ORDER BY Ad";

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
                                    okuyucu["AdSoyad"].ToString()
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
        private void UrunleriComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT UrunID, UrunAdi
            FROM Urunler
            WHERE AktifMi = TRUE AND StokMiktari > 0
            ORDER BY UrunAdi";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbUrun.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbUrun.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["UrunID"]),
                                    okuyucu["UrunAdi"].ToString()
                                )
                            );
                        }
                    }
                }
            }

            cmbUrun.DisplayMember = "Value";
            cmbUrun.ValueMember = "Key";
            cmbUrun.SelectedIndex = -1;
        }
        private void UrunFiyatiniGetir()
        {
            if (cmbUrun.SelectedItem == null)
            {
                txtBirimFiyat.Clear();
                txtToplam.Clear();
                return;
            }

            int urunID =
                ((KeyValuePair<int, string>)cmbUrun.SelectedItem).Key;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT SatisFiyati
            FROM Urunler
            WHERE UrunID = @urunID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@urunID", urunID);

                    baglanti.Open();

                    object sonuc = komut.ExecuteScalar();

                    if (sonuc != null)
                    {
                        txtBirimFiyat.Text =
                            Convert.ToDecimal(sonuc).ToString("0.00");
                    }
                }
            }

            ToplamTutariHesapla();
        }
        private void ToplamTutariHesapla()
        {
            if (decimal.TryParse(txtBirimFiyat.Text, out decimal fiyat) &&
                int.TryParse(txtMiktar.Text, out int miktar) &&
                miktar > 0)
            {
                decimal toplam = fiyat * miktar;
                txtToplam.Text = toplam.ToString("0.00");
            }
            else
            {
                txtToplam.Clear();
            }
        }

        private void cmbUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            UrunFiyatiniGetir();
        }

        private void txtMiktar_TextChanged(object sender, EventArgs e)
        {
            ToplamTutariHesapla();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Gerekli alanların kontrolü
            if (cmbCalisan.SelectedItem == null ||
                cmbUrun.SelectedItem == null ||
                cmbOdemeYontemi.SelectedItem == null)
            {
                MessageBox.Show("Lütfen çalışan, ürün ve ödeme yöntemi seçiniz.");
                return;
            }

            if (!int.TryParse(txtMiktar.Text, out int miktar) || miktar <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir miktar giriniz.");
                return;
            }

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            int urunID =
                ((KeyValuePair<int, string>)cmbUrun.SelectedItem).Key;

            int? musteriID = null;

            if (cmbMusteri.SelectedItem != null)
            {
                musteriID =
                    ((KeyValuePair<int, string>)cmbMusteri.SelectedItem).Key;
            }

            string odemeYontemi = cmbOdemeYontemi.SelectedItem.ToString();

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                baglanti.Open();

                using (NpgsqlTransaction transaction = baglanti.BeginTransaction())
                {
                    try
                    {
                        // 1. Ürünün güncel fiyatını ve stok miktarını al
                        string urunSorgu = @"
                    SELECT SatisFiyati, StokMiktari
                    FROM Urunler
                    WHERE UrunID = @urunID
                    FOR UPDATE";

                        decimal birimFiyat;
                        int mevcutStok;

                        using (NpgsqlCommand komut =
                            new NpgsqlCommand(urunSorgu, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@urunID", urunID);

                            using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                            {
                                if (!okuyucu.Read())
                                {
                                    throw new Exception("Ürün bulunamadı.");
                                }

                                birimFiyat = Convert.ToDecimal(okuyucu["SatisFiyati"]);
                                mevcutStok = Convert.ToInt32(okuyucu["StokMiktari"]);
                            }
                        }

                        if (mevcutStok < miktar)
                        {
                            throw new Exception("Yeterli stok bulunmamaktadır.");
                        }

                        decimal toplamTutar = birimFiyat * miktar;

                        // 2. Satış kaydını oluştur
                        string satisSorgu = @"
                    INSERT INTO Satislar
                    (CalisanID, MusteriID, SatisTarihi, Durum)
                    VALUES
                    (@calisanID, @musteriID, CURRENT_TIMESTAMP, 'Tamamlandı')
                    RETURNING SatisID";

                        int satisID;

                        using (NpgsqlCommand komut =
                            new NpgsqlCommand(satisSorgu, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@calisanID", calisanID);
                            komut.Parameters.AddWithValue(
                                "@musteriID",
                                musteriID.HasValue ? (object)musteriID.Value : DBNull.Value
                            );

                            satisID = Convert.ToInt32(komut.ExecuteScalar());
                        }

                        // 3. Satış detayını oluştur
                        string detaySorgu = @"
                    INSERT INTO SatisDetaylari
                    (SatisID, UrunID, Miktar, BirimFiyat)
                    VALUES
                    (@satisID, @urunID, @miktar, @birimFiyat)";

                        using (NpgsqlCommand komut =
                            new NpgsqlCommand(detaySorgu, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@satisID", satisID);
                            komut.Parameters.AddWithValue("@urunID", urunID);
                            komut.Parameters.AddWithValue("@miktar", miktar);
                            komut.Parameters.AddWithValue("@birimFiyat", birimFiyat);

                            komut.ExecuteNonQuery();
                        }

                        // 4. Ürün stok miktarını azalt
                        string stokSorgu = @"
                    UPDATE Urunler
                    SET StokMiktari = StokMiktari - @miktar
                    WHERE UrunID = @urunID";

                        using (NpgsqlCommand komut =
                            new NpgsqlCommand(stokSorgu, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@miktar", miktar);
                            komut.Parameters.AddWithValue("@urunID", urunID);

                            komut.ExecuteNonQuery();
                        }

                        // 5. Ödeme kaydını oluştur
                        string odemeSorgu = @"
                    INSERT INTO Odemeler
                    (SatisID, RezervasyonID, OdemeTutari,
                     OdemeYontemi, OdemeTarihi, Durum)
                    VALUES
                    (@satisID, NULL, @tutar,
                     @yontem, CURRENT_TIMESTAMP, 'Tamamlandı')";

                        using (NpgsqlCommand komut =
                            new NpgsqlCommand(odemeSorgu, baglanti, transaction))
                        {
                            komut.Parameters.AddWithValue("@satisID", satisID);
                            komut.Parameters.AddWithValue("@tutar", toplamTutar);
                            komut.Parameters.AddWithValue("@yontem", odemeYontemi);

                            komut.ExecuteNonQuery();
                        }

                        // Bütün işlemleri onayla
                        transaction.Commit();
                        SatislariGetir();
                        MessageBox.Show(
                            "Satış başarıyla tamamlandı!\n" +
                            "Satış numarası: " + satisID +
                            "\nToplam tutar: " + toplamTutar.ToString("0.00")
                        );

                        txtMiktar.Clear();
                        txtBirimFiyat.Clear();
                        txtToplam.Clear();

                        cmbUrun.SelectedIndex = -1;

                        UrunleriComboBoxaGetir();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "Satış işlemi gerçekleştirilemedi:\n" + ex.Message
                        );
                    }
                }
            }
        }
        private void SatislariGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                s.SatisID,
                s.SatisTarihi,
                c.Ad || ' ' || c.Soyad AS Calisan,
                COALESCE(m.Ad || ' ' || m.Soyad, 'Misafir') AS Musteri,
                u.UrunAdi,
                sd.Miktar,
                sd.BirimFiyat,
                sd.Miktar * sd.BirimFiyat AS ToplamTutar,
                o.OdemeYontemi,
                o.Durum AS OdemeDurumu,
                s.Durum AS SatisDurumu
            FROM Satislar s
            INNER JOIN Calisanlar c ON s.CalisanID = c.CalisanID
            LEFT JOIN Musteriler m ON s.MusteriID = m.MusteriID
            INNER JOIN SatisDetaylari sd ON s.SatisID = sd.SatisID
            INNER JOIN Urunler u ON sd.UrunID = u.UrunID
            LEFT JOIN Odemeler o ON s.SatisID = o.SatisID
            ORDER BY s.SatisID DESC";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(komut))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvSatislar.DataSource = tablo;
                    }
                }
            }

            dgvSatislar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSatislar.AllowUserToAddRows = false;
            dgvSatislar.ReadOnly = true;
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            string aranan = txtAra.Text.Trim();

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                s.SatisID,
                s.SatisTarihi,
                c.Ad || ' ' || c.Soyad AS Calisan,
                COALESCE(m.Ad || ' ' || m.Soyad, 'Misafir') AS Musteri,
                u.UrunAdi,
                sd.Miktar,
                sd.BirimFiyat,
                sd.Miktar * sd.BirimFiyat AS ToplamTutar,
                o.OdemeYontemi,
                o.Durum AS OdemeDurumu,
                s.Durum AS SatisDurumu
            FROM Satislar s
            INNER JOIN Calisanlar c ON s.CalisanID = c.CalisanID
            LEFT JOIN Musteriler m ON s.MusteriID = m.MusteriID
            INNER JOIN SatisDetaylari sd ON s.SatisID = sd.SatisID
            INNER JOIN Urunler u ON sd.UrunID = u.UrunID
            LEFT JOIN Odemeler o ON s.SatisID = o.SatisID
            WHERE
                CAST(s.SatisID AS TEXT) ILIKE @aranan
                OR (c.Ad || ' ' || c.Soyad) ILIKE @aranan
                OR (m.Ad || ' ' || m.Soyad) ILIKE @aranan
                OR u.UrunAdi ILIKE @aranan
                OR s.Durum ILIKE @aranan
            ORDER BY s.SatisID DESC";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@aranan", "%" + aranan + "%");

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(komut))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);
                        dgvSatislar.DataSource = tablo;
                    }
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            cmbCalisan.SelectedIndex = -1;
            cmbMusteri.SelectedIndex = -1;
            cmbUrun.SelectedIndex = -1;
            cmbOdemeYontemi.SelectedIndex = 0;

            txtMiktar.Clear();
            txtBirimFiyat.Clear();
            txtToplam.Clear();
            txtAra.Clear();

            dgvSatislar.ClearSelection();

            CalisanlariComboBoxaGetir();
            MusterileriComboBoxaGetir();
            UrunleriComboBoxaGetir();

            SatislariGetir();
        }
    }
}
