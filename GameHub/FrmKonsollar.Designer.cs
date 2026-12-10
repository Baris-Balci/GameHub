namespace GameHub
{
    partial class FrmKonsollar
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
            lblModel = new Label();
            txtModel = new TextBox();
            lblKontrolcu = new Label();
            txtKontrolcu = new TextBox();
            lblEkran = new Label();
            txtEkran = new TextBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvKonsollar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKonsollar).BeginInit();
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
            cmbIstasyon.Location = new Point(160, 15);
            cmbIstasyon.Name = "cmbIstasyon";
            cmbIstasyon.Size = new Size(182, 33);
            cmbIstasyon.TabIndex = 1;
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Location = new Point(12, 54);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(126, 25);
            lblModel.TabIndex = 2;
            lblModel.Text = "Konsol Modeli";
            // 
            // txtModel
            // 
            txtModel.Location = new Point(160, 54);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(150, 31);
            txtModel.TabIndex = 3;
            // 
            // lblKontrolcu
            // 
            lblKontrolcu.AutoSize = true;
            lblKontrolcu.Location = new Point(12, 94);
            lblKontrolcu.Name = "lblKontrolcu";
            lblKontrolcu.Size = new Size(137, 25);
            lblKontrolcu.TabIndex = 4;
            lblKontrolcu.Text = "Kontrolcü Sayısı";
            // 
            // txtKontrolcu
            // 
            txtKontrolcu.Location = new Point(160, 91);
            txtKontrolcu.Name = "txtKontrolcu";
            txtKontrolcu.Size = new Size(150, 31);
            txtKontrolcu.TabIndex = 5;
            // 
            // lblEkran
            // 
            lblEkran.AutoSize = true;
            lblEkran.Location = new Point(12, 131);
            lblEkran.Name = "lblEkran";
            lblEkran.Size = new Size(105, 25);
            lblEkran.TabIndex = 6;
            lblEkran.Text = "Ekran Bilgisi";
            // 
            // txtEkran
            // 
            txtEkran.Location = new Point(160, 128);
            txtEkran.Name = "txtEkran";
            txtEkran.Size = new Size(150, 31);
            txtEkran.TabIndex = 7;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(359, 15);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 8;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(359, 55);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 9;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(359, 95);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 10;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(359, 135);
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
            lblAra.Location = new Point(501, 21);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(98, 25);
            lblAra.TabIndex = 12;
            lblAra.Text = "Konsol Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(605, 18);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 13;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(553, 55);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 14;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvKonsollar
            // 
            dgvKonsollar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKonsollar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKonsollar.Location = new Point(12, 175);
            dgvKonsollar.Name = "dgvKonsollar";
            dgvKonsollar.RowHeadersWidth = 62;
            dgvKonsollar.Size = new Size(776, 263);
            dgvKonsollar.TabIndex = 15;
            dgvKonsollar.CellClick += dgvKonsollar_CellClick;
            // 
            // FrmKonsollar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvKonsollar);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(txtEkran);
            Controls.Add(lblEkran);
            Controls.Add(txtKontrolcu);
            Controls.Add(lblKontrolcu);
            Controls.Add(txtModel);
            Controls.Add(lblModel);
            Controls.Add(cmbIstasyon);
            Controls.Add(lblIstasyon);
            Name = "FrmKonsollar";
            Text = "GameHub - Konsol Yönetimi";
            Load += FrmKonsollar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKonsollar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblIstasyon;
        private ComboBox cmbIstasyon;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblKontrolcu;
        private TextBox txtKontrolcu;
        private Label lblEkran;
        private TextBox txtEkran;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvKonsollar;
    }
}