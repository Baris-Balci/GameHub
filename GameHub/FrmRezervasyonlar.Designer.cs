namespace GameHub
{
    partial class FrmRezervasyonlar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMusteri = new Label();
            cmbMusteri = new ComboBox();
            lblIstasyon = new Label();
            cmbIstasyon = new ComboBox();
            lblPaket = new Label();
            cmbPaket = new ComboBox();
            lblCalisan = new Label();
            cmbCalisan = new ComboBox();
            lblBaslangic = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBitis = new Label();
            dtpBitis = new DateTimePicker();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvRezervasyonlar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonlar).BeginInit();
            SuspendLayout();
            // 
            // lblMusteri
            // 
            lblMusteri.AutoSize = true;
            lblMusteri.Location = new Point(12, 15);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Size = new Size(71, 25);
            lblMusteri.TabIndex = 0;
            lblMusteri.Text = "Müşteri";
            // 
            // cmbMusteri
            // 
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(187, 12);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(182, 33);
            cmbMusteri.TabIndex = 1;
            // 
            // lblIstasyon
            // 
            lblIstasyon.AutoSize = true;
            lblIstasyon.Location = new Point(12, 54);
            lblIstasyon.Name = "lblIstasyon";
            lblIstasyon.Size = new Size(78, 25);
            lblIstasyon.TabIndex = 2;
            lblIstasyon.Text = "İstasyon";
            // 
            // cmbIstasyon
            // 
            cmbIstasyon.FormattingEnabled = true;
            cmbIstasyon.Location = new Point(187, 51);
            cmbIstasyon.Name = "cmbIstasyon";
            cmbIstasyon.Size = new Size(182, 33);
            cmbIstasyon.TabIndex = 3;
            // 
            // lblPaket
            // 
            lblPaket.AutoSize = true;
            lblPaket.Location = new Point(12, 93);
            lblPaket.Name = "lblPaket";
            lblPaket.Size = new Size(54, 25);
            lblPaket.TabIndex = 4;
            lblPaket.Text = "Paket";
            // 
            // cmbPaket
            // 
            cmbPaket.FormattingEnabled = true;
            cmbPaket.Location = new Point(187, 90);
            cmbPaket.Name = "cmbPaket";
            cmbPaket.Size = new Size(182, 33);
            cmbPaket.TabIndex = 5;
            // 
            // lblCalisan
            // 
            lblCalisan.AutoSize = true;
            lblCalisan.Location = new Point(12, 132);
            lblCalisan.Name = "lblCalisan";
            lblCalisan.Size = new Size(67, 25);
            lblCalisan.TabIndex = 6;
            lblCalisan.Text = "Çalışan";
            // 
            // cmbCalisan
            // 
            cmbCalisan.FormattingEnabled = true;
            cmbCalisan.Location = new Point(187, 129);
            cmbCalisan.Name = "cmbCalisan";
            cmbCalisan.Size = new Size(182, 33);
            cmbCalisan.TabIndex = 7;
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(12, 173);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(130, 25);
            lblBaslangic.TabIndex = 8;
            lblBaslangic.Text = "Başlangıç Tarihi";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Location = new Point(187, 168);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(300, 31);
            dtpBaslangic.TabIndex = 9;
            // 
            // lblBitis
            // 
            lblBitis.AutoSize = true;
            lblBitis.Location = new Point(12, 210);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(89, 25);
            lblBitis.TabIndex = 10;
            lblBitis.Text = "Bitiş Tarihi";
            // 
            // dtpBitis
            // 
            dtpBitis.Location = new Point(187, 205);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(300, 31);
            dtpBitis.TabIndex = 11;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 245);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(67, 25);
            lblDurum.TabIndex = 12;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(187, 242);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(182, 33);
            cmbDurum.TabIndex = 13;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(522, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(522, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 15;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(522, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 16;
            btnSil.Text = "\tİptal Et";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(522, 132);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 17;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(522, 174);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(142, 25);
            lblAra.TabIndex = 18;
            lblAra.Text = "Rezervasyon Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(670, 171);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 19;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(612, 208);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 20;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvRezervasyonlar
            // 
            dgvRezervasyonlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRezervasyonlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRezervasyonlar.Location = new Point(9, 281);
            dgvRezervasyonlar.Name = "dgvRezervasyonlar";
            dgvRezervasyonlar.RowHeadersWidth = 62;
            dgvRezervasyonlar.Size = new Size(824, 201);
            dgvRezervasyonlar.TabIndex = 21;
            dgvRezervasyonlar.CellClick += dgvRezervasyonlar_CellClick;
            // 
            // FrmRezervasyonlar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(845, 494);
            Controls.Add(dgvRezervasyonlar);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(cmbDurum);
            Controls.Add(lblDurum);
            Controls.Add(dtpBitis);
            Controls.Add(lblBitis);
            Controls.Add(dtpBaslangic);
            Controls.Add(lblBaslangic);
            Controls.Add(cmbCalisan);
            Controls.Add(lblCalisan);
            Controls.Add(cmbPaket);
            Controls.Add(lblPaket);
            Controls.Add(cmbIstasyon);
            Controls.Add(lblIstasyon);
            Controls.Add(cmbMusteri);
            Controls.Add(lblMusteri);
            Name = "FrmRezervasyonlar";
            Text = "GameHub - Rezervasyon Yönetimi";
            Load += FrmRezervasyonlar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRezervasyonlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMusteri;
        private ComboBox cmbMusteri;
        private Label lblIstasyon;
        private ComboBox cmbIstasyon;
        private Label lblPaket;
        private ComboBox cmbPaket;
        private Label lblCalisan;
        private ComboBox cmbCalisan;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvRezervasyonlar;
    }
}