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
    public partial class FrmVardiyalar : Form
    {
        public FrmVardiyalar()
        {
            InitializeComponent();
        }

        private void FrmVardiyalar_Load(object sender, EventArgs e)
        {
            VardiyalariGetir();
        }
        private void VardiyalariGetir()
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                VardiyaID,
                VardiyaAdi,
                BaslangicSaati,
                BitisSaati
            FROM Vardiyalar
            ORDER BY VardiyaID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(komut))
                    {
                        adapter.Fill(tablo);
                    }

                    dgvVardiyalar.DataSource = tablo;
                }
            }

            dgvVardiyalar.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvVardiyalar.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;

            dgvVardiyalar.AllowUserToAddRows = false;
            dgvVardiyalar.ReadOnly = true;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVardiyaAdi.Text))
            {
                MessageBox.Show("Lütfen vardiya adı girin.");
                return;
            }

            TimeSpan baslangic = dtpBaslangic.Value.TimeOfDay;
            TimeSpan bitis = dtpBitis.Value.TimeOfDay;

            if (baslangic == bitis)
            {
                MessageBox.Show("Başlangıç ve bitiş saatleri aynı olamaz.");
                return;
            }

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            INSERT INTO Vardiyalar
            (VardiyaAdi, BaslangicSaati, BitisSaati)
            VALUES
            (@vardiyaAdi, @baslangic, @bitis)";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@vardiyaAdi", txtVardiyaAdi.Text.Trim());

                    komut.Parameters.AddWithValue(
                        "@baslangic", baslangic);

                    komut.Parameters.AddWithValue(
                        "@bitis", bitis);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Vardiya başarıyla kaydedildi.");

            VardiyalariGetir();
            Temizle();
        }
        private void Temizle()
        {
            txtVardiyaAdi.Clear();

            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddHours(1);

            dgvVardiyalar.ClearSelection();
        }
        private void dgvVardiyalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvVardiyalar.Rows[e.RowIndex];

            txtVardiyaAdi.Text =
                satir.Cells["VardiyaAdi"].Value.ToString();

            TimeOnly baslangic =
                (TimeOnly)satir.Cells["BaslangicSaati"].Value;

            TimeOnly bitis =
                (TimeOnly)satir.Cells["BitisSaati"].Value;

            dtpBaslangic.Value =
                DateTime.Today.Add(baslangic.ToTimeSpan());

            dtpBitis.Value =
                DateTime.Today.Add(bitis.ToTimeSpan());
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvVardiyalar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen güncellenecek vardiyayı seçin.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtVardiyaAdi.Text))
            {
                MessageBox.Show("Lütfen vardiya adı girin.");
                return;
            }

            TimeSpan baslangic = dtpBaslangic.Value.TimeOfDay;
            TimeSpan bitis = dtpBitis.Value.TimeOfDay;

            if (baslangic == bitis)
            {
                MessageBox.Show("Başlangıç ve bitiş saatleri aynı olamaz.");
                return;
            }

            int vardiyaID = Convert.ToInt32(
                dgvVardiyalar.CurrentRow.Cells["VardiyaID"].Value);

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            UPDATE Vardiyalar
            SET VardiyaAdi = @vardiyaAdi,
                BaslangicSaati = @baslangic,
                BitisSaati = @bitis
            WHERE VardiyaID = @vardiyaID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@vardiyaAdi", txtVardiyaAdi.Text.Trim());

                    komut.Parameters.AddWithValue("@baslangic", baslangic);
                    komut.Parameters.AddWithValue("@bitis", bitis);
                    komut.Parameters.AddWithValue("@vardiyaID", vardiyaID);

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Vardiya başarıyla güncellendi.");

            VardiyalariGetir();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvVardiyalar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen silinecek vardiyayı seçin.");
                return;
            }

            int vardiyaID = Convert.ToInt32(
                dgvVardiyalar.CurrentRow.Cells["VardiyaID"].Value);

            DialogResult cevap = MessageBox.Show(
                "Seçili vardiyayı silmek istiyor musunuz?",
                "Vardiya Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                baglanti.Open();

                string kontrolSorgusu = @"
            SELECT COUNT(*)
            FROM CalisanVardiyalari
            WHERE VardiyaID = @vardiyaID";

                using (NpgsqlCommand kontrolKomutu =
                       new NpgsqlCommand(kontrolSorgusu, baglanti))
                {
                    kontrolKomutu.Parameters.AddWithValue(
                        "@vardiyaID", vardiyaID);

                    int kayitSayisi = Convert.ToInt32(
                        kontrolKomutu.ExecuteScalar());

                    if (kayitSayisi > 0)
                    {
                        MessageBox.Show(
                            "Bu vardiya çalışanlarla ilişkilendirilmiş. Silinemez.");
                        return;
                    }
                }

                string sorgu = @"
            DELETE FROM Vardiyalar
            WHERE VardiyaID = @vardiyaID";

                using (NpgsqlCommand komut =
                       new NpgsqlCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue(
                        "@vardiyaID", vardiyaID);

                    komut.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Vardiya başarıyla silindi.");

            VardiyalariGetir();
            Temizle();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            using (NpgsqlConnection baglanti =
                   new Veritabani().BaglantiOlustur())
            {
                string sorgu = @"
            SELECT
                VardiyaID,
                VardiyaAdi,
                BaslangicSaati,
                BitisSaati
            FROM Vardiyalar
            WHERE VardiyaAdi ILIKE @aranan
            ORDER BY VardiyaID";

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

                    dgvVardiyalar.DataSource = tablo;
                }
            }

            dgvVardiyalar.ClearSelection();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtVardiyaAdi.Clear();
            txtAra.Clear();

            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddHours(1);

            dgvVardiyalar.ClearSelection();

            VardiyalariGetir();
        }
    }
}
