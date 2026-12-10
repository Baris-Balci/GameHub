namespace GameHub
{
    partial class FrmBakimKayitlari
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
            lblIstasyon = new Label();
            cmbIstasyon = new ComboBox();
            lblCalisan = new Label();
            cmbCalisan = new ComboBox();
            lblBaslangic = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBitis = new Label();
            dtpBitis = new DateTimePicker();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvBakimKayitlari = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvBakimKayitlari).BeginInit();
            SuspendLayout();
            // 
            // lblIstasyon
            // 
            lblIstasyon.AutoSize = true;
            lblIstasyon.Location = new Point(12, 15);
            lblIstasyon.Name = "lblIstasyon";
            lblIstasyon.Size = new Size(78, 25);
            lblIstasyon.TabIndex = 0;
            lblIstasyon.Text = "İstasyon";
            // 
            // cmbIstasyon
            // 
            cmbIstasyon.FormattingEnabled = true;
            cmbIstasyon.Location = new Point(152, 12);
            cmbIstasyon.Name = "cmbIstasyon";
            cmbIstasyon.Size = new Size(182, 33);
            cmbIstasyon.TabIndex = 1;
            // 
            // lblCalisan
            // 
            lblCalisan.AutoSize = true;
            lblCalisan.Location = new Point(12, 54);
            lblCalisan.Name = "lblCalisan";
            lblCalisan.Size = new Size(139, 25);
            lblCalisan.TabIndex = 2;
            lblCalisan.Text = "Sorumlu Çalışan";
            // 
            // cmbCalisan
            // 
            cmbCalisan.FormattingEnabled = true;
            cmbCalisan.Location = new Point(152, 51);
            cmbCalisan.Name = "cmbCalisan";
            cmbCalisan.Size = new Size(182, 33);
            cmbCalisan.TabIndex = 3;
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(12, 95);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(130, 25);
            lblBaslangic.TabIndex = 4;
            lblBaslangic.Text = "Başlangıç Tarihi";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpBaslangic.Format = DateTimePickerFormat.Custom;
            dtpBaslangic.Location = new Point(152, 90);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.ShowUpDown = true;
            dtpBaslangic.Size = new Size(209, 31);
            dtpBaslangic.TabIndex = 5;
            // 
            // lblBitis
            // 
            lblBitis.AutoSize = true;
            lblBitis.Location = new Point(12, 132);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(89, 25);
            lblBitis.TabIndex = 6;
            lblBitis.Text = "Bitiş Tarihi";
            // 
            // dtpBitis
            // 
            dtpBitis.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpBitis.Format = DateTimePickerFormat.Custom;
            dtpBitis.Location = new Point(152, 127);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.ShowCheckBox = true;
            dtpBitis.ShowUpDown = true;
            dtpBitis.Size = new Size(209, 31);
            dtpBitis.TabIndex = 7;
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(12, 167);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(83, 25);
            lblAciklama.TabIndex = 8;
            lblAciklama.Text = "Açıklama";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(152, 164);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(150, 31);
            txtAciklama.TabIndex = 9;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 204);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(67, 25);
            lblDurum.TabIndex = 10;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(152, 201);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(182, 33);
            cmbDurum.TabIndex = 11;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(382, 15);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 12;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(382, 55);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 13;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(382, 95);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 14;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(382, 135);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 15;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(539, 20);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(39, 25);
            lblAra.TabIndex = 16;
            lblAra.Text = "Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(584, 15);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 17;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(553, 52);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 18;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvBakimKayitlari
            // 
            dgvBakimKayitlari.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBakimKayitlari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBakimKayitlari.Location = new Point(12, 240);
            dgvBakimKayitlari.Name = "dgvBakimKayitlari";
            dgvBakimKayitlari.RowHeadersWidth = 62;
            dgvBakimKayitlari.Size = new Size(719, 232);
            dgvBakimKayitlari.TabIndex = 19;
            dgvBakimKayitlari.CellClick += dgvBakimKayitlari_CellClick;
            // 
            // FrmBakimKayitlari
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 484);
            Controls.Add(dgvBakimKayitlari);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(cmbDurum);
            Controls.Add(lblDurum);
            Controls.Add(txtAciklama);
            Controls.Add(lblAciklama);
            Controls.Add(dtpBitis);
            Controls.Add(lblBitis);
            Controls.Add(dtpBaslangic);
            Controls.Add(lblBaslangic);
            Controls.Add(cmbCalisan);
            Controls.Add(lblCalisan);
            Controls.Add(cmbIstasyon);
            Controls.Add(lblIstasyon);
            Name = "FrmBakimKayitlari";
            Text = "FrmBakimKayitlari";
            Load += FrmBakimKayitlari_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBakimKayitlari).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIstasyon;
        private ComboBox cmbIstasyon;
        private Label lblCalisan;
        private ComboBox cmbCalisan;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvBakimKayitlari;
    }
}