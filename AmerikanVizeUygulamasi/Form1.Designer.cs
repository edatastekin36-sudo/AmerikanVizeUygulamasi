namespace AmerikanVizeUygulamasi
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUygulamaAdi = new Label();
            btnBasvuruSahibi = new Button();
            btnVizeBasvurusu = new Button();
            btnRandevu = new Button();
            btnBelge = new Button();
            btnVizeKarari = new Button();
            btnOdeme = new Button();
            pnlSolMenu = new Panel();
            btnMulakat = new Button();
            panel1 = new Panel();
            lblAltBaslik = new Label();
            pnlAnaIcerik = new Panel();
            pnlSonIslemler = new Panel();
            lblBilgi = new Label();
            lblSonIslemler = new Label();
            pnlKart3 = new Panel();
            lblSonuclananBasvuru = new Label();
            lbl2 = new Label();
            pnlKart2 = new Panel();
            lblBekleyenRandevu = new Label();
            lbl3 = new Label();
            pnlKart1 = new Panel();
            lblToplamBasvuru = new Label();
            lbl1 = new Label();
            lblAciklama = new Label();
            lblHosgeldiniz = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            pnlSolMenu.SuspendLayout();
            pnlAnaIcerik.SuspendLayout();
            pnlSonIslemler.SuspendLayout();
            pnlKart3.SuspendLayout();
            pnlKart2.SuspendLayout();
            pnlKart1.SuspendLayout();
            SuspendLayout();
            // 
            // lblUygulamaAdi
            // 
            lblUygulamaAdi.AutoSize = true;
            lblUygulamaAdi.BackColor = Color.White;
            lblUygulamaAdi.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblUygulamaAdi.ForeColor = SystemColors.ActiveCaptionText;
            lblUygulamaAdi.Location = new Point(138, 36);
            lblUygulamaAdi.Name = "lblUygulamaAdi";
            lblUygulamaAdi.Size = new Size(140, 18);
            lblUygulamaAdi.TabIndex = 0;
            lblUygulamaAdi.Text = "    AMERİKAN VİZE ";
            // 
            // btnBasvuruSahibi
            // 
            btnBasvuruSahibi.BackColor = SystemColors.ButtonHighlight;
            btnBasvuruSahibi.Location = new Point(20, 156);
            btnBasvuruSahibi.Name = "btnBasvuruSahibi";
            btnBasvuruSahibi.Size = new Size(182, 66);
            btnBasvuruSahibi.TabIndex = 1;
            btnBasvuruSahibi.Text = "\tBaşvuru Sahibi";
            btnBasvuruSahibi.UseVisualStyleBackColor = false;
            btnBasvuruSahibi.Click += btnBasvuruSahibi_Click;
            // 
            // btnVizeBasvurusu
            // 
            btnVizeBasvurusu.BackColor = SystemColors.ButtonHighlight;
            btnVizeBasvurusu.Location = new Point(217, 156);
            btnVizeBasvurusu.Name = "btnVizeBasvurusu";
            btnVizeBasvurusu.Size = new Size(182, 66);
            btnVizeBasvurusu.TabIndex = 2;
            btnVizeBasvurusu.Text = "Vize Başvurusu";
            btnVizeBasvurusu.UseVisualStyleBackColor = false;
            btnVizeBasvurusu.Click += btnVizeBasvurusu_Click;
            // 
            // btnRandevu
            // 
            btnRandevu.BackColor = SystemColors.ButtonHighlight;
            btnRandevu.Location = new Point(20, 259);
            btnRandevu.Name = "btnRandevu";
            btnRandevu.Size = new Size(182, 66);
            btnRandevu.TabIndex = 3;
            btnRandevu.Text = "Randevu İşlemleri";
            btnRandevu.UseVisualStyleBackColor = false;
            btnRandevu.Click += btnRandevu_Click;
            // 
            // btnBelge
            // 
            btnBelge.BackColor = SystemColors.ButtonHighlight;
            btnBelge.Location = new Point(20, 358);
            btnBelge.Name = "btnBelge";
            btnBelge.Size = new Size(182, 66);
            btnBelge.TabIndex = 4;
            btnBelge.Text = "Belge İşlemleri";
            btnBelge.UseVisualStyleBackColor = false;
            btnBelge.Click += btnBelge_Click;
            // 
            // btnVizeKarari
            // 
            btnVizeKarari.BackColor = SystemColors.ButtonHighlight;
            btnVizeKarari.Location = new Point(217, 358);
            btnVizeKarari.Name = "btnVizeKarari";
            btnVizeKarari.Size = new Size(182, 66);
            btnVizeKarari.TabIndex = 5;
            btnVizeKarari.Text = "Vize Kararı Sorgula";
            btnVizeKarari.UseVisualStyleBackColor = false;
            btnVizeKarari.Click += btnVizeKarari_Click;
            // 
            // btnOdeme
            // 
            btnOdeme.BackColor = SystemColors.ButtonHighlight;
            btnOdeme.Location = new Point(20, 445);
            btnOdeme.Name = "btnOdeme";
            btnOdeme.Size = new Size(182, 66);
            btnOdeme.TabIndex = 6;
            btnOdeme.Text = "Ödeme İşlemleri";
            btnOdeme.UseVisualStyleBackColor = false;
            btnOdeme.Click += btnOdeme_Click;
            // 
            // pnlSolMenu
            // 
            pnlSolMenu.BackColor = Color.FromArgb(232, 241, 250);
            pnlSolMenu.Controls.Add(btnMulakat);
            pnlSolMenu.Controls.Add(panel1);
            pnlSolMenu.Controls.Add(lblAltBaslik);
            pnlSolMenu.Controls.Add(btnOdeme);
            pnlSolMenu.Controls.Add(lblUygulamaAdi);
            pnlSolMenu.Controls.Add(btnVizeKarari);
            pnlSolMenu.Controls.Add(btnBasvuruSahibi);
            pnlSolMenu.Controls.Add(btnBelge);
            pnlSolMenu.Controls.Add(btnVizeBasvurusu);
            pnlSolMenu.Controls.Add(btnRandevu);
            pnlSolMenu.Dock = DockStyle.Left;
            pnlSolMenu.Location = new Point(0, 0);
            pnlSolMenu.Name = "pnlSolMenu";
            pnlSolMenu.Size = new Size(419, 653);
            pnlSolMenu.TabIndex = 7;
            // 
            // btnMulakat
            // 
            btnMulakat.BackColor = Color.White;
            btnMulakat.Location = new Point(217, 259);
            btnMulakat.Name = "btnMulakat";
            btnMulakat.Size = new Size(182, 66);
            btnMulakat.TabIndex = 9;
            btnMulakat.Text = "Mülakat İşlemleri";
            btnMulakat.UseVisualStyleBackColor = false;
            btnMulakat.Click += btnMulakat_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(424, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(646, 463);
            panel1.TabIndex = 8;
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.BackColor = Color.White;
            lblAltBaslik.Font = new Font("Arial Narrow", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAltBaslik.Location = new Point(20, 97);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(132, 20);
            lblAltBaslik.TabIndex = 8;
            lblAltBaslik.Text = "   BAŞVURU SİSTEMİ";
            // 
            // pnlAnaIcerik
            // 
            pnlAnaIcerik.BackColor = Color.FromArgb(247, 249, 252);
            pnlAnaIcerik.BorderStyle = BorderStyle.FixedSingle;
            pnlAnaIcerik.Controls.Add(pnlSonIslemler);
            pnlAnaIcerik.Controls.Add(pnlKart3);
            pnlAnaIcerik.Controls.Add(pnlKart2);
            pnlAnaIcerik.Controls.Add(pnlKart1);
            pnlAnaIcerik.Controls.Add(lblAciklama);
            pnlAnaIcerik.Controls.Add(lblHosgeldiniz);
            pnlAnaIcerik.Dock = DockStyle.Fill;
            pnlAnaIcerik.Font = new Font("Microsoft Sans Serif", 8.25F);
            pnlAnaIcerik.Location = new Point(419, 0);
            pnlAnaIcerik.Name = "pnlAnaIcerik";
            pnlAnaIcerik.Size = new Size(846, 653);
            pnlAnaIcerik.TabIndex = 8;
            // 
            // pnlSonIslemler
            // 
            pnlSonIslemler.Controls.Add(lblBilgi);
            pnlSonIslemler.Controls.Add(lblSonIslemler);
            pnlSonIslemler.Dock = DockStyle.Bottom;
            pnlSonIslemler.Location = new Point(0, 504);
            pnlSonIslemler.Name = "pnlSonIslemler";
            pnlSonIslemler.Size = new Size(844, 147);
            pnlSonIslemler.TabIndex = 11;
            // 
            // lblBilgi
            // 
            lblBilgi.AutoSize = true;
            lblBilgi.Location = new Point(35, 90);
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Size = new Size(646, 17);
            lblBilgi.TabIndex = 11;
            lblBilgi.Text = "Bu uygulama, Amerikan vizesi başvuru ve konsolosluk süreçlerinin yönetilmesi amacıyla geliştirilmiştir.";
            // 
            // lblSonIslemler
            // 
            lblSonIslemler.AutoSize = true;
            lblSonIslemler.ForeColor = Color.Black;
            lblSonIslemler.Location = new Point(35, 36);
            lblSonIslemler.Name = "lblSonIslemler";
            lblSonIslemler.Size = new Size(131, 17);
            lblSonIslemler.TabIndex = 11;
            lblSonIslemler.Text = "SİSTEM HAKKINDA";
            // 
            // pnlKart3
            // 
            pnlKart3.Controls.Add(lblSonuclananBasvuru);
            pnlKart3.Controls.Add(lbl2);
            pnlKart3.Location = new Point(304, 199);
            pnlKart3.Name = "pnlKart3";
            pnlKart3.Size = new Size(257, 125);
            pnlKart3.TabIndex = 11;
            // 
            // lblSonuclananBasvuru
            // 
            lblSonuclananBasvuru.AutoSize = true;
            lblSonuclananBasvuru.Font = new Font("Arial Black", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSonuclananBasvuru.Location = new Point(36, 69);
            lblSonuclananBasvuru.Name = "lblSonuclananBasvuru";
            lblSonuclananBasvuru.Size = new Size(17, 18);
            lblSonuclananBasvuru.TabIndex = 11;
            lblSonuclananBasvuru.Text = "0";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Font = new Font("Arial Black", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbl2.ForeColor = Color.DimGray;
            lbl2.Location = new Point(36, 35);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(186, 18);
            lbl2.TabIndex = 11;
            lbl2.Text = "SONUÇLANAN BAŞVURU";
            // 
            // pnlKart2
            // 
            pnlKart2.Controls.Add(lblBekleyenRandevu);
            pnlKart2.Controls.Add(lbl3);
            pnlKart2.Location = new Point(584, 199);
            pnlKart2.Name = "pnlKart2";
            pnlKart2.Size = new Size(257, 125);
            pnlKart2.TabIndex = 11;
            // 
            // lblBekleyenRandevu
            // 
            lblBekleyenRandevu.AutoSize = true;
            lblBekleyenRandevu.Font = new Font("Arial Black", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBekleyenRandevu.Location = new Point(27, 70);
            lblBekleyenRandevu.Name = "lblBekleyenRandevu";
            lblBekleyenRandevu.Size = new Size(17, 18);
            lblBekleyenRandevu.TabIndex = 11;
            lblBekleyenRandevu.Text = "0";
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Font = new Font("Arial Black", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbl3.ForeColor = Color.DimGray;
            lbl3.Location = new Point(27, 25);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(161, 18);
            lbl3.TabIndex = 11;
            lbl3.Text = "BEKLEYEN RANDEVU";
            // 
            // pnlKart1
            // 
            pnlKart1.Controls.Add(lblToplamBasvuru);
            pnlKart1.Controls.Add(lbl1);
            pnlKart1.Location = new Point(35, 199);
            pnlKart1.Name = "pnlKart1";
            pnlKart1.Size = new Size(257, 125);
            pnlKart1.TabIndex = 9;
            // 
            // lblToplamBasvuru
            // 
            lblToplamBasvuru.AutoSize = true;
            lblToplamBasvuru.Font = new Font("Arial Black", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblToplamBasvuru.ForeColor = Color.Black;
            lblToplamBasvuru.Location = new Point(27, 69);
            lblToplamBasvuru.Name = "lblToplamBasvuru";
            lblToplamBasvuru.Size = new Size(17, 18);
            lblToplamBasvuru.TabIndex = 11;
            lblToplamBasvuru.Text = "0";
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.BackColor = Color.FromArgb(247, 249, 252);
            lbl1.Font = new Font("Arial Black", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lbl1.ForeColor = Color.DimGray;
            lbl1.Location = new Point(18, 35);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(147, 18);
            lbl1.TabIndex = 11;
            lbl1.Text = " TOPLAM BAŞVURU";
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAciklama.ForeColor = Color.DimGray;
            lblAciklama.Location = new Point(35, 96);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(428, 20);
            lblAciklama.TabIndex = 9;
            lblAciklama.Text = "Başvuru ve konsolosluk işlemlerinizi buradan yönetebilirsiniz.";
            // 
            // lblHosgeldiniz
            // 
            lblHosgeldiniz.AutoSize = true;
            lblHosgeldiniz.Font = new Font("Microsoft YaHei", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblHosgeldiniz.Location = new Point(35, 60);
            lblHosgeldiniz.Name = "lblHosgeldiniz";
            lblHosgeldiniz.Size = new Size(241, 19);
            lblHosgeldiniz.TabIndex = 9;
            lblHosgeldiniz.Text = "Amerikan Vize Başvuru Sistemi";
            // 
            // panel2
            // 
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(0, 0);
            panel2.TabIndex = 9;
            // 
            // panel3
            // 
            panel3.Location = new Point(427, 8);
            panel3.Name = "panel3";
            panel3.Size = new Size(0, 0);
            panel3.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1265, 653);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(pnlAnaIcerik);
            Controls.Add(pnlSolMenu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Amerikan Vize Başvuru Sistemi";
            Load += Form1_Load;
            pnlSolMenu.ResumeLayout(false);
            pnlSolMenu.PerformLayout();
            pnlAnaIcerik.ResumeLayout(false);
            pnlAnaIcerik.PerformLayout();
            pnlSonIslemler.ResumeLayout(false);
            pnlSonIslemler.PerformLayout();
            pnlKart3.ResumeLayout(false);
            pnlKart3.PerformLayout();
            pnlKart2.ResumeLayout(false);
            pnlKart2.PerformLayout();
            pnlKart1.ResumeLayout(false);
            pnlKart1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btnBasvuruSahibi;
        private Button btnVizeBasvurusu;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button btnRandevu;
        private Button btnBelge;
        private Button btnVizeKarari;
        private Button btnOdeme;
        private Panel pnlSolMenu;
        private Label lblUygulamaAdi;
        private Label lblAltBaslik;
        private Panel panel1;
        private Panel panel2;
        private Panel pnlAnaIcerik;
        private Label lblAciklama;
        private Label lblHosgeldiniz;
        private Panel pnlKart1;
        private Panel panel3;
        private Panel pnlKart3;
        private Panel pnlKart2;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label lblBasvuruSayisi;
        private Label lblKartBaslik1;
        private Label lblKartBaslik3;
        private Label lblBekleyenRandevu;
        private Label lblKartBaslik2;
        private Label lblSonuclananBasvuru;
        private Panel pnlSonIslemler;
        private Label lblSonIslemler;
        private Label lblBilgi;
        private Button btnMulakat;
        private Label lblToplamBasvuru;
        private Label lblBekleyenBasvuru;
        private Label lblSonucSayısı;
        private Label lbl2;
        private Label lbl1;
        private Label lbl3;
    }
}
