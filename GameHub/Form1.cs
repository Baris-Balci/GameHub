namespace GameHub
{
    public partial class frmAnaSayfa : Form
    {
        public frmAnaSayfa()
        {
            InitializeComponent();
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            FrmMusteriler form = new FrmMusteriler();
            form.ShowDialog();
        }

        private void VeritabaniTestEt()
        {
            try
            {
                Veritabani vt = new Veritabani();

                using (var baglanti = vt.BaglantiOlustur())
                {
                    baglanti.Open();

                    MessageBox.Show("GameHub veritabanına bağlantı başarılı!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }
        }

        private void btnIstasyonlar_Click(object sender, EventArgs e)
        {
            FrmIstasyonlar form = new FrmIstasyonlar();
            form.ShowDialog();
        }

        private void btnBilgisayarlar_Click(object sender, EventArgs e)
        {
            FrmBilgisayarlar form = new FrmBilgisayarlar();
            form.ShowDialog();
        }

        private void btnKonsollar_Click(object sender, EventArgs e)
        {
            FrmKonsollar form = new FrmKonsollar();
            form.ShowDialog();
        }

        private void btnPaketler_Click(object sender, EventArgs e)
        {
            FrmPaketler form = new FrmPaketler();
            form.ShowDialog();
        }

        private void btnRezervasyonlar_Click(object sender, EventArgs e)
        {
            FrmRezervasyonlar form = new FrmRezervasyonlar();
            form.ShowDialog();
        }

        private void btnUrunSatislari_Click(object sender, EventArgs e)
        {
            FrmUrunSatislari form = new FrmUrunSatislari();
            form.ShowDialog();
        }

        private void btnKategoriler_Click(object sender, EventArgs e)
        {
            FrmKategoriler form = new FrmKategoriler();
            form.ShowDialog();
        }

        private void btnUrunler_Click(object sender, EventArgs e)
        {
            FrmUrunler form = new FrmUrunler();
            form.ShowDialog();
        }

        private void btnCalisanlar_Click(object sender, EventArgs e)
        {
            FrmCalisanlar form = new FrmCalisanlar();
            form.ShowDialog();
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            FrmKullanicilar form = new FrmKullanicilar();
            form.ShowDialog();
        }

        private void btnVardiyalar_Click(object sender, EventArgs e)
        {
            FrmVardiyalar form = new FrmVardiyalar();
            form.ShowDialog();
        }

        private void btnCalisanVardiyalari_Click(object sender, EventArgs e)
        {
            FrmCalisanVardiyalari form = new FrmCalisanVardiyalari();
            form.ShowDialog();
        }

        private void btnUyelikTurleri_Click(object sender, EventArgs e)
        {
            FrmUyelikTurleri form = new FrmUyelikTurleri();
            form.ShowDialog();
        }

        private void btnUyelikler_Click(object sender, EventArgs e)
        {
            FrmUyelikler form = new FrmUyelikler();
            form.ShowDialog();
        }

        private void btnBakimKayitlari_Click(object sender, EventArgs e)
        {
            FrmBakimKayitlari form = new FrmBakimKayitlari();
            form.ShowDialog();
        }

        private void btnIadeKayitlari_Click(object sender, EventArgs e)
        {
            FrmIadeKayitlari form = new FrmIadeKayitlari();
            form.ShowDialog();
        }

        private void btnIadeOdemeleri_Click(object sender, EventArgs e)
        {
            FrmIadeOdemeleri form = new FrmIadeOdemeleri();
            form.ShowDialog();
        }

        private void btnOdemeler_Click(object sender, EventArgs e)
        {
            FrmOdemeler form = new FrmOdemeler();
            form.ShowDialog();
        }
    }
}
