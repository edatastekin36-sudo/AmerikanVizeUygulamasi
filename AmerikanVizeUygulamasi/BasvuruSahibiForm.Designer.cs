namespace AmerikanVizeUygulamasi
{
    partial class BasvuruSahibiForm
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
            panel1 = new Panel();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dtpDogumTarihi = new DateTimePicker();
            txtAdres = new TextBox();
            txtTelefon = new TextBox();
            txtEposta = new TextBox();
            txtTcKimlikNo = new TextBox();
            txtSoyad = new TextBox();
            txtAd = new TextBox();
            lblBaslik = new Label();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            lblAramaBaslik = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvBasvuruSahipleri = new DataGridView();
            colAd = new DataGridViewTextBoxColumn();
            colSoyad = new DataGridViewTextBoxColumn();
            colTcKimlikNo = new DataGridViewTextBoxColumn();
            colDogumTarihi = new DataGridViewTextBoxColumn();
            colEposta = new DataGridViewTextBoxColumn();
            colTelefon = new DataGridViewTextBoxColumn();
            colAdres = new DataGridViewTextBoxColumn();
            lblTabloBaslik = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBasvuruSahipleri).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(212, 229, 245);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dtpDogumTarihi);
            panel1.Controls.Add(txtAdres);
            panel1.Controls.Add(txtTelefon);
            panel1.Controls.Add(txtEposta);
            panel1.Controls.Add(txtTcKimlikNo);
            panel1.Controls.Add(txtSoyad);
            panel1.Controls.Add(txtAd);
            panel1.Location = new Point(25, 95);
            panel1.Name = "panel1";
            panel1.Size = new Size(430, 454);
            panel1.TabIndex = 0;
            // 
            // label6
            // 
            label6.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(12, 320);
            label6.Name = "label6";
            label6.Size = new Size(110, 31);
            label6.TabIndex = 15;
            label6.Text = "Adres";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(12, 270);
            label5.Name = "label5";
            label5.Size = new Size(110, 33);
            label5.TabIndex = 14;
            label5.Text = "Telefon";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(12, 210);
            label4.Name = "label4";
            label4.Size = new Size(110, 37);
            label4.TabIndex = 13;
            label4.Text = "E-posta";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(12, 158);
            label3.Name = "label3";
            label3.Size = new Size(110, 37);
            label3.TabIndex = 12;
            label3.Text = "TC Kimlik No";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(12, 117);
            label2.Name = "label2";
            label2.Size = new Size(110, 33);
            label2.TabIndex = 11;
            label2.Text = "Soyad";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 67);
            label1.Name = "label1";
            label1.Size = new Size(110, 37);
            label1.TabIndex = 10;
            label1.Text = "Ad";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpDogumTarihi
            // 
            dtpDogumTarihi.Location = new Point(12, 394);
            dtpDogumTarihi.Name = "dtpDogumTarihi";
            dtpDogumTarihi.Size = new Size(388, 27);
            dtpDogumTarihi.TabIndex = 9;
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(140, 317);
            txtAdres.Multiline = true;
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(260, 60);
            txtAdres.TabIndex = 7;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(140, 266);
            txtTelefon.Multiline = true;
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(260, 30);
            txtTelefon.TabIndex = 6;
            // 
            // txtEposta
            // 
            txtEposta.Location = new Point(140, 210);
            txtEposta.Multiline = true;
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(260, 30);
            txtEposta.TabIndex = 5;
            // 
            // txtTcKimlikNo
            // 
            txtTcKimlikNo.Location = new Point(140, 163);
            txtTcKimlikNo.Multiline = true;
            txtTcKimlikNo.Name = "txtTcKimlikNo";
            txtTcKimlikNo.Size = new Size(260, 30);
            txtTcKimlikNo.TabIndex = 4;
            // 
            // txtSoyad
            // 
            txtSoyad.Location = new Point(140, 113);
            txtSoyad.Multiline = true;
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(260, 30);
            txtSoyad.TabIndex = 3;
            // 
            // txtAd
            // 
            txtAd.Location = new Point(140, 67);
            txtAd.Multiline = true;
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(260, 30);
            txtAd.TabIndex = 2;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.FromArgb(247, 249, 252);
            lblBaslik.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = SystemColors.ActiveCaptionText;
            lblBaslik.Location = new Point(25, 44);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(204, 17);
            lblBaslik.TabIndex = 1;
            lblBaslik.Text = "BAŞVURU SAHİBİ İŞLEMLERİ";
            lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnEkle
            // 
            btnEkle.BackColor = Color.FromArgb(212, 229, 245);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Microsoft Sans Serif", 8.25F);
            btnEkle.ForeColor = SystemColors.ActiveCaptionText;
            btnEkle.Location = new Point(515, 124);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(120, 45);
            btnEkle.TabIndex = 1;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.BackColor = Color.FromArgb(212, 229, 245);
            btnGuncelle.Cursor = Cursors.Hand;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Microsoft Sans Serif", 8.25F);
            btnGuncelle.ForeColor = SystemColors.ActiveCaptionText;
            btnGuncelle.Location = new Point(652, 124);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(120, 45);
            btnGuncelle.TabIndex = 2;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.FromArgb(212, 229, 245);
            btnSil.Cursor = Cursors.Hand;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Microsoft Sans Serif", 8.25F);
            btnSil.ForeColor = SystemColors.ActiveCaptionText;
            btnSil.Location = new Point(787, 124);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(120, 45);
            btnSil.TabIndex = 3;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.BackColor = Color.FromArgb(212, 229, 245);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Microsoft Sans Serif", 8.25F);
            btnTemizle.ForeColor = SystemColors.ActiveCaptionText;
            btnTemizle.Location = new Point(929, 124);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(120, 45);
            btnTemizle.TabIndex = 4;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            // 
            // lblAramaBaslik
            // 
            lblAramaBaslik.AutoSize = true;
            lblAramaBaslik.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblAramaBaslik.ForeColor = Color.Black;
            lblAramaBaslik.Location = new Point(515, 227);
            lblAramaBaslik.Name = "lblAramaBaslik";
            lblAramaBaslik.Size = new Size(158, 17);
            lblAramaBaslik.TabIndex = 6;
            lblAramaBaslik.Text = "BAŞVURU SAHİBİ ARA";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(515, 266);
            txtAra.Name = "txtAra";
            txtAra.Size = new Size(333, 27);
            txtAra.TabIndex = 7;
            // 
            // btnAra
            // 
            btnAra.BackColor = Color.FromArgb(212, 229, 245);
            btnAra.FlatStyle = FlatStyle.Flat;
            btnAra.Location = new Point(889, 266);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(79, 33);
            btnAra.TabIndex = 8;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = false;
            // 
            // dgvBasvuruSahipleri
            // 
            dgvBasvuruSahipleri.AllowUserToResizeColumns = false;
            dgvBasvuruSahipleri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBasvuruSahipleri.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvBasvuruSahipleri.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBasvuruSahipleri.Columns.AddRange(new DataGridViewColumn[] { colAd, colSoyad, colTcKimlikNo, colDogumTarihi, colEposta, colTelefon, colAdres });
            dgvBasvuruSahipleri.Location = new Point(25, 610);
            dgvBasvuruSahipleri.Name = "dgvBasvuruSahipleri";
            dgvBasvuruSahipleri.ReadOnly = true;
            dgvBasvuruSahipleri.RowHeadersVisible = false;
            dgvBasvuruSahipleri.RowHeadersWidth = 51;
            dgvBasvuruSahipleri.Size = new Size(852, 195);
            dgvBasvuruSahipleri.TabIndex = 9;
            // 
            // colAd
            // 
            colAd.HeaderText = "Ad";
            colAd.MinimumWidth = 6;
            colAd.Name = "colAd";
            colAd.ReadOnly = true;
            // 
            // colSoyad
            // 
            colSoyad.HeaderText = "Soyad";
            colSoyad.MinimumWidth = 6;
            colSoyad.Name = "colSoyad";
            colSoyad.ReadOnly = true;
            // 
            // colTcKimlikNo
            // 
            colTcKimlikNo.HeaderText = "TC Kimlik No";
            colTcKimlikNo.MinimumWidth = 6;
            colTcKimlikNo.Name = "colTcKimlikNo";
            colTcKimlikNo.ReadOnly = true;
            // 
            // colDogumTarihi
            // 
            colDogumTarihi.HeaderText = "Doğum Tarihi";
            colDogumTarihi.MinimumWidth = 6;
            colDogumTarihi.Name = "colDogumTarihi";
            colDogumTarihi.ReadOnly = true;
            // 
            // colEposta
            // 
            colEposta.HeaderText = "E-posta";
            colEposta.MinimumWidth = 6;
            colEposta.Name = "colEposta";
            colEposta.ReadOnly = true;
            // 
            // colTelefon
            // 
            colTelefon.HeaderText = "Telefon";
            colTelefon.MinimumWidth = 6;
            colTelefon.Name = "colTelefon";
            colTelefon.ReadOnly = true;
            // 
            // colAdres
            // 
            colAdres.HeaderText = "Adres";
            colAdres.MinimumWidth = 6;
            colAdres.Name = "colAdres";
            colAdres.ReadOnly = true;
            // 
            // lblTabloBaslik
            // 
            lblTabloBaslik.BackColor = Color.FromArgb(212, 229, 245);
            lblTabloBaslik.Location = new Point(25, 562);
            lblTabloBaslik.Name = "lblTabloBaslik";
            lblTabloBaslik.Size = new Size(852, 45);
            lblTabloBaslik.TabIndex = 10;
            lblTabloBaslik.Text = "BAŞVURU SAHİPLERİ TABLOSU";
            // 
            // BasvuruSahibiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 249, 252);
            ClientSize = new Size(1182, 812);
            Controls.Add(lblTabloBaslik);
            Controls.Add(dgvBasvuruSahipleri);
            Controls.Add(btnAra);
            Controls.Add(txtAra);
            Controls.Add(lblAramaBaslik);
            Controls.Add(btnTemizle);
            Controls.Add(btnSil);
            Controls.Add(btnGuncelle);
            Controls.Add(btnEkle);
            Controls.Add(panel1);
            Controls.Add(lblBaslik);
            ForeColor = Color.FromArgb(36, 71, 106);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "BasvuruSahibiForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Başvuru Sahibi İşlemleri";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBasvuruSahipleri).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private TextBox txtAd;
        private Label lblBaslik;
        private TextBox txtAdres;
        private TextBox txtTelefon;
        private TextBox txtEposta;
        private TextBox txtTcKimlikNo;
        private TextBox txtSoyad;
        private DateTimePicker dtpDogumTarihi;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblAramaBaslik;
        private TextBox txtAra;
        private Button btnAra;
        private DataGridView dgvBasvuruSahipleri;
        private Label lblTabloBaslik;
        private DataGridViewTextBoxColumn colAd;
        private DataGridViewTextBoxColumn colSoyad;
        private DataGridViewTextBoxColumn colTcKimlikNo;
        private DataGridViewTextBoxColumn colDogumTarihi;
        private DataGridViewTextBoxColumn colEposta;
        private DataGridViewTextBoxColumn colTelefon;
        private DataGridViewTextBoxColumn colAdres;
    }
}