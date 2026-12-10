namespace GameHub
{
    partial class FrmUrunSatislari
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
            lblCalisan = new Label();
            cmbCalisan = new ComboBox();
            lblMusteri = new Label();
            cmbMusteri = new ComboBox();
            lblUrun = new Label();
            cmbUrun = new ComboBox();
            lblMiktar = new Label();
            txtMiktar = new TextBox();
            lblBirimFiyat = new Label();
            txtBirimFiyat = new TextBox();
            lblToplam = new Label();
            txtToplam = new TextBox();
            lblOdemeYontemi = new Label();
            cmbOdemeYontemi = new ComboBox();
            btnKaydet = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvSatislar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvSatislar).BeginInit();
            SuspendLayout();
            // 
            // lblCalisan
            // 
            lblCalisan.AutoSize = true;
            lblCalisan.Location = new Point(12, 15);
            lblCalisan.Name = "lblCalisan";
            lblCalisan.Size = new Size(67, 25);
            lblCalisan.TabIndex = 0;
            lblCalisan.Text = "Çalışan";
            // 
            // cmbCalisan
            // 
            cmbCalisan.FormattingEnabled = true;
            cmbCalisan.Location = new Point(164, 12);
            cmbCalisan.Name = "cmbCalisan";
            cmbCalisan.Size = new Size(182, 33);
            cmbCalisan.TabIndex = 1;
            // 
            // lblMusteri
            // 
            lblMusteri.AutoSize = true;
            lblMusteri.Location = new Point(12, 54);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Size = new Size(71, 25);
            lblMusteri.TabIndex = 2;
            lblMusteri.Text = "Müşteri";
            // 
            // cmbMusteri
            // 
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(164, 51);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(182, 33);
            cmbMusteri.TabIndex = 3;
            // 
            // lblUrun
            // 
            lblUrun.AutoSize = true;
            lblUrun.Location = new Point(12, 93);
            lblUrun.Name = "lblUrun";
            lblUrun.Size = new Size(50, 25);
            lblUrun.TabIndex = 4;
            lblUrun.Text = "Ürün";
            // 
            // cmbUrun
            // 
            cmbUrun.FormattingEnabled = true;
            cmbUrun.Location = new Point(164, 90);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(182, 33);
            cmbUrun.TabIndex = 5;
            cmbUrun.SelectedIndexChanged += cmbUrun_SelectedIndexChanged;
            // 
            // lblMiktar
            // 
            lblMiktar.AutoSize = true;
            lblMiktar.Location = new Point(12, 132);
            lblMiktar.Name = "lblMiktar";
            lblMiktar.Size = new Size(62, 25);
            lblMiktar.TabIndex = 6;
            lblMiktar.Text = "Miktar";
            // 
            // txtMiktar
            // 
            txtMiktar.Location = new Point(164, 129);
            txtMiktar.Name = "txtMiktar";
            txtMiktar.Size = new Size(150, 31);
            txtMiktar.TabIndex = 7;
            txtMiktar.TextChanged += txtMiktar_TextChanged;
            // 
            // lblBirimFiyat
            // 
            lblBirimFiyat.AutoSize = true;
            lblBirimFiyat.Location = new Point(12, 169);
            lblBirimFiyat.Name = "lblBirimFiyat";
            lblBirimFiyat.Size = new Size(94, 25);
            lblBirimFiyat.TabIndex = 8;
            lblBirimFiyat.Text = "Birim Fiyat";
            // 
            // txtBirimFiyat
            // 
            txtBirimFiyat.Location = new Point(164, 166);
            txtBirimFiyat.Name = "txtBirimFiyat";
            txtBirimFiyat.ReadOnly = true;
            txtBirimFiyat.Size = new Size(150, 31);
            txtBirimFiyat.TabIndex = 9;
            // 
            // lblToplam
            // 
            lblToplam.AutoSize = true;
            lblToplam.Location = new Point(12, 206);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(115, 25);
            lblToplam.TabIndex = 10;
            lblToplam.Text = "Toplam Tutar";
            // 
            // txtToplam
            // 
            txtToplam.Location = new Point(164, 203);
            txtToplam.Name = "txtToplam";
            txtToplam.ReadOnly = true;
            txtToplam.Size = new Size(150, 31);
            txtToplam.TabIndex = 11;
            // 
            // lblOdemeYontemi
            // 
            lblOdemeYontemi.AutoSize = true;
            lblOdemeYontemi.Location = new Point(12, 243);
            lblOdemeYontemi.Name = "lblOdemeYontemi";
            lblOdemeYontemi.Size = new Size(140, 25);
            lblOdemeYontemi.TabIndex = 12;
            lblOdemeYontemi.Text = "Ödeme Yöntemi";
            // 
            // cmbOdemeYontemi
            // 
            cmbOdemeYontemi.FormattingEnabled = true;
            cmbOdemeYontemi.Location = new Point(164, 240);
            cmbOdemeYontemi.Name = "cmbOdemeYontemi";
            cmbOdemeYontemi.Size = new Size(182, 33);
            cmbOdemeYontemi.TabIndex = 13;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(395, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(139, 34);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "Satışı Tamamla";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(395, 52);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(139, 34);
            btnTemizle.TabIndex = 15;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(395, 129);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(81, 25);
            lblAra.TabIndex = 16;
            lblAra.Text = "Satış Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(499, 126);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 17;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(437, 163);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 18;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvSatislar
            // 
            dgvSatislar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSatislar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSatislar.Location = new Point(12, 290);
            dgvSatislar.Name = "dgvSatislar";
            dgvSatislar.RowHeadersWidth = 62;
            dgvSatislar.Size = new Size(776, 225);
            dgvSatislar.TabIndex = 19;
            // 
            // FrmUrunSatislari
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 529);
            Controls.Add(dgvSatislar);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnKaydet);
            Controls.Add(cmbOdemeYontemi);
            Controls.Add(lblOdemeYontemi);
            Controls.Add(txtToplam);
            Controls.Add(lblToplam);
            Controls.Add(txtBirimFiyat);
            Controls.Add(lblBirimFiyat);
            Controls.Add(txtMiktar);
            Controls.Add(lblMiktar);
            Controls.Add(cmbUrun);
            Controls.Add(lblUrun);
            Controls.Add(cmbMusteri);
            Controls.Add(lblMusteri);
            Controls.Add(cmbCalisan);
            Controls.Add(lblCalisan);
            Name = "FrmUrunSatislari";
            Text = "GameHub - Ürün Satışları Yönetimi";
            Load += FrmUrunSatislari_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSatislar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCalisan;
        private ComboBox cmbCalisan;
        private Label lblMusteri;
        private ComboBox cmbMusteri;
        private Label lblUrun;
        private ComboBox cmbUrun;
        private Label lblMiktar;
        private TextBox txtMiktar;
        private Label lblBirimFiyat;
        private TextBox txtBirimFiyat;
        private Label lblToplam;
        private TextBox txtToplam;
        private Label lblOdemeYontemi;
        private ComboBox cmbOdemeYontemi;
        private Button btnKaydet;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvSatislar;
    }
}