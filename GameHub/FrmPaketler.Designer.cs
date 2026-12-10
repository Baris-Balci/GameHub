namespace GameHub
{
    partial class FrmPaketler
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
            lblPaketAdi = new Label();
            txtPaketAdi = new TextBox();
            lblSure = new Label();
            txtSure = new TextBox();
            lblFiyat = new Label();
            txtFiyat = new TextBox();
            lblAktif = new Label();
            chkAktif = new CheckBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvPaketler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPaketler).BeginInit();
            SuspendLayout();
            // 
            // lblPaketAdi
            // 
            lblPaketAdi.AutoSize = true;
            lblPaketAdi.Location = new Point(12, 15);
            lblPaketAdi.Name = "lblPaketAdi";
            lblPaketAdi.Size = new Size(86, 25);
            lblPaketAdi.TabIndex = 0;
            lblPaketAdi.Text = "Paket Adı";
            // 
            // txtPaketAdi
            // 
            txtPaketAdi.Location = new Point(162, 12);
            txtPaketAdi.Name = "txtPaketAdi";
            txtPaketAdi.Size = new Size(150, 31);
            txtPaketAdi.TabIndex = 1;
            // 
            // lblSure
            // 
            lblSure.AutoSize = true;
            lblSure.Location = new Point(12, 52);
            lblSure.Name = "lblSure";
            lblSure.Size = new Size(96, 25);
            lblSure.TabIndex = 2;
            lblSure.Text = "Süre (Saat)";
            // 
            // txtSure
            // 
            txtSure.Location = new Point(162, 49);
            txtSure.Name = "txtSure";
            txtSure.Size = new Size(150, 31);
            txtSure.TabIndex = 3;
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(12, 89);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(49, 25);
            lblFiyat.TabIndex = 4;
            lblFiyat.Text = "Fiyat";
            // 
            // txtFiyat
            // 
            txtFiyat.Location = new Point(162, 86);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.Size = new Size(150, 31);
            txtFiyat.TabIndex = 5;
            // 
            // lblAktif
            // 
            lblAktif.AutoSize = true;
            lblAktif.Location = new Point(12, 127);
            lblAktif.Name = "lblAktif";
            lblAktif.Size = new Size(82, 25);
            lblAktif.TabIndex = 6;
            lblAktif.Text = "Aktif Mi?";
            // 
            // chkAktif
            // 
            chkAktif.AutoSize = true;
            chkAktif.Location = new Point(162, 123);
            chkAktif.Name = "chkAktif";
            chkAktif.Size = new Size(75, 29);
            chkAktif.TabIndex = 7;
            chkAktif.Text = "Aktif";
            chkAktif.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(352, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 0;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(352, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 8;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(352, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 9;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(352, 132);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 10;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(516, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(86, 25);
            lblAra.TabIndex = 11;
            lblAra.Text = "Paket Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(608, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 12;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(561, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 13;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvPaketler
            // 
            dgvPaketler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPaketler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPaketler.Location = new Point(12, 172);
            dgvPaketler.Name = "dgvPaketler";
            dgvPaketler.RowHeadersWidth = 62;
            dgvPaketler.Size = new Size(776, 266);
            dgvPaketler.TabIndex = 14;
            dgvPaketler.CellClick += dgvPaketler_CellClick;
            // 
            // FrmPaketler
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvPaketler);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(chkAktif);
            Controls.Add(lblAktif);
            Controls.Add(txtFiyat);
            Controls.Add(lblFiyat);
            Controls.Add(txtSure);
            Controls.Add(lblSure);
            Controls.Add(txtPaketAdi);
            Controls.Add(lblPaketAdi);
            Name = "FrmPaketler";
            Text = "GameHub - Paket Yönetimi";
            Load += FrmPaketler_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPaketler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPaketAdi;
        private TextBox txtPaketAdi;
        private Label lblSure;
        private TextBox txtSure;
        private Label lblFiyat;
        private TextBox txtFiyat;
        private Label lblAktif;
        private CheckBox chkAktif;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvPaketler;
    }
}