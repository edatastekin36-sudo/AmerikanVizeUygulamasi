namespace AmerikanVizeUygulamasi
{
    partial class OdemeİslemleriForm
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
            lblVizeBasvurusu = new Label();
            lblAd = new Label();
            lblSoyad = new Label();
            lblTarife = new Label();
            lblOdemeTarihi = new Label();
            lblOdemeYontemi = new Label();
            lblBaslık = new Label();
            lblArama = new Label();
            cboTarife = new ComboBox();
            cboOdemeYontemi = new ComboBox();
            cboVizeBasvurusu = new ComboBox();
            txtAra = new TextBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            btnAra = new Button();
            dgvOdemeler = new DataGridView();
            dtpOdemeTarihi = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).BeginInit();
            SuspendLayout();
            // 
            // lblVizeBasvurusu
            // 
            lblVizeBasvurusu.AutoSize = true;
            lblVizeBasvurusu.Location = new Point(32, 109);
            lblVizeBasvurusu.Name = "lblVizeBasvurusu";
            lblVizeBasvurusu.Size = new Size(106, 20);
            lblVizeBasvurusu.TabIndex = 0;
            lblVizeBasvurusu.Text = "Vize Başvurusu";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(32, 165);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(28, 20);
            lblAd.TabIndex = 1;
            lblAd.Text = "Ad";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(32, 211);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(50, 20);
            lblSoyad.TabIndex = 2;
            lblSoyad.Text = "Soyad";
            // 
            // lblTarife
            // 
            lblTarife.AutoSize = true;
            lblTarife.Location = new Point(417, 101);
            lblTarife.Name = "lblTarife";
            lblTarife.Size = new Size(89, 20);
            lblTarife.TabIndex = 3;
            lblTarife.Text = "Harç tarifesi";
            // 
            // lblOdemeTarihi
            // 
            lblOdemeTarihi.AutoSize = true;
            lblOdemeTarihi.Location = new Point(417, 162);
            lblOdemeTarihi.Name = "lblOdemeTarihi";
            lblOdemeTarihi.Size = new Size(97, 20);
            lblOdemeTarihi.TabIndex = 4;
            lblOdemeTarihi.Text = "Ödeme Tarihi";
            // 
            // lblOdemeYontemi
            // 
            lblOdemeYontemi.AutoSize = true;
            lblOdemeYontemi.Location = new Point(417, 211);
            lblOdemeYontemi.Name = "lblOdemeYontemi";
            lblOdemeYontemi.Size = new Size(116, 20);
            lblOdemeYontemi.TabIndex = 5;
            lblOdemeYontemi.Text = "Ödeme Yöntemi";
            // 
            // lblBaslık
            // 
            lblBaslık.AutoSize = true;
            lblBaslık.Location = new Point(32, 35);
            lblBaslık.Name = "lblBaslık";
            lblBaslık.Size = new Size(132, 20);
            lblBaslık.TabIndex = 6;
            lblBaslık.Text = "ÖDEME İŞLEMLERİ";
            // 
            // lblArama
            // 
            lblArama.AutoSize = true;
            lblArama.Location = new Point(32, 370);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(56, 20);
            lblArama.TabIndex = 7;
            lblArama.Text = "Arama:";
            // 
            // cboTarife
            // 
            cboTarife.FormattingEnabled = true;
            cboTarife.Location = new Point(548, 98);
            cboTarife.Name = "cboTarife";
            cboTarife.Size = new Size(250, 28);
            cboTarife.TabIndex = 8;
            // 
            // cboOdemeYontemi
            // 
            cboOdemeYontemi.FormattingEnabled = true;
            cboOdemeYontemi.Location = new Point(548, 203);
            cboOdemeYontemi.Name = "cboOdemeYontemi";
            cboOdemeYontemi.Size = new Size(250, 28);
            cboOdemeYontemi.TabIndex = 9;
            // 
            // cboVizeBasvurusu
            // 
            cboVizeBasvurusu.FormattingEnabled = true;
            cboVizeBasvurusu.Location = new Point(148, 101);
            cboVizeBasvurusu.Name = "cboVizeBasvurusu";
            cboVizeBasvurusu.Size = new Size(214, 28);
            cboVizeBasvurusu.TabIndex = 10;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(112, 370);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(376, 27);
            txtAra.TabIndex = 11;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(148, 211);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(214, 27);
            txtSoyad.TabIndex = 12;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(148, 162);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(214, 27);
            txtAd.TabIndex = 13;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(148, 287);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(94, 43);
            btnEkle.TabIndex = 14;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(264, 287);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(94, 43);
            btnGuncelle.TabIndex = 15;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(385, 287);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 43);
            btnSil.TabIndex = 16;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(511, 287);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(94, 43);
            btnTemizle.TabIndex = 17;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(511, 368);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(78, 29);
            btnAra.TabIndex = 18;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            // 
            // dgvOdemeler
            // 
            dgvOdemeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOdemeler.Location = new Point(32, 430);
            dgvOdemeler.Name = "dgvOdemeler";
            dgvOdemeler.RowHeadersWidth = 51;
            dgvOdemeler.Size = new Size(614, 266);
            dgvOdemeler.TabIndex = 19;
            // 
            // dtpOdemeTarihi
            // 
            dtpOdemeTarihi.Location = new Point(548, 155);
            dtpOdemeTarihi.Name = "dtpOdemeTarihi";
            dtpOdemeTarihi.Size = new Size(250, 27);
            dtpOdemeTarihi.TabIndex = 20;
            // 
            // OdemeİslemleriForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(854, 708);
            Controls.Add(dtpOdemeTarihi);
            Controls.Add(dgvOdemeler);
            Controls.Add(btnAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtAd);
            Controls.Add(txtSoyad);
            Controls.Add(txtAra);
            Controls.Add(cboVizeBasvurusu);
            Controls.Add(cboOdemeYontemi);
            Controls.Add(cboTarife);
            Controls.Add(lblArama);
            Controls.Add(lblBaslık);
            Controls.Add(lblOdemeYontemi);
            Controls.Add(lblOdemeTarihi);
            Controls.Add(lblTarife);
            Controls.Add(lblSoyad);
            Controls.Add(lblAd);
            Controls.Add(lblVizeBasvurusu);
            Name = "OdemeİslemleriForm";
            Text = "Ödeme İşlemleri";
            ((System.ComponentModel.ISupportInitialize)dgvOdemeler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVizeBasvurusu;
        private Label lblAd;
        private Label lblSoyad;
        private Label lblTarife;
        private Label lblOdemeTarihi;
        private Label lblOdemeYontemi;
        private Label lblBaslık;
        private Label lblArama;
        private ComboBox cboTarife;
        private ComboBox cboOdemeYontemi;
        private ComboBox cboVizeBasvurusu;
        private TextBox txtAra;
        private TextBox txtSoyad;
        private TextBox txtAd;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Button btnAra;
        private DataGridView dgvOdemeler;
        private DateTimePicker dtpOdemeTarihi;
    }
}