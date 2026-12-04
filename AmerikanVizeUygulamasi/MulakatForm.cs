
using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace AmerikanVizeUygulamasi
{
    public partial class MulakatForm : Form
    {
        Veritabani veritabani = new Veritabani();

        int seciliMulakatId = -1;

        public MulakatForm()
        {
            InitializeComponent();

            // Gorevli kodlarini ComboBox'a ekle
            cboGorevliKodu.DropDownStyle = ComboBoxStyle.DropDownList;

            cboGorevliKodu.Items.Clear();
            cboGorevliKodu.Items.Add("GOREVLI001");
            cboGorevliKodu.Items.Add("GOREVLI002");
            cboGorevliKodu.Items.Add("GOREVLI003");
            cboGorevliKodu.Items.Add("GOREVLI004");

            cboGorevliKodu.SelectedIndex = -1;

            // ComboBox ayarlari
            cboRandevu.DropDownStyle = ComboBoxStyle.DropDownList;

            // Olaylari bagla
            Load += MulakatForm_Load;

            btnEkle.Click += btnEkle_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnAra.Click += btnAra_Click;

            dgvMulakatlar.CellClick += dgvMulakatlar_CellClick;

            cboRandevu.SelectedIndexChanged += cboRandevu_SelectedIndexChanged;
        }

        private void MulakatForm_Load(object sender, EventArgs e)
        {
            RandevulariYukle();
            MulakatlariYukle();
        }

        // Randevulari ComboBox'a yukle
        private void RandevulariYukle()
        {
            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            r.randevu_id,
                            r.randevu_id::text || ' - ' ||
                            r.ad || ' ' || r.soyad || ' - ' ||
                            TO_CHAR(r.randevu_tarihi, 'DD.MM.YYYY')
                            AS randevu_bilgisi,
                            r.ad,
                            r.soyad,
                            r.randevu_tarihi
                        FROM randevu r
                        ORDER BY r.randevu_id";

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        cboRandevu.DataSource = null;
                        cboRandevu.DataSource = tablo;
                        cboRandevu.DisplayMember = "randevu_bilgisi";
                        cboRandevu.ValueMember = "randevu_id";
                        cboRandevu.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Randevular yuklenirken hata olustu: " + hata.Message);
            }
        }

        // Secilen randevuya gore ad, soyad ve tarihi doldur
        private void cboRandevu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboRandevu.SelectedItem is DataRowView satir)
            {
                txtAd.Text = satir["ad"].ToString();
                txtSoyad.Text = satir["soyad"].ToString();

                dtpMulakatTarihi.Value =
                    TarihDonustur(satir["randevu_tarihi"]);
            }
        }

        // Veritabanindaki mulakatlari listele
        private void MulakatlariYukle(string arama = "")
        {
            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            m.mulakat_id,
                            m.randevu_id,
                            m.ad,
                            m.soyad,
                            m.gorevli_kodu,
                            m.mulakat_tarihi,
                            r.randevu_tarihi AS ilgili_randevu_tarihi
                        FROM mulakat_kaydi m
                        INNER JOIN randevu r
                            ON m.randevu_id = r.randevu_id";

                    if (!string.IsNullOrWhiteSpace(arama))
                    {
                        sorgu += @"
                            WHERE
                                m.ad ILIKE @arama OR
                                m.soyad ILIKE @arama OR
                                m.gorevli_kodu ILIKE @arama";
                    }

                    sorgu += " ORDER BY m.mulakat_id";

                    using (NpgsqlCommand komut =
                           new NpgsqlCommand(sorgu, baglanti))
                    {
                        if (!string.IsNullOrWhiteSpace(arama))
                        {
                            komut.Parameters.AddWithValue(
                                "@arama", "%" + arama + "%");
                        }

                        using (NpgsqlDataAdapter adapter =
                               new NpgsqlDataAdapter(komut))
                        {
                            DataTable tablo = new DataTable();
                            adapter.Fill(tablo);

                            dgvMulakatlar.DataSource = tablo;

                            if (dgvMulakatlar.Columns.Contains("mulakat_id"))
                                dgvMulakatlar.Columns["mulakat_id"].Visible = false;

                            if (dgvMulakatlar.Columns.Contains("randevu_id"))
                                dgvMulakatlar.Columns["randevu_id"].Visible = false;

                            if (dgvMulakatlar.Columns.Contains("ilgili_randevu_tarihi"))
                                dgvMulakatlar.Columns["ilgili_randevu_tarihi"].Visible = false;

                            dgvMulakatlar.AutoSizeColumnsMode =
                                DataGridViewAutoSizeColumnsMode.Fill;

                            dgvMulakatlar.SelectionMode =
                                DataGridViewSelectionMode.FullRowSelect;

                            dgvMulakatlar.MultiSelect = false;
                            dgvMulakatlar.ReadOnly = true;
                            dgvMulakatlar.AllowUserToAddRows = false;
                        }
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Mulakatlar yuklenirken hata olustu: " + hata.Message);
            }
        }

        // Tarih degerini DateTime'a donustur
        private DateTime TarihDonustur(object deger)
        {
            if (deger is DateOnly tarih)
            {
                return tarih.ToDateTime(TimeOnly.MinValue);
            }

            if (deger is DateTime dateTime)
            {
                return dateTime;
            }

            return Convert.ToDateTime(deger);
        }

        // Alanlari kontrol et
        private bool AlanlariKontrolEt()
        {
            if (cboRandevu.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen randevu seciniz.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Ad alani bos birakilamaz.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Soyad alani bos birakilamaz.");
                return false;
            }

            if (cboGorevliKodu.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen gorevli kodu seciniz.");
                return false;
            }

            DataRowView secilenRandevu =
                cboRandevu.SelectedItem as DataRowView;

            if (secilenRandevu == null)
            {
                MessageBox.Show("Gecerli bir randevu seciniz.");
                return false;
            }

            DateTime randevuTarihi =
                TarihDonustur(secilenRandevu["randevu_tarihi"]);

            if (dtpMulakatTarihi.Value.Date != randevuTarihi.Date)
            {
                MessageBox.Show(
                    "Mulakat tarihi, ilgili randevu tarihiyle ayni olmalidir.");
                return false;
            }

            return true;
        }

        // Mulakat ekle
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!AlanlariKontrolEt())
                return;

            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        INSERT INTO mulakat_kaydi
                        (randevu_id, ad, soyad, gorevli_kodu, mulakat_tarihi)
                        VALUES
                        (@randevu_id, @ad, @soyad, @gorevli_kodu, @mulakat_tarihi)";

                    using (NpgsqlCommand komut =
                           new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@randevu_id",
                            Convert.ToInt32(cboRandevu.SelectedValue));

                        komut.Parameters.AddWithValue("@ad", txtAd.Text);
                        komut.Parameters.AddWithValue("@soyad", txtSoyad.Text);

                        komut.Parameters.AddWithValue(
                            "@gorevli_kodu", cboGorevliKodu.Text);

                        komut.Parameters.AddWithValue(
                            "@mulakat_tarihi",
                            DateOnly.FromDateTime(dtpMulakatTarihi.Value));

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Mulakat basariyla eklendi.");

                FormuTemizle();
                MulakatlariYukle();
            }
            catch (PostgresException hata)
            {
                if (hata.SqlState == "23505")
                {
                    MessageBox.Show(
                        "Bu randevu icin zaten bir mulakat kaydi bulunuyor.");
                }
                else
                {
                    MessageBox.Show("Ekleme hatasi: " + hata.MessageText);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ekleme hatasi: " + hata.Message);
            }
        }

        // Mulakat guncelle
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMulakatId == -1)
            {
                MessageBox.Show("Lutfen guncellenecek mulakati seciniz.");
                return;
            }

            if (!AlanlariKontrolEt())
                return;

            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        UPDATE mulakat_kaydi
                        SET
                            randevu_id = @randevu_id,
                            ad = @ad,
                            soyad = @soyad,
                            gorevli_kodu = @gorevli_kodu,
                            mulakat_tarihi = @mulakat_tarihi
                        WHERE mulakat_id = @mulakat_id";

                    using (NpgsqlCommand komut =
                           new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@randevu_id",
                            Convert.ToInt32(cboRandevu.SelectedValue));

                        komut.Parameters.AddWithValue("@ad", txtAd.Text);
                        komut.Parameters.AddWithValue("@soyad", txtSoyad.Text);

                        komut.Parameters.AddWithValue(
                            "@gorevli_kodu", cboGorevliKodu.Text);

                        komut.Parameters.AddWithValue(
                            "@mulakat_tarihi",
                            DateOnly.FromDateTime(dtpMulakatTarihi.Value));

                        komut.Parameters.AddWithValue(
                            "@mulakat_id", seciliMulakatId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Mulakat basariyla guncellendi.");

                FormuTemizle();
                MulakatlariYukle();
            }
            catch (PostgresException hata)
            {
                if (hata.SqlState == "23505")
                {
                    MessageBox.Show(
                        "Secilen randevuya ait baska bir mulakat kaydi zaten bulunuyor.");
                }
                else
                {
                    MessageBox.Show("Guncelleme hatasi: " + hata.MessageText);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Guncelleme hatasi: " + hata.Message);
            }
        }

        // Tablodan secilen mulakatin bilgilerini alanlara getir
        private void dgvMulakatlar_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir =
                dgvMulakatlar.Rows[e.RowIndex];

            seciliMulakatId =
                Convert.ToInt32(satir.Cells["mulakat_id"].Value);

            int randevuId =
                Convert.ToInt32(satir.Cells["randevu_id"].Value);

            cboRandevu.SelectedValue = randevuId;

            txtAd.Text = satir.Cells["ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["soyad"].Value.ToString();

            string gorevliKodu =
                satir.Cells["gorevli_kodu"].Value.ToString();

            cboGorevliKodu.SelectedItem = gorevliKodu;

            dtpMulakatTarihi.Value =
                TarihDonustur(satir.Cells["mulakat_tarihi"].Value);
        }

        // Mulakat sil
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliMulakatId == -1)
            {
                MessageBox.Show("Lutfen silinecek mulakati seciniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Secilen mulakat kaydini silmek istiyor musunuz?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        DELETE FROM mulakat_kaydi
                        WHERE mulakat_id = @mulakat_id";

                    using (NpgsqlCommand komut =
                           new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@mulakat_id", seciliMulakatId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Mulakat kaydi silindi.");

                FormuTemizle();
                MulakatlariYukle();
            }
            catch (PostgresException hata)
            {
                if (hata.SqlState == "23503")
                {
                    MessageBox.Show(
                        "Bu mulakat kaydi baska bir tablo tarafindan kullanildigi icin silinemiyor.");
                }
                else
                {
                    MessageBox.Show("Silme hatasi: " + hata.MessageText);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Silme hatasi: " + hata.Message);
            }
        }

        // Arama yap
        private void btnAra_Click(object sender, EventArgs e)
        {
            MulakatlariYukle(txtAra.Text.Trim());
        }

        // Alanlari temizle
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            MulakatlariYukle();
        }

        private void FormuTemizle()
        {
            seciliMulakatId = -1;

            cboRandevu.SelectedIndex = -1;

            txtAd.Clear();
            txtSoyad.Clear();

            cboGorevliKodu.SelectedIndex = -1;

            dtpMulakatTarihi.Value = DateTime.Today;

            txtAra.Clear();

            dgvMulakatlar.ClearSelection();
        }

        private void cboGorevliKodu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
