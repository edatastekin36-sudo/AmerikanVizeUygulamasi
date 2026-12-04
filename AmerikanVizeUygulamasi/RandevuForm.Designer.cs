namespace AmerikanVizeUygulamasi
{
    partial class RandevuForm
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
            lblKonsoloslukMerkezi = new Label();
            lblAd = new Label();
            lblSoyad = new Label();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            cboVizeBasvurusu = new ComboBox();
            cboKonsoloslukMerkezi = new ComboBox();
            lblRandevuTarihi = new Label();
            lblRandevuSaati = new Label();
            lblRandevuTuru = new Label();
            lblRandevuDurumu = new Label();
            dtpRandevuTarihi = new DateTimePicker();
            dtpRandevuSaati = new DateTimePicker();
            cboRandevuTuru = new ComboBox();
            cboRandevuDurumu = new ComboBox();
            txtAra = new TextBox();
            lblArama = new Label();
            btnAra = new Button();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            dgvRandevular = new DataGridView();
            lblBaslık = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).BeginInit();
            SuspendLayout();
            // 
            // lblVizeBasvurusu
            // 
            lblVizeBasvurusu.AutoSize = true;
            lblVizeBasvurusu.Location = new Point(16, 54);
            lblVizeBasvurusu.Name = "lblVizeBasvurusu";
            lblVizeBasvurusu.Size = new Size(106, 20);
            lblVizeBasvurusu.TabIndex = 0;
            lblVizeBasvurusu.Text = "Vize Başvurusu";
            // 
            // lblKonsoloslukMerkezi
            // 
            lblKonsoloslukMerkezi.AutoSize = true;
            lblKonsoloslukMerkezi.Location = new Point(16, 101);
            lblKonsoloslukMerkezi.Name = "lblKonsoloslukMerkezi";
            lblKonsoloslukMerkezi.Size = new Size(144, 20);
            lblKonsoloslukMerkezi.TabIndex = 1;
            lblKonsoloslukMerkezi.Text = "Konsolosluk Merkezi";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(16, 150);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(28, 20);
            lblAd.TabIndex = 2;
            lblAd.Text = "Ad";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(16, 201);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(50, 20);
            lblSoyad.TabIndex = 3;
            lblSoyad.Text = "Soyad";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(166, 150);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(168, 27);
            txtAd.TabIndex = 5;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(166, 194);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(168, 27);
            txtSoyad.TabIndex = 6;
            // 
            // cboVizeBasvurusu
            // 
            cboVizeBasvurusu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVizeBasvurusu.FormattingEnabled = true;
            cboVizeBasvurusu.Location = new Point(166, 51);
            cboVizeBasvurusu.Name = "cboVizeBasvurusu";
            cboVizeBasvurusu.Size = new Size(168, 28);
            cboVizeBasvurusu.TabIndex = 7;
            // 
            // cboKonsoloslukMerkezi
            // 
            cboKonsoloslukMerkezi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKonsoloslukMerkezi.FormattingEnabled = true;
            cboKonsoloslukMerkezi.Location = new Point(166, 101);
            cboKonsoloslukMerkezi.Name = "cboKonsoloslukMerkezi";
            cboKonsoloslukMerkezi.Size = new Size(168, 28);
            cboKonsoloslukMerkezi.TabIndex = 8;
          
            // 
            // lblRandevuTarihi
            // 
            lblRandevuTarihi.AutoSize = true;
            lblRandevuTarihi.Location = new Point(391, 54);
            lblRandevuTarihi.Name = "lblRandevuTarihi";
            lblRandevuTarihi.Size = new Size(105, 20);
            lblRandevuTarihi.TabIndex = 9;
            lblRandevuTarihi.Text = "Randevu Tarihi";
            // 
            // lblRandevuSaati
            // 
            lblRandevuSaati.AutoSize = true;
            lblRandevuSaati.Location = new Point(391, 101);
            lblRandevuSaati.Name = "lblRandevuSaati";
            lblRandevuSaati.Size = new Size(103, 20);
            lblRandevuSaati.TabIndex = 10;
            lblRandevuSaati.Text = "Randevu Saati";
            // 
            // lblRandevuTuru
            // 
            lblRandevuTuru.AutoSize = true;
            lblRandevuTuru.Location = new Point(391, 150);
            lblRandevuTuru.Name = "lblRandevuTuru";
            lblRandevuTuru.Size = new Size(99, 20);
            lblRandevuTuru.TabIndex = 11;
            lblRandevuTuru.Text = "Randevu Türü";
            // 
            // lblRandevuDurumu
            // 
            lblRandevuDurumu.AutoSize = true;
            lblRandevuDurumu.Location = new Point(391, 194);
            lblRandevuDurumu.Name = "lblRandevuDurumu";
            lblRandevuDurumu.Size = new Size(123, 20);
            lblRandevuDurumu.TabIndex = 12;
            lblRandevuDurumu.Text = "Randevu Durumu";
            // 
            // dtpRandevuTarihi
            // 
            dtpRandevuTarihi.Location = new Point(535, 54);
            dtpRandevuTarihi.Name = "dtpRandevuTarihi";
            dtpRandevuTarihi.Size = new Size(250, 27);
            dtpRandevuTarihi.TabIndex = 13;
            // 
            // dtpRandevuSaati
            // 
            dtpRandevuSaati.Format = DateTimePickerFormat.Time;
            dtpRandevuSaati.Location = new Point(535, 99);
            dtpRandevuSaati.Name = "dtpRandevuSaati";
            dtpRandevuSaati.Size = new Size(250, 27);
            dtpRandevuSaati.TabIndex = 14;
            // 
            // cboRandevuTuru
            // 
            cboRandevuTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRandevuTuru.FormattingEnabled = true;
            cboRandevuTuru.Location = new Point(535, 147);
            cboRandevuTuru.Name = "cboRandevuTuru";
            cboRandevuTuru.Size = new Size(151, 28);
            cboRandevuTuru.TabIndex = 15;
            // 
            // cboRandevuDurumu
            // 
            cboRandevuDurumu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRandevuDurumu.FormattingEnabled = true;
            cboRandevuDurumu.Location = new Point(535, 186);
            cboRandevuDurumu.Name = "cboRandevuDurumu";
            cboRandevuDurumu.Size = new Size(151, 28);
            cboRandevuDurumu.TabIndex = 16;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(108, 337);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(226, 27);
            txtAra.TabIndex = 17;
            // 
            // lblArama
            // 
            lblArama.AutoSize = true;
            lblArama.Location = new Point(36, 337);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(60, 20);
            lblArama.TabIndex = 18;
            lblArama.Text = "Arama :";
            // 
            // btnAra
            // 
            btnAra.Location = new Point(363, 337);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(53, 27);
            btnAra.TabIndex = 19;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(151, 256);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(104, 45);
            btnEkle.TabIndex = 20;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
          
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(264, 256);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(104, 45);
            btnGuncelle.TabIndex = 21;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(382, 256);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(104, 45);
            btnSil.TabIndex = 22;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(500, 256);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(104, 45);
            btnTemizle.TabIndex = 23;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // dgvRandevular
            // 
            dgvRandevular.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRandevular.Location = new Point(25, 382);
            dgvRandevular.Name = "dgvRandevular";
            dgvRandevular.RowHeadersWidth = 51;
            dgvRandevular.Size = new Size(740, 192);
            dgvRandevular.TabIndex = 24;
            // 
            // lblBaslık
            // 
            lblBaslık.Location = new Point(16, 9);
            lblBaslık.Name = "lblBaslık";
            lblBaslık.Size = new Size(304, 25);
            lblBaslık.TabIndex = 25;
            lblBaslık.Text = "RANDEVU İŞLEMLERİ";
            // 
            // RandevuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 574);
            Controls.Add(lblBaslık);
            Controls.Add(dgvRandevular);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(btnAra);
            Controls.Add(lblArama);
            Controls.Add(txtAra);
            Controls.Add(cboRandevuDurumu);
            Controls.Add(cboRandevuTuru);
            Controls.Add(dtpRandevuSaati);
            Controls.Add(dtpRandevuTarihi);
            Controls.Add(lblRandevuDurumu);
            Controls.Add(lblRandevuTuru);
            Controls.Add(lblRandevuSaati);
            Controls.Add(lblRandevuTarihi);
            Controls.Add(cboKonsoloslukMerkezi);
            Controls.Add(cboVizeBasvurusu);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(lblSoyad);
            Controls.Add(lblAd);
            Controls.Add(lblKonsoloslukMerkezi);
            Controls.Add(lblVizeBasvurusu);
            Name = "RandevuForm";
            Text = "RandevuForm";
            
            ((System.ComponentModel.ISupportInitialize)dgvRandevular).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVizeBasvurusu;
        private Label lblKonsoloslukMerkezi;
        private Label lblAd;
        private Label lblSoyad;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private ComboBox cboVizeBasvurusu;
        private ComboBox cboKonsoloslukMerkezi;
        private Label lblRandevuTarihi;
        private Label lblRandevuSaati;
        private Label lblRandevuTuru;
        private Label lblRandevuDurumu;
        private DateTimePicker dtpRandevuTarihi;
        private DateTimePicker dtpRandevuSaati;
        private ComboBox cboRandevuTuru;
        private ComboBox cboRandevuDurumu;
        private TextBox txtAra;
        private Label lblArama;
        private Button btnAra;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private DataGridView dgvRandevular;
        private Label lblBaslık;
    }
}