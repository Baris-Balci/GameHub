namespace GameHub
{
    partial class FrmIadeKayitlari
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
            lblSatisDetay = new Label();
            cmbSatisDetay = new ComboBox();
            lblCalisan = new Label();
            cmbCalisan = new ComboBox();
            lblMiktar = new Label();
            txtMiktar = new TextBox();
            lblIadeNedeni = new Label();
            txtIadeNedeni = new TextBox();
            lblIadeTutari = new Label();
            txtIadeTutari = new TextBox();
            lblIadeTarihi = new Label();
            dtpIadeTarihi = new DateTimePicker();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvIadeKayitlari = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvIadeKayitlari).BeginInit();
            SuspendLayout();
            // 
            // lblSatisDetay
            // 
            lblSatisDetay.AutoSize = true;
            lblSatisDetay.Location = new Point(12, 15);
            lblSatisDetay.Name = "lblSatisDetay";
            lblSatisDetay.Size = new Size(104, 25);
            lblSatisDetay.TabIndex = 0;
            lblSatisDetay.Text = "Satış Detayı";
            // 
            // cmbSatisDetay
            // 
            cmbSatisDetay.FormattingEnabled = true;
            cmbSatisDetay.Location = new Point(172, 12);
            cmbSatisDetay.Name = "cmbSatisDetay";
            cmbSatisDetay.Size = new Size(182, 33);
            cmbSatisDetay.TabIndex = 1;
            // 
            // lblCalisan
            // 
            lblCalisan.AutoSize = true;
            lblCalisan.Location = new Point(12, 54);
            lblCalisan.Name = "lblCalisan";
            lblCalisan.Size = new Size(67, 25);
            lblCalisan.TabIndex = 2;
            lblCalisan.Text = "Çalışan";
            // 
            // cmbCalisan
            // 
            cmbCalisan.FormattingEnabled = true;
            cmbCalisan.Location = new Point(172, 51);
            cmbCalisan.Name = "cmbCalisan";
            cmbCalisan.Size = new Size(182, 33);
            cmbCalisan.TabIndex = 3;
            // 
            // lblMiktar
            // 
            lblMiktar.AutoSize = true;
            lblMiktar.Location = new Point(12, 93);
            lblMiktar.Name = "lblMiktar";
            lblMiktar.Size = new Size(105, 25);
            lblMiktar.TabIndex = 4;
            lblMiktar.Text = "İade Miktarı";
            // 
            // txtMiktar
            // 
            txtMiktar.Location = new Point(172, 90);
            txtMiktar.Name = "txtMiktar";
            txtMiktar.Size = new Size(150, 31);
            txtMiktar.TabIndex = 5;
            // 
            // lblIadeNedeni
            // 
            lblIadeNedeni.AutoSize = true;
            lblIadeNedeni.Location = new Point(12, 130);
            lblIadeNedeni.Name = "lblIadeNedeni";
            lblIadeNedeni.Size = new Size(107, 25);
            lblIadeNedeni.TabIndex = 6;
            lblIadeNedeni.Text = "İade Nedeni";
            // 
            // txtIadeNedeni
            // 
            txtIadeNedeni.Location = new Point(172, 127);
            txtIadeNedeni.Name = "txtIadeNedeni";
            txtIadeNedeni.Size = new Size(150, 31);
            txtIadeNedeni.TabIndex = 7;
            // 
            // lblIadeTutari
            // 
            lblIadeTutari.AutoSize = true;
            lblIadeTutari.Location = new Point(12, 167);
            lblIadeTutari.Name = "lblIadeTutari";
            lblIadeTutari.Size = new Size(95, 25);
            lblIadeTutari.TabIndex = 8;
            lblIadeTutari.Text = "İade Tutarı";
            // 
            // txtIadeTutari
            // 
            txtIadeTutari.Location = new Point(172, 164);
            txtIadeTutari.Name = "txtIadeTutari";
            txtIadeTutari.Size = new Size(150, 31);
            txtIadeTutari.TabIndex = 9;
            // 
            // lblIadeTarihi
            // 
            lblIadeTarihi.AutoSize = true;
            lblIadeTarihi.Location = new Point(12, 206);
            lblIadeTarihi.Name = "lblIadeTarihi";
            lblIadeTarihi.Size = new Size(91, 25);
            lblIadeTarihi.TabIndex = 10;
            lblIadeTarihi.Text = "İade Tarihi";
            // 
            // dtpIadeTarihi
            // 
            dtpIadeTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpIadeTarihi.Format = DateTimePickerFormat.Custom;
            dtpIadeTarihi.Location = new Point(172, 201);
            dtpIadeTarihi.Name = "dtpIadeTarihi";
            dtpIadeTarihi.ShowUpDown = true;
            dtpIadeTarihi.Size = new Size(182, 31);
            dtpIadeTarihi.TabIndex = 11;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(414, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 12;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(414, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 13;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(414, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 14;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(414, 132);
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
            lblAra.Location = new Point(572, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(39, 25);
            lblAra.TabIndex = 16;
            lblAra.Text = "Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(626, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 17;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(589, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 18;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvIadeKayitlari
            // 
            dgvIadeKayitlari.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIadeKayitlari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIadeKayitlari.Location = new Point(12, 238);
            dgvIadeKayitlari.Name = "dgvIadeKayitlari";
            dgvIadeKayitlari.RowHeadersWidth = 62;
            dgvIadeKayitlari.Size = new Size(776, 200);
            dgvIadeKayitlari.TabIndex = 19;
            dgvIadeKayitlari.CellClick += dgvIadeKayitlari_CellClick;
            // 
            // FrmIadeKayitlari
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvIadeKayitlari);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(dtpIadeTarihi);
            Controls.Add(lblIadeTarihi);
            Controls.Add(txtIadeTutari);
            Controls.Add(lblIadeTutari);
            Controls.Add(txtIadeNedeni);
            Controls.Add(lblIadeNedeni);
            Controls.Add(txtMiktar);
            Controls.Add(lblMiktar);
            Controls.Add(cmbCalisan);
            Controls.Add(lblCalisan);
            Controls.Add(cmbSatisDetay);
            Controls.Add(lblSatisDetay);
            Name = "FrmIadeKayitlari";
            Text = "GameHub - İade Kayıtları Yönetimi";
            Load += FrmIadeKayitlari_Load;
            ((System.ComponentModel.ISupportInitialize)dgvIadeKayitlari).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSatisDetay;
        private ComboBox cmbSatisDetay;
        private Label lblCalisan;
        private ComboBox cmbCalisan;
        private Label lblMiktar;
        private TextBox txtMiktar;
        private Label lblIadeNedeni;
        private TextBox txtIadeNedeni;
        private Label lblIadeTutari;
        private TextBox txtIadeTutari;
        private Label lblIadeTarihi;
        private DateTimePicker dtpIadeTarihi;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvIadeKayitlari;
    }
}