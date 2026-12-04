namespace AmerikanVizeUygulamasi
{
    partial class VizeKarariForm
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
            lblMulakat = new Label();
            lblKararDurumu = new Label();
            lblRedKodu = new Label();
            lblBaslik = new Label();
            cboVizeBasvurusu = new ComboBox();
            cboRedKodu = new ComboBox();
            cboKararDurumu = new ComboBox();
            cboMulakat = new ComboBox();
            lblKararTarihi = new Label();
            dtpKararTarihi = new DateTimePicker();
            dgvVizeKararlari = new DataGridView();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            lblArama = new Label();
            txtAra = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            btnAra = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvVizeKararlari).BeginInit();
            SuspendLayout();
            // 
            // lblVizeBasvurusu
            // 
            lblVizeBasvurusu.AutoSize = true;
            lblVizeBasvurusu.Location = new Point(12, 79);
            lblVizeBasvurusu.Name = "lblVizeBasvurusu";
            lblVizeBasvurusu.Size = new Size(106, 20);
            lblVizeBasvurusu.TabIndex = 0;
            lblVizeBasvurusu.Text = "Vize Basvurusu";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(12, 129);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(28, 20);
            lblAd.TabIndex = 1;
            lblAd.Text = "Ad";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(12, 174);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(50, 20);
            lblSoyad.TabIndex = 2;
            lblSoyad.Text = "Soyad";
            // 
            // lblMulakat
            // 
            lblMulakat.AutoSize = true;
            lblMulakat.Location = new Point(381, 82);
            lblMulakat.Name = "lblMulakat";
            lblMulakat.Size = new Size(62, 20);
            lblMulakat.TabIndex = 3;
            lblMulakat.Text = "Mülakat";
            // 
            // lblKararDurumu
            // 
            lblKararDurumu.AutoSize = true;
            lblKararDurumu.Location = new Point(381, 126);
            lblKararDurumu.Name = "lblKararDurumu";
            lblKararDurumu.Size = new Size(101, 20);
            lblKararDurumu.TabIndex = 4;
            lblKararDurumu.Text = "Karar Durumu";
            // 
            // lblRedKodu
            // 
            lblRedKodu.AutoSize = true;
            lblRedKodu.Location = new Point(381, 166);
            lblRedKodu.Name = "lblRedKodu";
            lblRedKodu.Size = new Size(74, 20);
            lblRedKodu.TabIndex = 5;
            lblRedKodu.Text = "Red Kodu";
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(12, 35);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(162, 20);
            lblBaslik.TabIndex = 6;
            lblBaslik.Text = "VİZE KARAR İŞLEMLERİ";
  
            // 
            // cboVizeBasvurusu
            // 
            cboVizeBasvurusu.FormattingEnabled = true;
            cboVizeBasvurusu.Location = new Point(118, 76);
            cboVizeBasvurusu.Name = "cboVizeBasvurusu";
            cboVizeBasvurusu.Size = new Size(195, 28);
            cboVizeBasvurusu.TabIndex = 7;
            // 
            // cboRedKodu
            // 
            cboRedKodu.FormattingEnabled = true;
            cboRedKodu.Location = new Point(488, 166);
            cboRedKodu.Name = "cboRedKodu";
            cboRedKodu.Size = new Size(250, 28);
            cboRedKodu.TabIndex = 8;
            // 
            // cboKararDurumu
            // 
            cboKararDurumu.FormattingEnabled = true;
            cboKararDurumu.Location = new Point(488, 121);
            cboKararDurumu.Name = "cboKararDurumu";
            cboKararDurumu.Size = new Size(250, 28);
            cboKararDurumu.TabIndex = 9;
            // 
            // cboMulakat
            // 
            cboMulakat.FormattingEnabled = true;
            cboMulakat.Location = new Point(488, 71);
            cboMulakat.Name = "cboMulakat";
            cboMulakat.Size = new Size(250, 28);
            cboMulakat.TabIndex = 10;
            // 
            // lblKararTarihi
            // 
            lblKararTarihi.AutoSize = true;
            lblKararTarihi.Location = new Point(381, 211);
            lblKararTarihi.Name = "lblKararTarihi";
            lblKararTarihi.Size = new Size(83, 20);
            lblKararTarihi.TabIndex = 11;
            lblKararTarihi.Text = "Karar Tarihi";
            // 
            // dtpKararTarihi
            // 
            dtpKararTarihi.Location = new Point(488, 211);
            dtpKararTarihi.Name = "dtpKararTarihi";
            dtpKararTarihi.Size = new Size(250, 27);
            dtpKararTarihi.TabIndex = 12;
            // 
            // dgvVizeKararlari
            // 
            dgvVizeKararlari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVizeKararlari.Location = new Point(16, 445);
            dgvVizeKararlari.Name = "dgvVizeKararlari";
            dgvVizeKararlari.RowHeadersWidth = 51;
            dgvVizeKararlari.Size = new Size(585, 236);
            dgvVizeKararlari.TabIndex = 13;
         
            // 
            // txtAd
            // 
            txtAd.Location = new Point(118, 129);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(195, 27);
            txtAd.TabIndex = 14;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(118, 174);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(195, 27);
            txtSoyad.TabIndex = 15;
            // 
            // lblArama
            // 
            lblArama.AutoSize = true;
            lblArama.Location = new Point(12, 377);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(56, 20);
            lblArama.TabIndex = 16;
            lblArama.Text = "Arama:";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(84, 377);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(338, 27);
            txtAra.TabIndex = 17;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(118, 285);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(103, 38);
            btnEkle.TabIndex = 18;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(238, 285);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(103, 38);
            btnGuncelle.TabIndex = 19;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(366, 285);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(103, 38);
            btnSil.TabIndex = 20;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(498, 285);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(103, 38);
            btnTemizle.TabIndex = 21;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(447, 375);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(57, 29);
            btnAra.TabIndex = 22;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            // 
            // VizeKarariForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 693);
            Controls.Add(btnAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(txtAra);
            Controls.Add(lblArama);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(dgvVizeKararlari);
            Controls.Add(dtpKararTarihi);
            Controls.Add(lblKararTarihi);
            Controls.Add(cboMulakat);
            Controls.Add(cboKararDurumu);
            Controls.Add(cboRedKodu);
            Controls.Add(cboVizeBasvurusu);
            Controls.Add(lblBaslik);
            Controls.Add(lblRedKodu);
            Controls.Add(lblKararDurumu);
            Controls.Add(lblMulakat);
            Controls.Add(lblSoyad);
            Controls.Add(lblAd);
            Controls.Add(lblVizeBasvurusu);
            Name = "VizeKarariForm";
            Text = "Vize Kararı İşlemleri";
            Load += VizeKarariForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvVizeKararlari).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVizeBasvurusu;
        private Label lblAd;
        private Label lblSoyad;
        private Label lblMulakat;
        private Label lblKararDurumu;
        private Label lblRedKodu;
        private Label lblBaslik;
        private ComboBox cboVizeBasvurusu;
        private ComboBox cboRedKodu;
        private ComboBox cboKararDurumu;
        private ComboBox cboMulakat;
        private Label lblKararTarihi;
        private DateTimePicker dtpKararTarihi;
        private DataGridView dgvVizeKararlari;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private Label lblArama;
        private TextBox txtAra;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Button btnAra;
    }
}