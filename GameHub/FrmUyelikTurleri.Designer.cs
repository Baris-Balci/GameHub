namespace GameHub
{
    partial class FrmUyelikTurleri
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
            lblUyelikAdi = new Label();
            txtUyelikAdi = new TextBox();
            lblAciklama = new Label();
            txtAciklama = new TextBox();
            lblAylikUcret = new Label();
            txtAylikUcret = new TextBox();
            chkAktif = new CheckBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvUyelikTurleri = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvUyelikTurleri).BeginInit();
            SuspendLayout();
            // 
            // lblUyelikAdi
            // 
            lblUyelikAdi.AutoSize = true;
            lblUyelikAdi.Location = new Point(12, 15);
            lblUyelikAdi.Name = "lblUyelikAdi";
            lblUyelikAdi.Size = new Size(91, 25);
            lblUyelikAdi.TabIndex = 0;
            lblUyelikAdi.Text = "Üyelik Adı";
            // 
            // txtUyelikAdi
            // 
            txtUyelikAdi.Location = new Point(135, 12);
            txtUyelikAdi.Name = "txtUyelikAdi";
            txtUyelikAdi.Size = new Size(150, 31);
            txtUyelikAdi.TabIndex = 1;
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(12, 52);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(83, 25);
            lblAciklama.TabIndex = 2;
            lblAciklama.Text = "Açıklama";
            // 
            // txtAciklama
            // 
            txtAciklama.Location = new Point(135, 49);
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(150, 31);
            txtAciklama.TabIndex = 3;
            // 
            // lblAylikUcret
            // 
            lblAylikUcret.AutoSize = true;
            lblAylikUcret.Location = new Point(12, 89);
            lblAylikUcret.Name = "lblAylikUcret";
            lblAylikUcret.Size = new Size(96, 25);
            lblAylikUcret.TabIndex = 4;
            lblAylikUcret.Text = "Aylık Ücret";
            // 
            // txtAylikUcret
            // 
            txtAylikUcret.Location = new Point(135, 86);
            txtAylikUcret.Name = "txtAylikUcret";
            txtAylikUcret.Size = new Size(150, 31);
            txtAylikUcret.TabIndex = 5;
            // 
            // chkAktif
            // 
            chkAktif.AutoSize = true;
            chkAktif.Location = new Point(135, 123);
            chkAktif.Name = "chkAktif";
            chkAktif.Size = new Size(75, 29);
            chkAktif.TabIndex = 6;
            chkAktif.Text = "Aktif";
            chkAktif.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(340, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(340, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 8;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(340, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 9;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(340, 132);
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
            lblAra.Location = new Point(472, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(131, 25);
            lblAra.TabIndex = 11;
            lblAra.Text = "Üyelik Türü Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(609, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 12;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(551, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 13;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvUyelikTurleri
            // 
            dgvUyelikTurleri.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUyelikTurleri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUyelikTurleri.Location = new Point(12, 172);
            dgvUyelikTurleri.Name = "dgvUyelikTurleri";
            dgvUyelikTurleri.RowHeadersWidth = 62;
            dgvUyelikTurleri.Size = new Size(776, 266);
            dgvUyelikTurleri.TabIndex = 14;
            dgvUyelikTurleri.CellClick += dgvUyelikTurleri_CellClick;
            // 
            // FrmUyelikTurleri
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvUyelikTurleri);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(chkAktif);
            Controls.Add(txtAylikUcret);
            Controls.Add(lblAylikUcret);
            Controls.Add(txtAciklama);
            Controls.Add(lblAciklama);
            Controls.Add(txtUyelikAdi);
            Controls.Add(lblUyelikAdi);
            Name = "FrmUyelikTurleri";
            Text = "GameHub - Üyelik Türleri Yönetimi";
            Load += FrmUyelikTurleri_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUyelikTurleri).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUyelikAdi;
        private TextBox txtUyelikAdi;
        private Label lblAciklama;
        private TextBox txtAciklama;
        private Label lblAylikUcret;
        private TextBox txtAylikUcret;
        private CheckBox chkAktif;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvUyelikTurleri;
    }
}