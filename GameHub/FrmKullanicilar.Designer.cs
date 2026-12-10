namespace GameHub
{
    partial class FrmKullanicilar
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
            lblRol = new Label();
            cmbRol = new ComboBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblParola = new Label();
            txtParola = new TextBox();
            chkAktif = new CheckBox();
            btnKaydet = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvKullanicilar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).BeginInit();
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
            cmbCalisan.Location = new Point(148, 12);
            cmbCalisan.Name = "cmbCalisan";
            cmbCalisan.Size = new Size(182, 33);
            cmbCalisan.TabIndex = 1;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(12, 54);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(37, 25);
            lblRol.TabIndex = 2;
            lblRol.Text = "Rol";
            // 
            // cmbRol
            // 
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(148, 51);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(182, 33);
            cmbRol.TabIndex = 3;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(12, 93);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(107, 25);
            lblKullaniciAdi.TabIndex = 4;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(148, 90);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(150, 31);
            txtKullaniciAdi.TabIndex = 5;
            // 
            // lblParola
            // 
            lblParola.AutoSize = true;
            lblParola.Location = new Point(12, 130);
            lblParola.Name = "lblParola";
            lblParola.Size = new Size(60, 25);
            lblParola.TabIndex = 6;
            lblParola.Text = "Parola";
            // 
            // txtParola
            // 
            txtParola.Location = new Point(148, 127);
            txtParola.Name = "txtParola";
            txtParola.Size = new Size(150, 31);
            txtParola.TabIndex = 7;
            txtParola.UseSystemPasswordChar = true;
            // 
            // chkAktif
            // 
            chkAktif.AutoSize = true;
            chkAktif.Location = new Point(148, 164);
            chkAktif.Name = "chkAktif";
            chkAktif.Size = new Size(75, 29);
            chkAktif.TabIndex = 8;
            chkAktif.Text = "Aktif";
            chkAktif.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(391, 12);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 9;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(391, 54);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 10;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(391, 94);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 11;
            btnSil.Text = "Pasifleştir";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(391, 134);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(112, 34);
            btnTemizle.TabIndex = 12;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(544, 15);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(107, 25);
            lblAra.TabIndex = 13;
            lblAra.Text = "Kullanıcı Ara";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(657, 12);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 14;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(608, 49);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 15;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // dgvKullanicilar
            // 
            dgvKullanicilar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKullanicilar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKullanicilar.Location = new Point(12, 199);
            dgvKullanicilar.Name = "dgvKullanicilar";
            dgvKullanicilar.RowHeadersWidth = 62;
            dgvKullanicilar.Size = new Size(793, 239);
            dgvKullanicilar.TabIndex = 16;
            dgvKullanicilar.CellClick += dgvKullanicilar_CellClick;
            // 
            // FrmKullanicilar
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(817, 450);
            Controls.Add(dgvKullanicilar);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnKaydet);
            Controls.Add(chkAktif);
            Controls.Add(txtParola);
            Controls.Add(lblParola);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(cmbRol);
            Controls.Add(lblRol);
            Controls.Add(cmbCalisan);
            Controls.Add(lblCalisan);
            Name = "FrmKullanicilar";
            Text = "GameHub - Kullanıcı Yönetimi";
            Load += FrmKullanicilar_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKullanicilar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCalisan;
        private ComboBox cmbCalisan;
        private Label lblRol;
        private ComboBox cmbRol;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblParola;
        private TextBox txtParola;
        private CheckBox chkAktif;
        private Button btnKaydet;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvKullanicilar;
    }
}