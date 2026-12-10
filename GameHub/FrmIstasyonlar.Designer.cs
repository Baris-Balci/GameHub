namespace GameHub
{
    partial class FrmIstasyonlar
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
            lblIstasyonAdi = new Label();
            txtIstasyonAdi = new TextBox();
            lblIstasyonTuru = new Label();
            cmbIstasyonTuru = new ComboBox();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            lblSaatlikUcret = new Label();
            txtSaatlikUcret = new TextBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvIstasyonlar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvIstasyonlar).BeginInit();
            SuspendLayout();
            // 
            // lblIstasyonAdi
            // 
            lblIstasyonAdi.AutoSize = true;
            lblIstasyonAdi.Location = new Point(4, 15);
            lblIstasyonAdi.Name = "lblIstasyonAdi";
            lblIstasyonAdi.Size = new Size(110, 25);
            lblIstasyonAdi.TabIndex = 0;
            lblIstasyonAdi.Text = "İstasyon Adı";
            // 
            // txtIstasyonAdi
            // 
            txtIstasyonAdi.Location = new Point(128, 12);
            txtIstasyonAdi.Name = "txtIstasyonAdi";
            txtIstasyonAdi.Size = new Size(150, 31);
            txtIstasyonAdi.TabIndex = 1;
            // 
            // lblIstasyonTuru
            // 
            lblIstasyonTuru.AutoSize = true;
            lblIstasyonTuru.Location = new Point(4, 52);
            lblIstasyonTuru.Name = "lblIstasyonTuru";
            lblIstasyonTuru.Size = new Size(118, 25);
            lblIstasyonTuru.TabIndex = 2;
            lblIstasyonTuru.Text = "İstasyon Türü";
            // 
            // cmbIstasyonTuru
            // 
            cmbIstasyonTuru.FormattingEnabled = true;
            cmbIstasyonTuru.Location = new Point(128, 49);
            cmbIstasyonTuru.Name = "cmbIstasyonTuru";
            cmbIstasyonTuru.Size = new Size(182, 33);
            cmbIstasyonTuru.TabIndex = 3;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(4, 91);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(67, 25);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Durum";
            // 
            // cmbDurum
            // 
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(128, 88);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(182, 33);
            cmbDurum.TabIndex = 5;
            // 
            // lblSaatlikUcret
            // 
            lblSaatlikUcret.AutoSize = true;
            lblSaatlikUcret.Location = new Point(4, 130);
            lblSaatlikUcret.Name = "lblSaatlikUcret";
            lblSaatlikUcret.Size = new Size(109, 25);
            lblSaatlikUcret.TabIndex = 6;
            lblSaatlikUcret.Text = "Saatlik Ücret";
            // 
            // txtSaatlikUcret
            // 
            txtSaatlikUcret.Location = new Point(128, 127);
            txtSaatlikUcret.Name = "txtSaatlikUcret";
            txtSaatlikUcret.Size = new Size(150, 31);
            txtSaatlikUcret.TabIndex = 7;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(333, 6);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(333, 48);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 9;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(333, 88);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 10;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(333, 128);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 11;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(480, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(110, 25);
            lblAra.TabIndex = 12;
            lblAra.Text = "İstasyon Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(596, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 13;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(538, 52);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 14;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvIstasyonlar
            // 
            dgvIstasyonlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIstasyonlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIstasyonlar.Location = new Point(12, 177);
            dgvIstasyonlar.Name = "dgvIstasyonlar";
            dgvIstasyonlar.RowHeadersWidth = 62;
            dgvIstasyonlar.Size = new Size(776, 261);
            dgvIstasyonlar.TabIndex = 15;
            dgvIstasyonlar.CellClick += dgvIstasyonlar_CellClick;
            // 
            // FrmIstasyonlar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvIstasyonlar);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(txtSaatlikUcret);
            Controls.Add(lblSaatlikUcret);
            Controls.Add(cmbDurum);
            Controls.Add(lblDurum);
            Controls.Add(cmbIstasyonTuru);
            Controls.Add(lblIstasyonTuru);
            Controls.Add(txtIstasyonAdi);
            Controls.Add(lblIstasyonAdi);
            Name = "FrmIstasyonlar";
            Text = "GameHub - İstasyon Yönetimi";
            Load += FrmIstasyonlar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvIstasyonlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIstasyonAdi;
        private TextBox txtIstasyonAdi;
        private Label lblIstasyonTuru;
        private ComboBox cmbIstasyonTuru;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Label lblSaatlikUcret;
        private TextBox txtSaatlikUcret;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvIstasyonlar;
    }
}