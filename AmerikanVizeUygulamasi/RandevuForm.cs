
using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace AmerikanVizeUygulamasi
{
    public partial class RandevuForm : Form
    {
        private Veritabani veritabani = new Veritabani();
        private int seciliRandevuId = -1;

        public RandevuForm()
        {
            InitializeComponent();

            // ComboBox ayarlari
            cboVizeBasvurusu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKonsoloslukMerkezi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRandevuTuru.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRandevuDurumu.DropDownStyle = ComboBoxStyle.DropDownList;

            // Saat secimi
            dtpRandevuSaati.Format = DateTimePickerFormat.Custom;
            dtpRandevuSaati.CustomFormat = "HH:mm";
            dtpRandevuSaati.ShowUpDown = true;

            // Randevu turleri
            cboRandevuTuru.Items.Add("Vize Görüşmesi");
            cboRandevuTuru.Items.Add("Belge Teslimi");
            cboRandevuTuru.Items.Add("Parmak İzi");

            // Randevu durumlari
            cboRandevuDurumu.Items.Add("Aktif");
            cboRandevuDurumu.Items.Add("Iptal");

            // Buton olaylari
            btnEkle.Click += btnEkle_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnAra.Click += btnAra_Click;

            // Tablo secim olayi
            dgvRandevular.CellClick += dgvRandevular_CellClick;

            // Form acildiginda verileri yukle
            BasvurulariYukle();
            MerkezleriYukle();
            RandevulariYukle();
        }

        // Vize basvurularini ComboBox'a yukler
        private void BasvurulariYukle()
        {
            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            vize_basvurusu_id,
                            basvuru_kodu || ' - ' || ad || ' ' || soyad AS basvuru_bilgisi
                        FROM VIZE_BASVURUSU
                        ORDER BY vize_basvurusu_id";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        cboVizeBasvurusu.DataSource = tablo;
                        cboVizeBasvurusu.DisplayMember = "basvuru_bilgisi";
                        cboVizeBasvurusu.ValueMember = "vize_basvurusu_id";
                        cboVizeBasvurusu.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Vize basvurulari yuklenemedi: " + hata.Message);
            }
        }

        // Konsolosluk merkezlerini ComboBox'a yukler
        private void MerkezleriYukle()
        {
            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT merkez_id, merkez_adi
                        FROM KONSOLOSLUK_MERKEZI
                        ORDER BY merkez_id";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        cboKonsoloslukMerkezi.DataSource = tablo;
                        cboKonsoloslukMerkezi.DisplayMember = "merkez_adi";
                        cboKonsoloslukMerkezi.ValueMember = "merkez_id";
                        cboKonsoloslukMerkezi.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Konsolosluk merkezleri yuklenemedi: " + hata.Message);
            }
        }

        // Randevulari DataGridView'e yukler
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
                            v.basvuru_kodu,
                            r.vize_basvurusu_id,
                            r.merkez_id,
                            r.ad,
                            r.soyad,
                            k.merkez_adi,
                            r.randevu_tarihi,
                            r.randevu_saati,
                            r.randevu_turu,
                            r.randevu_durumu
                        FROM RANDEVU r
                        INNER JOIN VIZE_BASVURUSU v
                            ON r.vize_basvurusu_id = v.vize_basvurusu_id
                        INNER JOIN KONSOLOSLUK_MERKEZI k
                            ON r.merkez_id = k.merkez_id
                        ORDER BY r.randevu_tarihi, r.randevu_saati";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvRandevular.DataSource = tablo;

                        dgvRandevular.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;

                        dgvRandevular.SelectionMode =
                            DataGridViewSelectionMode.FullRowSelect;

                        dgvRandevular.MultiSelect = false;
                        dgvRandevular.ReadOnly = true;
                        dgvRandevular.AllowUserToAddRows = false;

                        dgvRandevular.Columns["randevu_id"].Visible = false;
                        dgvRandevular.Columns["vize_basvurusu_id"].Visible = false;
                        dgvRandevular.Columns["merkez_id"].Visible = false;

                        dgvRandevular.Columns["basvuru_kodu"].HeaderText = "Basvuru Kodu";
                        dgvRandevular.Columns["ad"].HeaderText = "Ad";
                        dgvRandevular.Columns["soyad"].HeaderText = "Soyad";
                        dgvRandevular.Columns["merkez_adi"].HeaderText = "Konsolosluk Merkezi";
                        dgvRandevular.Columns["randevu_tarihi"].HeaderText = "Randevu Tarihi";
                        dgvRandevular.Columns["randevu_saati"].HeaderText = "Randevu Saati";
                        dgvRandevular.Columns["randevu_turu"].HeaderText = "Randevu Turu";
                        dgvRandevular.Columns["randevu_durumu"].HeaderText = "Durum";
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Randevular yuklenemedi: " + hata.Message);
            }
        }

        // Secilen randevunun bilgilerini alanlara getirir
        private void dgvRandevular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvRandevular.Rows[e.RowIndex];

            seciliRandevuId = Convert.ToInt32(
                satir.Cells["randevu_id"].Value);

            cboVizeBasvurusu.SelectedValue =
                Convert.ToInt32(satir.Cells["vize_basvurusu_id"].Value);

            cboKonsoloslukMerkezi.SelectedValue =
                Convert.ToInt32(satir.Cells["merkez_id"].Value);

            txtAd.Text = satir.Cells["ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["soyad"].Value.ToString();

            // DATE degerini DateOnly veya DateTime olarak okuyabilir
            object tarihDegeri = satir.Cells["randevu_tarihi"].Value;

            if (tarihDegeri is DateOnly tarih)
            {
                dtpRandevuTarihi.Value =
                    tarih.ToDateTime(TimeOnly.MinValue);
            }
            else
            {
                dtpRandevuTarihi.Value =
                    Convert.ToDateTime(tarihDegeri);
            }

            
            // TIME degeri TimeOnly olarak gelir
            TimeOnly saat = (TimeOnly)satir.Cells["randevu_saati"].Value;

            dtpRandevuSaati.Value = DateTime.Today.Add(saat.ToTimeSpan());

            cboRandevuTuru.SelectedItem =
                satir.Cells["randevu_turu"].Value.ToString();

            cboRandevuDurumu.SelectedItem =
                satir.Cells["randevu_durumu"].Value.ToString();
        }

        // Alanlari kontrol eder
        private bool AlanlariKontrolEt()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Ad alanini doldurunuz.");
                txtAd.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Soyad alanini doldurunuz.");
                txtSoyad.Focus();
                return false;
            }

            if (cboVizeBasvurusu.SelectedIndex == -1)
            {
                MessageBox.Show("Vize basvurusu seciniz.");
                return false;
            }

            if (cboKonsoloslukMerkezi.SelectedIndex == -1)
            {
                MessageBox.Show("Konsolosluk merkezi seciniz.");
                return false;
            }

            if (cboRandevuTuru.SelectedIndex == -1)
            {
                MessageBox.Show("Randevu turu seciniz.");
                return false;
            }

            if (cboRandevuDurumu.SelectedIndex == -1)
            {
                MessageBox.Show("Randevu durumu seciniz.");
                return false;
            }

            if (dtpRandevuTarihi.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Gecmis bir tarihe randevu verilemez.");
                return false;
            }

            return true;
        }

        // SQL parametrelerini ekler
        private void ParametreleriEkle(NpgsqlCommand komut)
        {
            komut.Parameters.AddWithValue(
                "basvuruId",
                Convert.ToInt32(cboVizeBasvurusu.SelectedValue));

            komut.Parameters.AddWithValue(
                "merkezId",
                Convert.ToInt32(cboKonsoloslukMerkezi.SelectedValue));

            komut.Parameters.AddWithValue("ad", txtAd.Text.Trim());
            komut.Parameters.AddWithValue("soyad", txtSoyad.Text.Trim());

            komut.Parameters.AddWithValue(
                "tarih",
                dtpRandevuTarihi.Value.Date);

            komut.Parameters.AddWithValue(
                "saat",
                dtpRandevuSaati.Value.TimeOfDay);

            komut.Parameters.AddWithValue(
                "tur",
                cboRandevuTuru.SelectedItem.ToString());

            komut.Parameters.AddWithValue(
                "durum",
                cboRandevuDurumu.SelectedItem.ToString());
        }

        // Randevu ekleme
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
                        INSERT INTO RANDEVU
                        (
                            vize_basvurusu_id,
                            merkez_id,
                            ad,
                            soyad,
                            randevu_tarihi,
                            randevu_saati,
                            randevu_turu,
                            randevu_durumu
                        )
                        VALUES
                        (
                            @basvuruId,
                            @merkezId,
                            @ad,
                            @soyad,
                            @tarih,
                            @saat,
                            @tur,
                            @durum
                        )";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        ParametreleriEkle(komut);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Randevu basariyla eklendi.");

                RandevulariYukle();
                FormuTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Randevu eklenemedi: " + hata.Message);
            }
        }

        // Randevu guncelleme
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliRandevuId == -1)
            {
                MessageBox.Show("Guncellemek icin tablodan randevu seciniz.");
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
                        UPDATE RANDEVU
                        SET
                            vize_basvurusu_id = @basvuruId,
                            merkez_id = @merkezId,
                            ad = @ad,
                            soyad = @soyad,
                            randevu_tarihi = @tarih,
                            randevu_saati = @saat,
                            randevu_turu = @tur,
                            randevu_durumu = @durum
                        WHERE randevu_id = @randevuId";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        ParametreleriEkle(komut);

                        komut.Parameters.AddWithValue(
                            "randevuId",
                            seciliRandevuId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Randevu basariyla guncellendi.");

                RandevulariYukle();
                FormuTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Randevu guncellenemedi: " + hata.Message);
            }
        }

        // Randevu silme
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliRandevuId == -1)
            {
                MessageBox.Show("Silmek icin tablodan randevu seciniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Secilen randevuyu silmek istiyor musunuz?",
                "Randevu Silme",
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
                        DELETE FROM RANDEVU
                        WHERE randevu_id = @randevuId";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "randevuId",
                            seciliRandevuId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Randevu basariyla silindi.");

                RandevulariYukle();
                FormuTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Randevu silinemedi. Bu randevuya bagli mulakat kaydi olabilir.\n\n" +
                    hata.Message);
            }
        }

        // Randevu arama
        private void btnAra_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAra.Text))
            {
                RandevulariYukle();
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            r.randevu_id,
                            v.basvuru_kodu,
                            r.vize_basvurusu_id,
                            r.merkez_id,
                            r.ad,
                            r.soyad,
                            k.merkez_adi,
                            r.randevu_tarihi,
                            r.randevu_saati,
                            r.randevu_turu,
                            r.randevu_durumu
                        FROM RANDEVU r
                        INNER JOIN VIZE_BASVURUSU v
                            ON r.vize_basvurusu_id = v.vize_basvurusu_id
                        INNER JOIN KONSOLOSLUK_MERKEZI k
                            ON r.merkez_id = k.merkez_id
                        WHERE
                            r.ad ILIKE @arama
                            OR r.soyad ILIKE @arama
                            OR v.basvuru_kodu ILIKE @arama
                        ORDER BY r.randevu_tarihi, r.randevu_saati";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "arama",
                            "%" + txtAra.Text.Trim() + "%");

                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvRandevular.DataSource = tablo;

                        dgvRandevular.AutoSizeColumnsMode =
                            DataGridViewAutoSizeColumnsMode.Fill;

                        dgvRandevular.SelectionMode =
                            DataGridViewSelectionMode.FullRowSelect;

                        dgvRandevular.MultiSelect = false;
                        dgvRandevular.ReadOnly = true;
                        dgvRandevular.AllowUserToAddRows = false;

                        dgvRandevular.Columns["randevu_id"].Visible = false;
                        dgvRandevular.Columns["vize_basvurusu_id"].Visible = false;
                        dgvRandevular.Columns["merkez_id"].Visible = false;

                        dgvRandevular.Columns["basvuru_kodu"].HeaderText = "Basvuru Kodu";
                        dgvRandevular.Columns["ad"].HeaderText = "Ad";
                        dgvRandevular.Columns["soyad"].HeaderText = "Soyad";
                        dgvRandevular.Columns["merkez_adi"].HeaderText = "Konsolosluk Merkezi";
                        dgvRandevular.Columns["randevu_tarihi"].HeaderText = "Randevu Tarihi";
                        dgvRandevular.Columns["randevu_saati"].HeaderText = "Randevu Saati";
                        dgvRandevular.Columns["randevu_turu"].HeaderText = "Randevu Turu";
                        dgvRandevular.Columns["randevu_durumu"].HeaderText = "Durum";
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Arama sirasinda hata olustu: " + hata.Message);
            }
        }

        // Alanlari temizleme
        private void FormuTemizle()
        {
            seciliRandevuId = -1;

            txtAd.Clear();
            txtSoyad.Clear();
            txtAra.Clear();

            cboVizeBasvurusu.SelectedIndex = -1;
            cboKonsoloslukMerkezi.SelectedIndex = -1;
            cboRandevuTuru.SelectedIndex = -1;
            cboRandevuDurumu.SelectedIndex = -1;

            dtpRandevuTarihi.Value = DateTime.Today;
            dtpRandevuSaati.Value = DateTime.Today;

            dgvRandevular.ClearSelection();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            RandevulariYukle();
        }
    }
}
