namespace AmerikanVizeUygulamasi
{
    partial class BelgeIslemleriForm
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
            lblBelgeTuru = new Label();
            lblBaslik = new Label();
            txtAd = new TextBox();
            txtSoyad = new TextBox();
            cboVizeBasvurusu = new ComboBox();
            cboBelgeTuru = new ComboBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            btnAra = new Button();
            txtAra = new TextBox();
            lblArama = new Label();
            dgvBelgeler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvBelgeler).BeginInit();
            SuspendLayout();
            // 
            // lblVizeBasvurusu
            // 
            lblVizeBasvurusu.AutoSize = true;
            lblVizeBasvurusu.Location = new Point(16, 76);
            lblVizeBasvurusu.Name = "lblVizeBasvurusu";
            lblVizeBasvurusu.Size = new Size(106, 20);
            lblVizeBasvurusu.TabIndex = 0;
            lblVizeBasvurusu.Text = "Vize Başvurusu";
            // 
            // lblAd
            // 
            lblAd.AutoSize = true;
            lblAd.Location = new Point(16, 117);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(28, 20);
            lblAd.TabIndex = 1;
            lblAd.Text = "Ad";
            // 
            // lblSoyad
            // 
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(16, 156);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(50, 20);
            lblSoyad.TabIndex = 2;
            lblSoyad.Text = "Soyad";
            // 
            // lblBelgeTuru
            // 
            lblBelgeTuru.AutoSize = true;
            lblBelgeTuru.Location = new Point(16, 193);
            lblBelgeTuru.Name = "lblBelgeTuru";
            lblBelgeTuru.Size = new Size(80, 20);
            lblBelgeTuru.TabIndex = 3;
            lblBelgeTuru.Text = "Belge Türü";
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(16, 25);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(123, 20);
            lblBaslik.TabIndex = 4;
            lblBaslik.Text = "BELGE İŞLEMLERİ";
            // 
            // txtAd
            // 
            txtAd.Location = new Point(128, 110);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(196, 27);
            txtAd.TabIndex = 5;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(128, 149);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(196, 27);
            txtSoyad.TabIndex = 6;
            // 
            // cboVizeBasvurusu
            // 
            cboVizeBasvurusu.FormattingEnabled = true;
            cboVizeBasvurusu.Location = new Point(128, 68);
            cboVizeBasvurusu.Name = "cboVizeBasvurusu";
            cboVizeBasvurusu.Size = new Size(196, 28);
            cboVizeBasvurusu.TabIndex = 7;
            // 
            // cboBelgeTuru
            // 
            cboBelgeTuru.FormattingEnabled = true;
            cboBelgeTuru.Location = new Point(128, 185);
            cboBelgeTuru.Name = "cboBelgeTuru";
            cboBelgeTuru.Size = new Size(196, 28);
            cboBelgeTuru.TabIndex = 8;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(471, 51);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(94, 39);
            btnEkle.TabIndex = 9;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(471, 97);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(94, 39);
            btnGuncelle.TabIndex = 10;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(471, 147);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(94, 39);
            btnSil.TabIndex = 11;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(471, 193);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(94, 39);
            btnTemizle.TabIndex = 12;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            // 
            // btnAra
            // 
            btnAra.Location = new Point(503, 269);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(62, 29);
            btnAra.TabIndex = 13;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            // 
            // txtAra
            // 
            txtAra.Location = new Point(105, 271);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(376, 27);
            txtAra.TabIndex = 14;
            // 
            // lblArama
            // 
            lblArama.AutoSize = true;
            lblArama.Location = new Point(28, 271);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(56, 20);
            lblArama.TabIndex = 15;
            lblArama.Text = "Arama:";
            // 
            // dgvBelgeler
            // 
            dgvBelgeler.AllowUserToAddRows = false;
            dgvBelgeler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBelgeler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBelgeler.Location = new Point(24, 321);
            dgvBelgeler.Name = "dgvBelgeler";
            dgvBelgeler.ReadOnly = true;
            dgvBelgeler.RowHeadersWidth = 51;
            dgvBelgeler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBelgeler.Size = new Size(625, 188);
            dgvBelgeler.TabIndex = 16;
            // 
            // BelgeIslemleriForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(714, 555);
            Controls.Add(dgvBelgeler);
            Controls.Add(lblArama);
            Controls.Add(txtAra);
            Controls.Add(btnAra);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(cboBelgeTuru);
            Controls.Add(cboVizeBasvurusu);
            Controls.Add(txtSoyad);
            Controls.Add(txtAd);
            Controls.Add(lblBaslik);
            Controls.Add(lblBelgeTuru);
            Controls.Add(lblSoyad);
            Controls.Add(lblAd);
            Controls.Add(lblVizeBasvurusu);
            Name = "BelgeIslemleriForm";
            Text = "Belge İşlemleri";
            Load += BelgeIslemleriForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBelgeler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVizeBasvurusu;
        private Label lblAd;
        private Label lblSoyad;
        private Label lblBelgeTuru;
        private Label lblBaslik;
        private TextBox txtAd;
        private TextBox txtSoyad;
        private ComboBox cboVizeBasvurusu;
        private ComboBox cboBelgeTuru;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Button btnAra;
        private TextBox txtAra;
        private Label lblArama;
        private DataGridView dgvBelgeler;
    }
}