namespace GameHub
{
    partial class FrmOdemeler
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
            lblRezervasyon = new Label();
            cmbRezervasyon = new ComboBox();
            lblSatis = new Label();
            cmbSatis = new ComboBox();
            lblTutar = new Label();
            txtTutar = new TextBox();
            lblYontem = new Label();
            cmbYontem = new ComboBox();
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            lblDurum = new Label();
            cmbDurum = new ComboBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvOdemeler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).BeginInit();
            SuspendLayout();
            // 
            // lblRezervasyon
            // 
            lblRezervasyon.AutoSize = true;
            lblRezervasyon.Location = new Point(12, 15);
            lblRezervasyon.Name = "lblRezervasyon";
            lblRezervasyon.Size = new Size(110, 25);
            lblRezervasyon.TabIndex = 0;
            lblRezervasyon.Text = "Rezervasyon";
            // 
            // cmbRezervasyon
            // 
            cmbRezervasyon.FormattingEnabled = true;
            cmbRezervasyon.Location = new Point(176, 12);
            cmbRezervasyon.Name = "cmbRezervasyon";
            cmbRezervasyon.Size = new Size(182, 33);
            cmbRezervasyon.TabIndex = 1;
            // 
            // lblSatis
            // 
            lblSatis.AutoSize = true;
            lblSatis.Location = new Point(12, 54);
            lblSatis.Name = "lblSatis";
            lblSatis.Size = new Size(96, 25);
            lblSatis.TabIndex = 2;
            lblSatis.Text = "Ürün Satışı";
            // 
            // cmbSatis
            // 
            cmbSatis.FormattingEnabled = true;
            cmbSatis.Location = new Point(176, 51);
            cmbSatis.Name = "cmbSatis";
            cmbSatis.Size = new Size(182, 33);
            cmbSatis.TabIndex = 3;
            // 
            // lblTutar
            // 
            lblTutar.AutoSize = true;
            lblTutar.Location = new Point(12, 93);
            lblTutar.Name = "lblTutar";
            lblTutar.Size = new Size(120, 25);
            lblTutar.TabIndex = 4;
            lblTutar.Text = "Ödeme Tutarı";
            // 
            // txtTutar
            // 
            txtTutar.Location = new Point(176, 90);
            txtTutar.Name = "txtTutar";
            txtTutar.Size = new Size(150, 31);
            txtTutar.TabIndex = 5;
            // 
            // lblYontem
            // 
            lblYontem.AutoSize = true;
            lblYontem.Location = new Point(12, 130);
            lblYontem.Name = "lblYontem";
            lblYontem.Size = new Size(140, 25);
            lblYontem.TabIndex = 6;
            lblYontem.Text = "Ödeme Yöntemi";
            // 
            // cmbYontem
            // 
            cmbYontem.FormattingEnabled = true;
            cmbYontem.Location = new Point(176, 127);
            cmbYontem.Name = "cmbYontem";
            cmbYontem.Size = new Size(182, 33);
            cmbYontem.TabIndex = 7;
            // 
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(12, 171);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(116, 25);
            lblTarih.TabIndex = 8;
            lblTarih.Text = "Ödeme Tarihi";
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(176, 166);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(252, 31);
            dtpTarih.TabIndex = 9;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 206);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(141, 25);
            lblDurum.TabIndex = 10;
            lblDurum.Text = "Ödeme Durumu";
            // 
            // cmbDurum
            // 
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(176, 203);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(182, 33);
            cmbDurum.TabIndex = 11;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(460, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 12;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(460, 52);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 13;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(460, 92);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 14;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(460, 132);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 15;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(614, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(39, 25);
            lblAra.TabIndex = 16;
            lblAra.Text = "Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(659, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 17;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(633, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 18;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvOdemeler
            // 
            dgvOdemeler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOdemeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOdemeler.Location = new Point(12, 242);
            dgvOdemeler.Name = "dgvOdemeler";
            dgvOdemeler.RowHeadersWidth = 62;
            dgvOdemeler.Size = new Size(824, 223);
            dgvOdemeler.TabIndex = 19;
            dgvOdemeler.CellClick += dgvOdemeler_CellClick;
            // 
            // FrmOdemeler
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(848, 477);
            Controls.Add(dgvOdemeler);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(cmbDurum);
            Controls.Add(lblDurum);
            Controls.Add(dtpTarih);
            Controls.Add(lblTarih);
            Controls.Add(cmbYontem);
            Controls.Add(lblYontem);
            Controls.Add(txtTutar);
            Controls.Add(lblTutar);
            Controls.Add(cmbSatis);
            Controls.Add(lblSatis);
            Controls.Add(cmbRezervasyon);
            Controls.Add(lblRezervasyon);
            Name = "FrmOdemeler";
            Text = "GameHub - Ödemeler Yönetimi";
            Load += FrmOdemeler_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRezervasyon;
        private ComboBox cmbRezervasyon;
        private Label lblSatis;
        private ComboBox cmbSatis;
        private Label lblTutar;
        private TextBox txtTutar;
        private Label lblYontem;
        private ComboBox cmbYontem;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Label lblDurum;
        private ComboBox cmbDurum;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvOdemeler;
    }
}