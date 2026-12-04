namespace AmerikanVizeUygulamasi
{
    partial class VizeBasvurusuForm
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
            lblBaslik = new Label();
            lblBasvuruSahibi = new Label();
            cboBasvuruSahibi = new ComboBox();
            lblPasaport = new Label();
            cboPasaport = new ComboBox();
            lblAd = new Label();
            lblSoyad = new Label();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            lblBasvuruKodu = new Label();
            lblVizeTuru = new Label();
            lblBasvuruTarihi = new Label();
            txtBasvuruKodu = new TextBox();
            cboVizeTuru = new ComboBox();
            dtpBasvuruTarihi = new DateTimePicker();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvVizeBasvurulari = new DataGridView();
            lblArama = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvVizeBasvurulari).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.Location = new Point(12, 6);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(627, 31);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "VİZE BAŞVURUSU İŞLEMLERİ";
            // 
            // lblBasvuruSahibi
            // 
            lblBasvuruSahibi.AutoSize = true;
            lblBasvuruSahibi.Location = new Point(12, 47);
            lblBasvuruSahibi.Name = "lblBasvuruSahibi";
            lblBasvuruSahibi.Size = new Size(105, 20);
            lblBasvuruSahibi.TabIndex = 1;
            lblBasvuruSahibi.Text = "Başvuru Sahibi";
            // 
            // cboBasvuruSahibi
            // 
            cboBasvuruSahibi.FormattingEnabled = true;
            cboBasvuruSahibi.Location = new Point(131, 47);
            cboBasvuruSahibi.Name = "cboBasvuruSahibi";
            cboBasvuruSahibi.Size = new Size(151, 28);
            cboBasvuruSahibi.TabIndex = 2;
            // 
            // lblPasaport
            // 
            lblPasaport.Location = new Point(12, 96);
            lblPasaport.Name = "lblPasaport";
            lblPasaport.Size = new Size(78, 32);
            lblPasaport.TabIndex = 3;
            lblPasaport.Text = "Pasaport";
            // 
            // cboPasaport
            // 
            cboPasaport.FormattingEnabled = true;
            cboPasaport.Location = new Point(131, 93);
            cboPasaport.Name = "cboPasaport";
            cboPasaport.Size = new Size(151, 28);
            cboPasaport.TabIndex = 4;
            // 
            // lblAd
            // 
            lblAd.Location = new Point(12, 145);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(78, 32);
            lblAd.TabIndex = 5;
            lblAd.Text = "Ad";
            // 
            // lblSoyad
            // 
            lblSoyad.Location = new Point(12, 192);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(78, 32);
            lblSoyad.TabIndex = 6;
            lblSoyad.Text = "Soyad";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(131, 142);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(151, 27);
            txtAd.TabIndex = 7;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(131, 189);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(151, 27);
            txtSoyad.TabIndex = 8;
            // 
            // lblBasvuruKodu
            // 
            lblBasvuruKodu.AutoSize = true;
            lblBasvuruKodu.Location = new Point(354, 47);
            lblBasvuruKodu.Name = "lblBasvuruKodu";
            lblBasvuruKodu.Size = new Size(99, 20);
            lblBasvuruKodu.TabIndex = 9;
            lblBasvuruKodu.Text = "Başvuru Kodu";
            // 
            // lblVizeTuru
            // 
            lblVizeTuru.AutoSize = true;
            lblVizeTuru.Location = new Point(354, 96);
            lblVizeTuru.Name = "lblVizeTuru";
            lblVizeTuru.Size = new Size(70, 20);
            lblVizeTuru.TabIndex = 10;
            lblVizeTuru.Text = "Vize Türü";
            // 
            // lblBasvuruTarihi
            // 
            lblBasvuruTarihi.AutoSize = true;
            lblBasvuruTarihi.Location = new Point(354, 145);
            lblBasvuruTarihi.Name = "lblBasvuruTarihi";
            lblBasvuruTarihi.Size = new Size(99, 20);
            lblBasvuruTarihi.TabIndex = 11;
            lblBasvuruTarihi.Text = "Başvuru Tarihi";
            // 
            // txtBasvuruKodu
            // 
            txtBasvuruKodu.Location = new Point(500, 40);
            txtBasvuruKodu.Name = "txtBasvuruKodu";
            txtBasvuruKodu.Size = new Size(196, 27);
            txtBasvuruKodu.TabIndex = 12;
            // 
            // cboVizeTuru
            // 
            cboVizeTuru.FormattingEnabled = true;
            cboVizeTuru.Location = new Point(500, 93);
            cboVizeTuru.Name = "cboVizeTuru";
            cboVizeTuru.Size = new Size(222, 28);
            cboVizeTuru.TabIndex = 13;
            // 
            // dtpBasvuruTarihi
            // 
            dtpBasvuruTarihi.Location = new Point(500, 138);
            dtpBasvuruTarihi.Name = "dtpBasvuruTarihi";
            dtpBasvuruTarihi.Size = new Size(250, 27);
            dtpBasvuruTarihi.TabIndex = 14;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(106, 248);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(129, 48);
            btnEkle.TabIndex = 15;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(253, 248);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(129, 48);
            btnGuncelle.TabIndex = 16;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(392, 248);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(129, 48);
            btnSil.TabIndex = 17;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(536, 248);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(129, 48);
            btnTemizle.TabIndex = 18;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
           
            // 
            // txtAra
            // 
            txtAra.Location = new Point(106, 323);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(295, 27);
            txtAra.TabIndex = 19;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(419, 321);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(65, 29);
            btnAra.TabIndex = 20;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            // 
            // dgvVizeBasvurulari
            // 
            dgvVizeBasvurulari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVizeBasvurulari.Location = new Point(38, 385);
            dgvVizeBasvurulari.Name = "dgvVizeBasvurulari";
            dgvVizeBasvurulari.RowHeadersWidth = 51;
            dgvVizeBasvurulari.Size = new Size(684, 188);
            dgvVizeBasvurulari.TabIndex = 21;
            // 
            // lblArama
            // 
            lblArama.AutoSize = true;
            lblArama.Location = new Point(40, 323);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(60, 20);
            lblArama.TabIndex = 22;
            lblArama.Text = "Arama :";
            // 
            // VizeBasvurusuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1082, 653);
            Controls.Add(lblArama);
            Controls.Add(dgvVizeBasvurulari);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(dtpBasvuruTarihi);
            Controls.Add(cboVizeTuru);
            Controls.Add(txtBasvuruKodu);
            Controls.Add(lblBasvuruTarihi);
            Controls.Add(lblVizeTuru);
            Controls.Add(lblBasvuruKodu);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(lblSoyad);
            Controls.Add(lblAd);
            Controls.Add(cboPasaport);
            Controls.Add(lblPasaport);
            Controls.Add(cboBasvuruSahibi);
            Controls.Add(lblBasvuruSahibi);
            Controls.Add(lblBaslik);
            Name = "VizeBasvurusuForm";
            Text = "Vize Başvurusu İşlemleri";
            ((System.ComponentModel.ISupportInitialize)dgvVizeBasvurulari).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblBasvuruSahibi;
        private ComboBox cboBasvuruSahibi;
        private Label lblPasaport;
        private ComboBox cboPasaport;
        private Label lblAd;
        private Label lblSoyad;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private Label lblBasvuruKodu;
        private Label lblVizeTuru;
        private Label lblBasvuruTarihi;
        private TextBox txtBasvuruKodu;
        private ComboBox cboVizeTuru;
        private DateTimePicker dtpBasvuruTarihi;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvVizeBasvurulari;
        private Label lblArama;
    }
}