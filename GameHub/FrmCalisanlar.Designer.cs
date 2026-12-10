namespace GameHub
{
    partial class FrmCalisanlar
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
            lblAd = new Label();
            txtAd = new TextBox();
            lblSoyad = new Label();
            txtSoyad = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            lblGorev = new Label();
            txtGorev = new TextBox();
            lblIseBaslama = new Label();
            dtpIseBaslama = new DateTimePicker();
            chkAktif = new CheckBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            label1 = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvCalisanlar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCalisanlar).BeginInit();
            SuspendLayout();
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(12, 15);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(35, 25);
            lblAd.TabIndex = 0;
            lblAd.Text = "Ad";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(177, 12);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(150, 31);
            txtAd.TabIndex = 1;
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(12, 52);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(62, 25);
            lblSoyad.TabIndex = 2;
            lblSoyad.Text = "Soyad";
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(177, 49);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(150, 31);
            txtSoyad.TabIndex = 3;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(12, 90);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(68, 25);
            lblTelefon.TabIndex = 4;
            lblTelefon.Text = "Telefon";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(177, 87);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(150, 31);
            txtTelefon.TabIndex = 5;
            // 
            // lblGorev
            // 
            lblGorev.AutoSize = true;
            lblGorev.Location = new Point(15, 127);
            lblGorev.Name = "lblGorev";
            lblGorev.Size = new Size(59, 25);
            lblGorev.TabIndex = 6;
            lblGorev.Text = "Görev";
            // 
            // txtGorev
            // 
            txtGorev.Location = new Point(177, 124);
            txtGorev.Name = "txtGorev";
            txtGorev.Size = new Size(150, 31);
            txtGorev.TabIndex = 7;
            // 
            // lblIseBaslama
            // 
            lblIseBaslama.AutoSize = true;
            lblIseBaslama.Location = new Point(12, 166);
            lblIseBaslama.Name = "lblIseBaslama";
            lblIseBaslama.Size = new Size(149, 25);
            lblIseBaslama.TabIndex = 8;
            lblIseBaslama.Text = "İşe Başlama Tarihi";
            // 
            // dtpIseBaslama
            // 
            dtpIseBaslama.Format = DateTimePickerFormat.Short;
            dtpIseBaslama.Location = new Point(177, 161);
            dtpIseBaslama.Name = "dtpIseBaslama";
            dtpIseBaslama.Size = new Size(150, 31);
            dtpIseBaslama.TabIndex = 9;
            // 
            // chkAktif
            // 
            chkAktif.AutoSize = true;
            chkAktif.Location = new Point(177, 198);
            chkAktif.Name = "chkAktif";
            chkAktif.Size = new Size(75, 29);
            chkAktif.TabIndex = 10;
            chkAktif.Text = "Aktif";
            chkAktif.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(365, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 11;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(365, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 12;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(365, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 13;
            btnSil.Text = "Pasifleştir";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(365, 132);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 14;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(498, 15);
            label1.Name = "label1";
            label1.Size = new Size(99, 25);
            label1.TabIndex = 15;
            label1.Text = "Çalışan Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(615, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 16;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(560, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 17;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvCalisanlar
            // 
            dgvCalisanlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCalisanlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCalisanlar.Location = new Point(12, 233);
            dgvCalisanlar.Name = "dgvCalisanlar";
            dgvCalisanlar.RowHeadersWidth = 62;
            dgvCalisanlar.Size = new Size(752, 233);
            dgvCalisanlar.TabIndex = 18;
            dgvCalisanlar.CellClick += dgvCalisanlar_CellClick;
            // 
            // FrmCalisanlar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(776, 478);
            Controls.Add(dgvCalisanlar);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(label1);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(chkAktif);
            Controls.Add(dtpIseBaslama);
            Controls.Add(lblIseBaslama);
            Controls.Add(txtGorev);
            Controls.Add(lblGorev);
            Controls.Add(txtTelefon);
            Controls.Add(lblTelefon);
            Controls.Add(txtSoyad);
            Controls.Add(lblSoyad);
            Controls.Add(txtAd);
            Controls.Add(lblAd);
            Name = "FrmCalisanlar";
            Text = "GameHub - Çalışan Yönetimi";
            Load += FrmCalisanlar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCalisanlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAd;
        private TextBox txtAd;
        private Label lblSoyad;
        private TextBox txtSoyad;
        private Label lblTelefon;
        private TextBox txtTelefon;
        private Label lblGorev;
        private TextBox txtGorev;
        private Label lblIseBaslama;
        private DateTimePicker dtpIseBaslama;
        private CheckBox chkAktif;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label label1;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvCalisanlar;
    }
}