using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Npgsql;

namespace GameHub
{
    public partial class FrmKullanicilar : Form
    {
        public FrmKullanicilar()
        {
            InitializeComponent();
        }

        private void FrmKullanicilar_Load(object sender, EventArgs e)
        {
            chkAktif.Checked = true;

            CalisanlariComboBoxaGetir();
            RolleriComboBoxaGetir();
            KullanicilariGetir();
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
                        cmbCalisan.DataSource = null;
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
        private void RolleriComboBoxaGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT RolID, RolAdi
            FROM Roller
            ORDER BY RolAdi";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    baglanti.Open();

                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        cmbRol.DataSource = null;
                        cmbRol.Items.Clear();

                        while (okuyucu.Read())
                        {
                            cmbRol.Items.Add(
                                new KeyValuePair<int, string>(
                                    Convert.ToInt32(okuyucu["RolID"]),
                                    okuyucu["RolAdi"].ToString()
                                ));
                        }
                    }
                }
            }

            cmbRol.DisplayMember = "Value";
            cmbRol.ValueMember = "Key";
            cmbRol.SelectedIndex = -1;
        }
        private void KullanicilariGetir()
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                k.KullaniciID,
                k.CalisanID,
                c.Ad || ' ' || c.Soyad AS Calisan,
                k.RolID,
                r.RolAdi,
                k.KullaniciAdi,
                k.AktifMi
            FROM Kullanicilar k
            INNER JOIN Calisanlar c ON k.CalisanID = c.CalisanID
            INNER JOIN Roller r ON k.RolID = r.RolID
            ORDER BY k.KullaniciID";

                using (NpgsqlDataAdapter adapter =
                       new NpgsqlDataAdapter(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();
                    adapter.Fill(tablo);

                    dgvKullanicilar.DataSource = tablo;
                }
            }

            dgvKullanicilar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvKullanicilar.AllowUserToAddRows = false;
            dgvKullanicilar.ReadOnly = true;
            dgvKullanicilar.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;
        }
        private string ParolaHashle(string parola)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] veri = Encoding.UTF8.GetBytes(parola);
                byte[] hash = sha256.ComputeHash(veri);

                StringBuilder sonuc = new StringBuilder();

                foreach (byte karakter in hash)
                {
                    sonuc.Append(karakter.ToString("x2"));
                }

                return sonuc.ToString();
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbCalisan.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir çalışan seçin.");
                return;
            }

            if (cmbRol.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir rol seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı girin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtParola.Text))
            {
                MessageBox.Show("Lütfen parola girin.");
                return;
            }

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            int rolID =
                ((KeyValuePair<int, string>)cmbRol.SelectedItem).Key;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                baglanti.Open();

                // Çalışanın daha önce kullanıcı hesabı olup olmadığını kontrol eder.
                string kontrolSorgusu = @"
            SELECT COUNT(*)
            FROM Kullanicilar
            WHERE CalisanID = @calisanID";

                using (NpgsqlCommand kontrolKomutu =
                       new NpgsqlCommand(kontrolSorgusu, baglanti))
                {
                    kontrolKomutu.Parameters.AddWithValue("@calisanID", calisanID);

                    int kayitSayisi = Convert.ToInt32(
                        kontrolKomutu.ExecuteScalar());

                    if (kayitSayisi > 0)
                    {
                        MessageBox.Show(
                            "Bu çalışan için zaten bir kullanıcı hesabı bulunmaktadır.");
                        return;
                    }
                }

                // Kullanıcı adının daha önce kullanılıp kullanılmadığını kontrol eder.
                string kullaniciAdiKontrol = @"
            SELECT COUNT(*)
            FROM Kullanicilar
            WHERE KullaniciAdi = @kullaniciAdi";

                using (NpgsqlCommand kontrolKomutu =
                       new NpgsqlCommand(kullaniciAdiKontrol, baglanti))
                {
                    kontrolKomutu.Parameters.AddWithValue(
                        "@kullaniciAdi", txtKullaniciAdi.Text.Trim());

                    int kayitSayisi = Convert.ToInt32(
                        kontrolKomutu.ExecuteScalar());

                    if (kayitSayisi > 0)
                    {
                        MessageBox.Show("Bu kullanıcı adı zaten kullanılıyor.");
                        return;
                    }
                }

                // Parolayı hash'leyerek veritabanına kaydeder.
                string parolaHash = ParolaHashle(txtParola.Text);

                string sorgu = @"
            INSERT INTO Kullanicilar
            (CalisanID, RolID, KullaniciAdi, ParolaHash, AktifMi)
            VALUES
            (@calisanID, @rolID, @kullaniciAdi, @parolaHash, @aktifMi)";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@calisanID", calisanID);
                    komut.Parameters.AddWithValue("@rolID", rolID);
                    komut.Parameters.AddWithValue(
                        "@kullaniciAdi", txtKullaniciAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@parolaHash", parolaHash);
                    komut.Parameters.AddWithValue("@aktifMi", chkAktif.Checked);

                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Kullanıcı başarıyla kaydedildi.");

            KullanicilariGetir();
            Temizle();
        }
        private void Temizle()
        {
            cmbCalisan.SelectedIndex = -1;
            cmbRol.SelectedIndex = -1;
            txtKullaniciAdi.Clear();
            txtParola.Clear();
            chkAktif.Checked = true;
            dgvKullanicilar.ClearSelection();
        }
        private void dgvKullanicilar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvKullanicilar.Rows[e.RowIndex];

            int calisanID = Convert.ToInt32(
                satir.Cells["CalisanID"].Value);

            int rolID = Convert.ToInt32(
                satir.Cells["RolID"].Value);

            txtKullaniciAdi.Text =
                satir.Cells["KullaniciAdi"].Value.ToString();

            chkAktif.Checked = Convert.ToBoolean(
                satir.Cells["AktifMi"].Value);

            txtParola.Clear();

            for (int i = 0; i < cmbCalisan.Items.Count; i++)
            {
                KeyValuePair<int, string> item =
                    (KeyValuePair<int, string>)cmbCalisan.Items[i];

                if (item.Key == calisanID)
                {
                    cmbCalisan.SelectedIndex = i;
                    break;
                }
            }

            for (int i = 0; i < cmbRol.Items.Count; i++)
            {
                KeyValuePair<int, string> item =
                    (KeyValuePair<int, string>)cmbRol.Items[i];

                if (item.Key == rolID)
                {
                    cmbRol.SelectedIndex = i;
                    break;
                }
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek kullanıcıyı seçin.");
                return;
            }

            if (cmbCalisan.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir çalışan seçin.");
                return;
            }

            if (cmbRol.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir rol seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı girin.");
                return;
            }

            int kullaniciID = Convert.ToInt32(
                dgvKullanicilar.CurrentRow.Cells["KullaniciID"].Value);

            int calisanID =
                ((KeyValuePair<int, string>)cmbCalisan.SelectedItem).Key;

            int rolID =
                ((KeyValuePair<int, string>)cmbRol.SelectedItem).Key;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                baglanti.Open();

                // Aynı çalışana ait başka bir kullanıcı hesabı var mı?
                string calisanKontrol = @"
            SELECT COUNT(*)
            FROM Kullanicilar
            WHERE CalisanID = @calisanID
              AND KullaniciID <> @kullaniciID";

                using (NpgsqlCommand komut = new NpgsqlCommand(calisanKontrol, baglanti))
                {
                    komut.Parameters.AddWithValue("@calisanID", calisanID);
                    komut.Parameters.AddWithValue("@kullaniciID", kullaniciID);

                    int sayi = Convert.ToInt32(komut.ExecuteScalar());

                    if (sayi > 0)
                    {
                        MessageBox.Show(
                            "Seçilen çalışana ait başka bir kullanıcı hesabı zaten var.");
                        return;
                    }
                }

                // Kullanıcı adı başka bir hesapta kullanılıyor mu?
                string kullaniciAdiKontrol = @"
            SELECT COUNT(*)
            FROM Kullanicilar
            WHERE KullaniciAdi = @kullaniciAdi
              AND KullaniciID <> @kullaniciID";

                using (NpgsqlCommand komut = new NpgsqlCommand(kullaniciAdiKontrol, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@kullaniciAdi", txtKullaniciAdi.Text.Trim());

                    komut.Parameters.AddWithValue("@kullaniciID", kullaniciID);

                    int sayi = Convert.ToInt32(komut.ExecuteScalar());

                    if (sayi > 0)
                    {
                        MessageBox.Show("Bu kullanıcı adı başka bir hesapta kullanılıyor.");
                        return;
                    }
                }

                string sorgu;

                if (string.IsNullOrWhiteSpace(txtParola.Text))
                {
                    sorgu = @"
                UPDATE Kullanicilar
                SET CalisanID = @calisanID,
                    RolID = @rolID,
                    KullaniciAdi = @kullaniciAdi,
                    AktifMi = @aktifMi
                WHERE KullaniciID = @kullaniciID";
                }
                else
                {
                    sorgu = @"
                UPDATE Kullanicilar
                SET CalisanID = @calisanID,
                    RolID = @rolID,
                    KullaniciAdi = @kullaniciAdi,
                    ParolaHash = @parolaHash,
                    AktifMi = @aktifMi
                WHERE KullaniciID = @kullaniciID";
                }

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@calisanID", calisanID);
                    komut.Parameters.AddWithValue("@rolID", rolID);
                    komut.Parameters.AddWithValue(
                        "@kullaniciAdi", txtKullaniciAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@aktifMi", chkAktif.Checked);
                    komut.Parameters.AddWithValue("@kullaniciID", kullaniciID);

                    if (!string.IsNullOrWhiteSpace(txtParola.Text))
                    {
                        komut.Parameters.AddWithValue(
                            "@parolaHash", ParolaHashle(txtParola.Text));
                    }

                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Kullanıcı başarıyla güncellendi.");

            KullanicilariGetir();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen pasifleştirilecek kullanıcıyı seçin.");
                return;
            }

            int kullaniciID = Convert.ToInt32(
                dgvKullanicilar.CurrentRow.Cells["KullaniciID"].Value);

            DialogResult cevap = MessageBox.Show(
                "Seçili kullanıcıyı pasifleştirmek istiyor musunuz?",
                "Kullanıcı Pasifleştirme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Kullanicilar
            SET AktifMi = FALSE
            WHERE KullaniciID = @kullaniciID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@kullaniciID", kullaniciID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Kullanıcı pasifleştirildi.");

            KullanicilariGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti = new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                k.KullaniciID,
                k.CalisanID,
                c.Ad || ' ' || c.Soyad AS Calisan,
                k.RolID,
                r.RolAdi,
                k.KullaniciAdi,
                k.AktifMi
            FROM Kullanicilar k
            INNER JOIN Calisanlar c ON k.CalisanID = c.CalisanID
            INNER JOIN Roller r ON k.RolID = r.RolID
            WHERE k.KullaniciAdi ILIKE @aranan
               OR c.Ad ILIKE @aranan
               OR c.Soyad ILIKE @aranan
               OR r.RolAdi ILIKE @aranan
            ORDER BY k.KullaniciID";

                using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@aranan", "%" + txtAra.Text.Trim() + "%");

                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvKullanicilar.DataSource = tablo;
                }
            }

            dgvKullanicilar.ClearSelection();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            cmbCalisan.SelectedIndex = -1;
            cmbRol.SelectedIndex = -1;

            txtKullaniciAdi.Clear();
            txtParola.Clear();
            txtAra.Clear();

            chkAktif.Checked = true;

            dgvKullanicilar.ClearSelection();

            CalisanlariComboBoxaGetir();
            RolleriComboBoxaGetir();
            KullanicilariGetir();
        }
    }
}
