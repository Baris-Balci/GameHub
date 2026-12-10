namespace GameHub
{
    partial class FrmUyelikler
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
            lblUyelikTuru = new Label();
            cmbUyelikTuru = new ComboBox();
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
            Ara = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvUyelikler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUyelikler).BeginInit();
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
            cmbMusteri.Location = new Point(174, 12);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(182, 33);
            cmbMusteri.TabIndex = 1;
            // 
            // lblUyelikTuru
            // 
            lblUyelikTuru.AutoSize = true;
            lblUyelikTuru.Location = new Point(12, 54);
            lblUyelikTuru.Name = "lblUyelikTuru";
            lblUyelikTuru.Size = new Size(99, 25);
            lblUyelikTuru.TabIndex = 2;
            lblUyelikTuru.Text = "Üyelik Türü";
            // 
            // cmbUyelikTuru
            // 
            cmbUyelikTuru.FormattingEnabled = true;
            cmbUyelikTuru.Location = new Point(174, 51);
            cmbUyelikTuru.Name = "cmbUyelikTuru";
            cmbUyelikTuru.Size = new Size(182, 33);
            cmbUyelikTuru.TabIndex = 3;
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(12, 96);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(130, 25);
            lblBaslangic.TabIndex = 4;
            lblBaslangic.Text = "Başlangıç Tarihi";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(174, 90);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(182, 31);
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
            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(174, 127);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.ShowCheckBox = true;
            dtpBitis.Size = new Size(182, 31);
            dtpBitis.TabIndex = 7;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(16, 168);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(67, 25);
            lblDurum.TabIndex = 8;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(174, 165);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(182, 33);
            cmbDurum.TabIndex = 9;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(384, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(384, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 11;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(384, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 12;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(384, 132);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 13;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // Ara
            // 
            Ara.AutoSize = true;
            Ara.Location = new Point(530, 17);
            Ara.Name = "Ara";
            Ara.Size = new Size(39, 25);
            Ara.TabIndex = 14;
            Ara.Text = "Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(575, 14);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 15;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(540, 51);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 16;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvUyelikler
            // 
            dgvUyelikler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUyelikler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUyelikler.Location = new Point(12, 204);
            dgvUyelikler.Name = "dgvUyelikler";
            dgvUyelikler.RowHeadersWidth = 62;
            dgvUyelikler.Size = new Size(710, 234);
            dgvUyelikler.TabIndex = 17;
            dgvUyelikler.CellClick += dgvUyelikler_CellClick;
            // 
            // FrmUyelikler
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(738, 450);
            Controls.Add(dgvUyelikler);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(Ara);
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
            Controls.Add(cmbUyelikTuru);
            Controls.Add(lblUyelikTuru);
            Controls.Add(cmbMusteri);
            Controls.Add(lblMusteri);
            Name = "FrmUyelikler";
            Text = "GameHub - Üyelik Yönetimi";
            Load += FrmUyelikler_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUyelikler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMusteri;
        private ComboBox cmbMusteri;
        private Label lblUyelikTuru;
        private ComboBox cmbUyelikTuru;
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
        private Label Ara;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvUyelikler;
    }
}