namespace GameHub
{
    partial class FrmBilgisayarlar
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
            lblIslemci = new Label();
            txtIslemci = new TextBox();
            lblRAM = new Label();
            txtRAM = new TextBox();
            lblEkranKarti = new Label();
            txtEkranKarti = new TextBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvBilgisayarlar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvBilgisayarlar).BeginInit();
            SuspendLayout();
            // 
            // lblIstasyon
            // 
            lblIstasyon.AutoSize = true;
            lblIstasyon.Location = new Point(12, 20);
            lblIstasyon.Name = "lblIstasyon";
            lblIstasyon.Size = new Size(78, 25);
            lblIstasyon.TabIndex = 0;
            lblIstasyon.Text = "İstasyon";
            // 
            // cmbIstasyon
            // 
            cmbIstasyon.FormattingEnabled = true;
            cmbIstasyon.Location = new Point(109, 12);
            cmbIstasyon.Name = "cmbIstasyon";
            cmbIstasyon.Size = new Size(182, 33);
            cmbIstasyon.TabIndex = 1;
            // 
            // lblIslemci
            // 
            lblIslemci.AutoSize = true;
            lblIslemci.Location = new Point(12, 57);
            lblIslemci.Name = "lblIslemci";
            lblIslemci.Size = new Size(66, 25);
            lblIslemci.TabIndex = 2;
            lblIslemci.Text = "İşlemci";
            // 
            // txtIslemci
            // 
            txtIslemci.Location = new Point(109, 51);
            txtIslemci.Name = "txtIslemci";
            txtIslemci.Size = new Size(150, 31);
            txtIslemci.TabIndex = 3;
            // 
            // lblRAM
            // 
            lblRAM.AutoSize = true;
            lblRAM.Location = new Point(12, 94);
            lblRAM.Name = "lblRAM";
            lblRAM.Size = new Size(88, 25);
            lblRAM.TabIndex = 4;
            lblRAM.Text = "RAM (GB)";
            // 
            // txtRAM
            // 
            txtRAM.Location = new Point(109, 88);
            txtRAM.Name = "txtRAM";
            txtRAM.Size = new Size(150, 31);
            txtRAM.TabIndex = 5;
            // 
            // lblEkranKarti
            // 
            lblEkranKarti.AutoSize = true;
            lblEkranKarti.Location = new Point(12, 128);
            lblEkranKarti.Name = "lblEkranKarti";
            lblEkranKarti.Size = new Size(95, 25);
            lblEkranKarti.TabIndex = 6;
            lblEkranKarti.Text = "Ekran Kartı";
            // 
            // txtEkranKarti
            // 
            txtEkranKarti.Location = new Point(109, 125);
            txtEkranKarti.Name = "txtEkranKarti";
            txtEkranKarti.Size = new Size(150, 31);
            txtEkranKarti.TabIndex = 7;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(330, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(330, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 9;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(330, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 10;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(330, 132);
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
            lblAra.Location = new Point(486, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(118, 25);
            lblAra.TabIndex = 12;
            lblAra.Text = "Bilgisayar Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(610, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 13;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(558, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 14;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvBilgisayarlar
            // 
            dgvBilgisayarlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBilgisayarlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBilgisayarlar.Location = new Point(12, 172);
            dgvBilgisayarlar.Name = "dgvBilgisayarlar";
            dgvBilgisayarlar.RowHeadersWidth = 62;
            dgvBilgisayarlar.Size = new Size(776, 266);
            dgvBilgisayarlar.TabIndex = 15;
            dgvBilgisayarlar.CellClick += dgvBilgisayarlar_CellClick;
            // 
            // FrmBilgisayarlar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvBilgisayarlar);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(txtEkranKarti);
            Controls.Add(lblEkranKarti);
            Controls.Add(txtRAM);
            Controls.Add(lblRAM);
            Controls.Add(txtIslemci);
            Controls.Add(lblIslemci);
            Controls.Add(cmbIstasyon);
            Controls.Add(lblIstasyon);
            Name = "FrmBilgisayarlar";
            Text = "GameHub - Bilgisayar Yönetimi";
            Load += FrmBilgisayarlar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBilgisayarlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIstasyon;
        private ComboBox cmbIstasyon;
        private Label lblIslemci;
        private TextBox txtIslemci;
        private Label lblRAM;
        private TextBox txtRAM;
        private Label lblEkranKarti;
        private TextBox txtEkranKarti;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvBilgisayarlar;
    }
}