namespace GameHub
{
    partial class FrmIadeOdemeleri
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
            lblOdeme = new Label();
            cmbOdeme = new ComboBox();
            lblCalisan = new Label();
            cmbCalisan = new ComboBox();
            lblIadeTutari = new Label();
            txtIadeTutari = new TextBox();
            lblIadeNedeni = new Label();
            txtIadeNedeni = new TextBox();
            lblIadeTarihi = new Label();
            dtpIadeTarihi = new DateTimePicker();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvIadeOdemeleri = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvIadeOdemeleri).BeginInit();
            SuspendLayout();
            // 
            // lblOdeme
            // 
            lblOdeme.AutoSize = true;
            lblOdeme.Location = new Point(12, 15);
            lblOdeme.Name = "lblOdeme";
            lblOdeme.Size = new Size(71, 25);
            lblOdeme.TabIndex = 0;
            lblOdeme.Text = "Ödeme";
            // 
            // cmbOdeme
            // 
            cmbOdeme.FormattingEnabled = true;
            cmbOdeme.Location = new Point(152, 12);
            cmbOdeme.Name = "cmbOdeme";
            cmbOdeme.Size = new Size(182, 33);
            cmbOdeme.TabIndex = 1;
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
            cmbCalisan.Location = new Point(152, 51);
            cmbCalisan.Name = "cmbCalisan";
            cmbCalisan.Size = new Size(182, 33);
            cmbCalisan.TabIndex = 3;
            // 
            // lblIadeTutari
            // 
            lblIadeTutari.AutoSize = true;
            lblIadeTutari.Location = new Point(12, 93);
            lblIadeTutari.Name = "lblIadeTutari";
            lblIadeTutari.Size = new Size(95, 25);
            lblIadeTutari.TabIndex = 4;
            lblIadeTutari.Text = "İade Tutarı";
            // 
            // txtIadeTutari
            // 
            txtIadeTutari.Location = new Point(152, 90);
            txtIadeTutari.Name = "txtIadeTutari";
            txtIadeTutari.Size = new Size(150, 31);
            txtIadeTutari.TabIndex = 5;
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
            txtIadeNedeni.Location = new Point(152, 127);
            txtIadeNedeni.Name = "txtIadeNedeni";
            txtIadeNedeni.Size = new Size(150, 31);
            txtIadeNedeni.TabIndex = 7;
            // 
            // lblIadeTarihi
            // 
            lblIadeTarihi.AutoSize = true;
            lblIadeTarihi.Location = new Point(12, 169);
            lblIadeTarihi.Name = "lblIadeTarihi";
            lblIadeTarihi.Size = new Size(91, 25);
            lblIadeTarihi.TabIndex = 8;
            lblIadeTarihi.Text = "İade Tarihi";
            // 
            // dtpIadeTarihi
            // 
            dtpIadeTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            dtpIadeTarihi.Format = DateTimePickerFormat.Custom;
            dtpIadeTarihi.Location = new Point(152, 164);
            dtpIadeTarihi.Name = "dtpIadeTarihi";
            dtpIadeTarihi.ShowUpDown = true;
            dtpIadeTarihi.Size = new Size(182, 31);
            dtpIadeTarihi.TabIndex = 9;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(365, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 10;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(365, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 11;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(365, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 12;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(365, 132);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 13;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(518, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(39, 25);
            lblAra.TabIndex = 14;
            lblAra.Text = "Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(574, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 15;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(536, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 16;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvIadeOdemeleri
            // 
            dgvIadeOdemeleri.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvIadeOdemeleri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIadeOdemeleri.Location = new Point(12, 201);
            dgvIadeOdemeleri.Name = "dgvIadeOdemeleri";
            dgvIadeOdemeleri.RowHeadersWidth = 62;
            dgvIadeOdemeleri.Size = new Size(776, 237);
            dgvIadeOdemeleri.TabIndex = 17;
            dgvIadeOdemeleri.CellClick += dgvIadeOdemeleri_CellClick;
            // 
            // FrmIadeOdemeleri
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvIadeOdemeleri);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(dtpIadeTarihi);
            Controls.Add(lblIadeTarihi);
            Controls.Add(txtIadeNedeni);
            Controls.Add(lblIadeNedeni);
            Controls.Add(txtIadeTutari);
            Controls.Add(lblIadeTutari);
            Controls.Add(cmbCalisan);
            Controls.Add(lblCalisan);
            Controls.Add(cmbOdeme);
            Controls.Add(lblOdeme);
            Name = "FrmIadeOdemeleri";
            Text = "GameHub - İade Ödemeleri Yönetimi";
            Load += FrmIadeOdemeleri_Load;
            ((System.ComponentModel.ISupportInitialize)dgvIadeOdemeleri).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOdeme;
        private ComboBox cmbOdeme;
        private Label lblCalisan;
        private ComboBox cmbCalisan;
        private Label lblIadeTutari;
        private TextBox txtIadeTutari;
        private Label lblIadeNedeni;
        private TextBox txtIadeNedeni;
        private Label lblIadeTarihi;
        private DateTimePicker dtpIadeTarihi;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvIadeOdemeleri;
    }
}