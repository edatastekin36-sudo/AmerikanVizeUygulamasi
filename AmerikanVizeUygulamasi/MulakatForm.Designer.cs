namespace AmerikanVizeUygulamasi
{
    partial class MulakatForm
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
            lblRandevu = new Label();
            lblAd = new Label();
            lblSoyad = new Label();
            lblGorevliKodu = new Label();
            lblBaslık = new Label();
            lblMulakatTarihi = new Label();
            lblArama = new Label();
            cboRandevu = new ComboBox();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            dtpMulakatTarihi = new DateTimePicker();
            txtAra = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            btnAra = new Button();
            dgvMulakatlar = new DataGridView();
            cboGorevliKodu = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvMulakatlar).BeginInit();
            SuspendLayout();
            // 
            // lblRandevu
            // 
            lblRandevu.AutoSize = true;
            lblRandevu.Location = new Point(16, 51);
            lblRandevu.Name = "lblRandevu";
            lblRandevu.Size = new Size(121, 20);
            lblRandevu.TabIndex = 0;
            lblRandevu.Text = "Randevu Seçimi :";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(16, 99);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(35, 20);
            lblAd.TabIndex = 1;
            lblAd.Text = "Ad :";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(16, 141);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(57, 20);
            lblSoyad.TabIndex = 2;
            lblSoyad.Text = "Soyad :";
            // 
            // lblGorevliKodu
            // 
            lblGorevliKodu.AutoSize = true;
            lblGorevliKodu.Location = new Point(16, 187);
            lblGorevliKodu.Name = "lblGorevliKodu";
            lblGorevliKodu.Size = new Size(102, 20);
            lblGorevliKodu.TabIndex = 3;
            lblGorevliKodu.Text = "Görevli Kodu :";
            // 
            // lblBaslık
            // 
            lblBaslık.AutoSize = true;
            lblBaslık.Location = new Point(16, 9);
            lblBaslık.Name = "lblBaslık";
            lblBaslık.Size = new Size(147, 20);
            lblBaslık.TabIndex = 4;
            lblBaslık.Text = "MÜLAKAT İŞLEMLERİ";
            // 
            // lblMulakatTarihi
            // 
            lblMulakatTarihi.AutoSize = true;
            lblMulakatTarihi.Location = new Point(16, 229);
            lblMulakatTarihi.Name = "lblMulakatTarihi";
            lblMulakatTarihi.Size = new Size(108, 20);
            lblMulakatTarihi.TabIndex = 5;
            lblMulakatTarihi.Text = "Mülakat Tarihi :";
            // 
            // lblArama
            // 
            lblArama.AutoSize = true;
            lblArama.Location = new Point(16, 308);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(64, 20);
            lblArama.TabIndex = 6;
            lblArama.Text = "Arama : ";
            // 
            // cboRandevu
            // 
            cboRandevu.FormattingEnabled = true;
            cboRandevu.Location = new Point(143, 48);
            cboRandevu.Name = "cboRandevu";
            cboRandevu.Size = new Size(225, 28);
            cboRandevu.TabIndex = 7;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(143, 92);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(225, 27);
            txtAd.TabIndex = 8;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(143, 138);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(225, 27);
            txtSoyad.TabIndex = 9;
            // 
            // dtpMulakatTarihi
            // 
            dtpMulakatTarihi.Location = new Point(143, 229);
            dtpMulakatTarihi.Name = "dtpMulakatTarihi";
            dtpMulakatTarihi.Size = new Size(250, 27);
            dtpMulakatTarihi.TabIndex = 11;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(99, 304);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(390, 27);
            txtAra.TabIndex = 12;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(508, 30);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(100, 45);
            btnEkle.TabIndex = 13;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(508, 85);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(100, 45);
            btnGuncelle.TabIndex = 14;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(508, 141);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 45);
            btnSil.TabIndex = 15;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(508, 192);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(100, 45);
            btnTemizle.TabIndex = 16;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(508, 304);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(63, 29);
            btnAra.TabIndex = 17;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            // 
            // dgvMulakatlar
            // 
            dgvMulakatlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMulakatlar.Location = new Point(12, 353);
            dgvMulakatlar.Name = "dgvMulakatlar";
            dgvMulakatlar.RowHeadersWidth = 51;
            dgvMulakatlar.Size = new Size(596, 188);
            dgvMulakatlar.TabIndex = 18;
            // 
            // cboGorevliKodu
            // 
            cboGorevliKodu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGorevliKodu.FormattingEnabled = true;
            cboGorevliKodu.Location = new Point(143, 179);
            cboGorevliKodu.Name = "cboGorevliKodu";
            cboGorevliKodu.Size = new Size(151, 28);
            cboGorevliKodu.TabIndex = 19;
            cboGorevliKodu.SelectedIndexChanged += cboGorevliKodu_SelectedIndexChanged;
            // 
            // MulakatForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 572);
            Controls.Add(cboGorevliKodu);
            Controls.Add(dgvMulakatlar);
            Controls.Add(btnAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtAra);
            Controls.Add(dtpMulakatTarihi);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(cboRandevu);
            Controls.Add(lblArama);
            Controls.Add(lblMulakatTarihi);
            Controls.Add(lblBaslık);
            Controls.Add(lblGorevliKodu);
            Controls.Add(lblSoyad);
            Controls.Add(lblAd);
            Controls.Add(lblRandevu);
            Name = "MulakatForm";
            Text = "MulakatForm";
            ((System.ComponentModel.ISupportInitialize)dgvMulakatlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRandevu;
        private Label lblAd;
        private Label lblSoyad;
        private Label lblGorevliKodu;
        private Label lblBaslık;
        private Label lblMulakatTarihi;
        private Label lblArama;
        private ComboBox cboRandevu;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private DateTimePicker dtpMulakatTarihi;
        private TextBox txtAra;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Button btnAra;
        private DataGridView dgvMulakatlar;
        private ComboBox cboGorevliKodu;
    }
}