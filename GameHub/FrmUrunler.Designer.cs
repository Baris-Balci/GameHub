namespace GameHub
{
    partial class FrmUrunler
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
            lblKategori = new Label();
            cmbKategori = new ComboBox();
            lblUrunAdi = new Label();
            txtUrunAdi = new TextBox();
            lblFiyat = new Label();
            txtFiyat = new TextBox();
            lblStok = new Label();
            txtStok = new TextBox();
            chkAktif = new CheckBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvUrunler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).BeginInit();
            SuspendLayout();
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(12, 15);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(78, 25);
            lblKategori.TabIndex = 0;
            lblKategori.Text = "Kategori";
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(143, 12);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(182, 33);
            cmbKategori.TabIndex = 1;
            // 
            // lblUrunAdi
            // 
            lblUrunAdi.AutoSize = true;
            lblUrunAdi.Location = new Point(12, 54);
            lblUrunAdi.Name = "lblUrunAdi";
            lblUrunAdi.Size = new Size(82, 25);
            lblUrunAdi.TabIndex = 2;
            lblUrunAdi.Text = "Ürün Adı";
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Location = new Point(143, 51);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(150, 31);
            txtUrunAdi.TabIndex = 3;
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(12, 91);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(95, 25);
            lblFiyat.TabIndex = 4;
            lblFiyat.Text = "Satış Fiyatı";
            // 
            // txtFiyat
            // 
            txtFiyat.Location = new Point(143, 88);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(150, 31);
            txtFiyat.TabIndex = 5;
            // 
            // lblStok
            // 
            lblStok.AutoSize = true;
            lblStok.Location = new Point(12, 128);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(106, 25);
            lblStok.TabIndex = 6;
            lblStok.Text = "Stok Miktarı";
            // 
            // txtStok
            // 
            txtStok.Location = new Point(143, 125);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(150, 31);
            txtStok.TabIndex = 7;
            // 
            // chkAktif
            // 
            chkAktif.AutoSize = true;
            chkAktif.Location = new Point(143, 162);
            chkAktif.Name = "chkAktif";
            chkAktif.Size = new Size(75, 29);
            chkAktif.TabIndex = 8;
            chkAktif.Text = "Aktif";
            chkAktif.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(412, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 9;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(412, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 10;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(412, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 11;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(412, 132);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 12;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(550, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(82, 25);
            lblAra.TabIndex = 13;
            lblAra.Text = "Ürün Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(638, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 14;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(587, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 15;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvUrunler
            // 
            dgvUrunler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUrunler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUrunler.Location = new Point(12, 197);
            dgvUrunler.Name = "dgvUrunler";
            dgvUrunler.RowHeadersWidth = 62;
            dgvUrunler.Size = new Size(776, 241);
            dgvUrunler.TabIndex = 16;
            dgvUrunler.CellClick += dgvUrunler_CellClick;
            // 
            // FrmUrunler
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvUrunler);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(chkAktif);
            Controls.Add(txtStok);
            Controls.Add(lblStok);
            Controls.Add(txtFiyat);
            Controls.Add(lblFiyat);
            Controls.Add(txtUrunAdi);
            Controls.Add(lblUrunAdi);
            Controls.Add(cmbKategori);
            Controls.Add(lblKategori);
            Name = "FrmUrunler";
            Text = "GameHub - Ürün Yönetimi";
            Load += FrmUrunler_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUrunler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKategori;
        private ComboBox cmbKategori;
        private Label lblUrunAdi;
        private TextBox txtUrunAdi;
        private Label lblFiyat;
        private TextBox txtFiyat;
        private Label lblStok;
        private TextBox txtStok;
        private CheckBox chkAktif;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvUrunler;
    }
}