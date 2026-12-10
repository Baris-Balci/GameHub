namespace GameHub
{
    partial class FrmCalisanVardiyalari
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
            lblVardiya = new Label();
            cmbVardiya = new ComboBox();
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvCalisanVardiyalari = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCalisanVardiyalari).BeginInit();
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
            cmbCalisan.Location = new Point(144, 12);
            cmbCalisan.Name = "cmbCalisan";
            cmbCalisan.Size = new Size(182, 33);
            cmbCalisan.TabIndex = 1;
            // 
            // lblVardiya
            // 
            lblVardiya.AutoSize = true;
            lblVardiya.Location = new Point(12, 54);
            lblVardiya.Name = "lblVardiya";
            lblVardiya.Size = new Size(70, 25);
            lblVardiya.TabIndex = 2;
            lblVardiya.Text = "Vardiya";
            // 
            // cmbVardiya
            // 
            cmbVardiya.FormattingEnabled = true;
            cmbVardiya.Location = new Point(144, 51);
            cmbVardiya.Name = "cmbVardiya";
            cmbVardiya.Size = new Size(182, 33);
            cmbVardiya.TabIndex = 3;
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(12, 95);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(48, 25);
            lblTarih.TabIndex = 4;
            lblTarih.Text = "Tarih";
            // 
            // dtpTarih
            // 
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(144, 90);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(182, 31);
            dtpTarih.TabIndex = 5;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(361, 15);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 6;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(361, 55);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 7;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(361, 95);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 8;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(361, 135);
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
            lblAra.Location = new Point(488, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(174, 25);
            lblAra.TabIndex = 10;
            lblAra.Text = "Çalışan / Vardiya Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(668, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 11;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(589, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 12;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvCalisanVardiyalari
            // 
            dgvCalisanVardiyalari.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCalisanVardiyalari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCalisanVardiyalari.Location = new Point(12, 175);
            dgvCalisanVardiyalari.Name = "dgvCalisanVardiyalari";
            dgvCalisanVardiyalari.RowHeadersWidth = 62;
            dgvCalisanVardiyalari.Size = new Size(805, 263);
            dgvCalisanVardiyalari.TabIndex = 13;
            dgvCalisanVardiyalari.CellClick += dgvCalisanVardiyalari_CellClick;
            // 
            // FrmCalisanVardiyalari
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 450);
            Controls.Add(dgvCalisanVardiyalari);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(dtpTarih);
            Controls.Add(lblTarih);
            Controls.Add(cmbVardiya);
            Controls.Add(lblVardiya);
            Controls.Add(cmbCalisan);
            Controls.Add(lblCalisan);
            Name = "FrmCalisanVardiyalari";
            Text = "GameHub - Çalışan/Vardiya Yönetimi";
            Load += FrmCalisanVardiyalari_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCalisanVardiyalari).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCalisan;
        private ComboBox cmbCalisan;
        private Label lblVardiya;
        private ComboBox cmbVardiya;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvCalisanVardiyalari;
    }
}