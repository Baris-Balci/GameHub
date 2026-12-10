namespace GameHub
{
    partial class FrmMusteriler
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
            label1 = new Label();
            txtAd = new TextBox();
            label2 = new Label();
            txtSoyad = new TextBox();
            label3 = new Label();
            txtTelefon = new TextBox();
            label4 = new Label();
            txtEposta = new TextBox();
            dgvMusteriler = new DataGridView();
            btnKaydet = new Button();
            btnSil = new Button();
            btnGuncelle = new Button();
            label5 = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 25);
            label1.Name = "label1";
            label1.Size = new Size(39, 25);
            label1.TabIndex = 0;
            label1.Text = "Ad:";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(126, 19);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(150, 31);
            txtAd.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 62);
            label2.Name = "label2";
            label2.Size = new Size(66, 25);
            label2.TabIndex = 2;
            label2.Text = "Soyad:";
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(126, 56);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(150, 31);
            txtSoyad.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 102);
            label3.Name = "label3";
            label3.Size = new Size(72, 25);
            label3.TabIndex = 4;
            label3.Text = "Telefon:";
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(126, 96);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(150, 31);
            txtTelefon.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 142);
            label4.Name = "label4";
            label4.Size = new Size(77, 25);
            label4.TabIndex = 6;
            label4.Text = "E-posta:";
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(126, 136);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(150, 31);
            txtEposta.TabIndex = 7;
            // 
            // dgvMusteriler
            // 
            dgvMusteriler.AllowUserToAddRows = false;
            dgvMusteriler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMusteriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMusteriler.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMusteriler.Location = new Point(12, 193);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.RowHeadersWidth = 62;
            dgvMusteriler.Size = new Size(776, 245);
            dgvMusteriler.TabIndex = 8;
            dgvMusteriler.CellContentClick += dgvMusteriler_CellContentClick;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(302, 13);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(112, 34);
            btnKaydet.TabIndex = 9;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(302, 53);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(112, 34);
            btnSil.TabIndex = 10;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(302, 93);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(112, 34);
            btnGuncelle.TabIndex = 11;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(460, 25);
            label5.Name = "label5";
            label5.Size = new Size(107, 25);
            label5.TabIndex = 12;
            label5.Text = "Müşteri Ara:";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(573, 22);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(150, 31);
            txtAra.TabIndex = 13;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(520, 59);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(112, 34);
            btnAra.TabIndex = 14;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;
            // 
            // FrmMusteriler
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(label5);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(dgvMusteriler);
            Controls.Add(txtEposta);
            Controls.Add(label4);
            Controls.Add(txtTelefon);
            Controls.Add(label3);
            Controls.Add(txtSoyad);
            Controls.Add(label2);
            Controls.Add(txtAd);
            Controls.Add(label1);
            Name = "FrmMusteriler";
            Text = "GameHub - Müşteri Yönetimi";
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtAd;
        private Label label2;
        private TextBox txtSoyad;
        private Label label3;
        private TextBox txtTelefon;
        private Label label4;
        private TextBox txtEposta;
        private DataGridView dgvMusteriler;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnGuncelle;
        private Label label5;
        private TextBox txtAra;
        private Button btnAra;
    }
}