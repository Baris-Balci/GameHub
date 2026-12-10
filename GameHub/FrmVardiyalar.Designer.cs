namespace GameHub
{
    partial class FrmVardiyalar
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
            lblVardiyaAdi = new Label();
            txtVardiyaAdi = new TextBox();
            lblBaslangic = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBitis = new Label();
            dtpBitis = new DateTimePicker();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvVardiyalar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvVardiyalar).BeginInit();
            SuspendLayout();
            // 
            // lblVardiyaAdi
            // 
            lblVardiyaAdi.AutoSize = true;
            lblVardiyaAdi.Location = new Point(12, 15);
            lblVardiyaAdi.Name = "lblVardiyaAdi";
            lblVardiyaAdi.Size = new Size(102, 25);
            lblVardiyaAdi.TabIndex = 0;
            lblVardiyaAdi.Text = "Vardiya Adı";
            // 
            // txtVardiyaAdi
            // 
            txtVardiyaAdi.Location = new Point(187, 12);
            txtVardiyaAdi.Name = "txtVardiyaAdi";
            txtVardiyaAdi.Size = new Size(150, 31);
            txtVardiyaAdi.TabIndex = 1;
            // 
            // lblBaslangic
            // 
            lblBaslangic.AutoSize = true;
            lblBaslangic.Location = new Point(12, 54);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(128, 25);
            lblBaslangic.TabIndex = 2;
            lblBaslangic.Text = "Başlangıç Saati";
            // 
            // dtpBaslangic
            // 
            dtpBaslangic.Format = DateTimePickerFormat.Time;
            dtpBaslangic.Location = new Point(187, 49);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.ShowUpDown = true;
            dtpBaslangic.Size = new Size(150, 31);
            dtpBaslangic.TabIndex = 3;
            // 
            // lblBitis
            // 
            lblBitis.AutoSize = true;
            lblBitis.Location = new Point(12, 91);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(87, 25);
            lblBitis.TabIndex = 4;
            lblBitis.Text = "Bitiş Saati";
            // 
            // dtpBitis
            // 
            dtpBitis.Format = DateTimePickerFormat.Time;
            dtpBitis.Location = new Point(187, 86);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.ShowUpDown = true;
            dtpBitis.Size = new Size(150, 31);
            dtpBitis.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(390, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(390, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 7;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(390, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 8;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(390, 132);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 9;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(532, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(102, 25);
            lblAra.TabIndex = 10;
            lblAra.Text = "Vardiya Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(640, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 11;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(586, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 12;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvVardiyalar
            // 
            dgvVardiyalar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVardiyalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVardiyalar.Location = new Point(12, 172);
            dgvVardiyalar.Name = "dgvVardiyalar";
            dgvVardiyalar.RowHeadersWidth = 62;
            dgvVardiyalar.Size = new Size(781, 266);
            dgvVardiyalar.TabIndex = 13;
            dgvVardiyalar.CellClick += dgvVardiyalar_CellClick;
            // 
            // FrmVardiyalar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(805, 450);
            Controls.Add(dgvVardiyalar);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(dtpBitis);
            Controls.Add(lblBitis);
            Controls.Add(dtpBaslangic);
            Controls.Add(lblBaslangic);
            Controls.Add(txtVardiyaAdi);
            Controls.Add(lblVardiyaAdi);
            Name = "FrmVardiyalar";
            Text = "GameHub - Vardiya Yönetimi";
            Load += FrmVardiyalar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVardiyalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVardiyaAdi;
        private TextBox txtVardiyaAdi;
        private Label lblBaslangic;
        private DateTimePicker dtpBaslangic;
        private Label lblBitis;
        private DateTimePicker dtpBitis;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvVardiyalar;
    }
}