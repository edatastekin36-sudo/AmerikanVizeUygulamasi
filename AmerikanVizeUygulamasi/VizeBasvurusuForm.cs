
using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace AmerikanVizeUygulamasi
{
    public partial class VizeBasvurusuForm : Form
    {
        private Veritabani veritabani = new Veritabani();
        private int seciliVizeBasvurusuId = -1;

        public VizeBasvurusuForm()
        {
            InitializeComponent();

            txtBasvuruKodu.ReadOnly = true;
            cboPasaport.Enabled = false;

            cboBasvuruSahibi.SelectedIndexChanged +=
                cboBasvuruSahibi_SelectedIndexChanged;

            dgvVizeBasvurulari.CellClick +=
                dgvVizeBasvurulari_CellClick;

            btnEkle.Click += btnEkle_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnAra.Click += btnAra_Click;

            BasvuruSahipleriniComboBoxaYukle();
            VizeTurleriniYukle();
            VizeBasvurulariniYukle();
        }

        // Basvuru sahiplerini ComboBox'a yukleme
        private void BasvuruSahipleriniComboBoxaYukle()
        {
            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            basvuru_sahibi_id,
                            ad || ' ' || soyad AS tam_ad
                        FROM BASVURU_SAHIBI
                        ORDER BY basvuru_sahibi_id";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        cboBasvuruSahibi.DataSource = tablo;
                        cboBasvuruSahibi.DisplayMember = "tam_ad";
                        cboBasvuruSahibi.ValueMember =
                            "basvuru_sahibi_id";

                        cboBasvuruSahibi.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Basvuru sahipleri yuklenemedi: " +
                    hata.Message);
            }
        }

        // Secilen kisinin pasaportlarini yukleme
        private void PasaportlariComboBoxaYukle(
            int basvuruSahibiId)
        {
            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT pasaport_id, pasaport_no
                        FROM PASAPORT
                        WHERE basvuru_sahibi_id = @id
                        ORDER BY pasaport_id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@id", basvuruSahibiId);

                        using (NpgsqlDataAdapter adapter =
                            new NpgsqlDataAdapter(komut))
                        {
                            DataTable tablo = new DataTable();
                            adapter.Fill(tablo);

                            cboPasaport.DataSource = null;
                            cboPasaport.DisplayMember = "pasaport_no";
                            cboPasaport.ValueMember = "pasaport_id";
                            cboPasaport.DataSource = tablo;

                            if (tablo.Rows.Count > 0)
                                cboPasaport.SelectedIndex = 0;
                            else
                                cboPasaport.SelectedIndex = -1;
                        }
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Pasaportlar yuklenemedi: " + hata.Message);
            }
        }

        // Basvuru sahibi secildiginde pasaportlarini yukleme
        private void cboBasvuruSahibi_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cboBasvuruSahibi.SelectedValue == null)
                return;

            if (cboBasvuruSahibi.SelectedValue is DataRowView)
                return;

            int basvuruSahibiId = Convert.ToInt32(
                cboBasvuruSahibi.SelectedValue);

            PasaportlariComboBoxaYukle(basvuruSahibiId);
        }

        // Vize turlerini ComboBox'a yukleme
        private void VizeTurleriniYukle()
        {
            cboVizeTuru.Items.Clear();

            cboVizeTuru.Items.Add("B1/B2");
            cboVizeTuru.Items.Add("F1/J1");
            cboVizeTuru.Items.Add("H1B/L1");

            cboVizeTuru.SelectedIndex = -1;
        }

        // DataGridView gorunumunu duzenleme
        private void TabloyuDuzenle()
        {
            if (dgvVizeBasvurulari.Columns.Count == 0)
                return;

            dgvVizeBasvurulari.Columns[
                "vize_basvurusu_id"].Visible = false;

            dgvVizeBasvurulari.Columns[
                "basvuru_sahibi_id"].Visible = false;

            dgvVizeBasvurulari.Columns[
                "pasaport_id"].Visible = false;

            dgvVizeBasvurulari.Columns[
                "basvuru_sahibi"].HeaderText =
                "Basvuru Sahibi";

            dgvVizeBasvurulari.Columns[
                "pasaport_no"].HeaderText = "Pasaport No";

            dgvVizeBasvurulari.Columns[
                "basvuru_kodu"].HeaderText =
                "Basvuru Kodu";

            dgvVizeBasvurulari.Columns[
                "vize_turu"].HeaderText = "Vize Turu";

            dgvVizeBasvurulari.Columns[
                "basvuru_tarihi"].HeaderText =
                "Basvuru Tarihi";

            dgvVizeBasvurulari.ReadOnly = true;
            dgvVizeBasvurulari.AllowUserToAddRows = false;

            dgvVizeBasvurulari.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvVizeBasvurulari.MultiSelect = false;

            dgvVizeBasvurulari.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Vize basvurularini tabloya yukleme
        private void VizeBasvurulariniYukle()
        {
            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            v.vize_basvurusu_id,
                            v.basvuru_sahibi_id,
                            v.pasaport_id,
                            b.ad || ' ' || b.soyad AS basvuru_sahibi,
                            p.pasaport_no,
                            v.ad,
                            v.soyad,
                            v.basvuru_kodu,
                            v.vize_turu,
                            v.basvuru_tarihi
                        FROM VIZE_BASVURUSU v
                        INNER JOIN BASVURU_SAHIBI b
                            ON v.basvuru_sahibi_id =
                               b.basvuru_sahibi_id
                        INNER JOIN PASAPORT p
                            ON v.pasaport_id = p.pasaport_id
                        ORDER BY v.vize_basvurusu_id";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvVizeBasvurulari.DataSource = null;
                        dgvVizeBasvurulari.Columns.Clear();
                        dgvVizeBasvurulari.AutoGenerateColumns = true;
                        dgvVizeBasvurulari.DataSource = tablo;

                        TabloyuDuzenle();
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Vize basvurulari yuklenemedi: " +
                    hata.Message);
            }
        }

        // Tablodaki satira tiklandiginda bilgileri forma aktarma
        private void dgvVizeBasvurulari_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir =
                dgvVizeBasvurulari.Rows[e.RowIndex];

            seciliVizeBasvurusuId = Convert.ToInt32(
                satir.Cells["vize_basvurusu_id"].Value);

            int basvuruSahibiId = Convert.ToInt32(
                satir.Cells["basvuru_sahibi_id"].Value);

            int pasaportId = Convert.ToInt32(
                satir.Cells["pasaport_id"].Value);

            cboBasvuruSahibi.SelectedValue = basvuruSahibiId;

            PasaportlariComboBoxaYukle(basvuruSahibiId);

            cboPasaport.SelectedValue = pasaportId;

            txtAd.Text = satir.Cells["ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["soyad"].Value.ToString();

            txtBasvuruKodu.Text =
                satir.Cells["basvuru_kodu"].Value.ToString();

            cboVizeTuru.SelectedItem =
                satir.Cells["vize_turu"].Value.ToString();

            DateOnly tarih = (DateOnly)satir.Cells["basvuru_tarihi"].Value;
            dtpBasvuruTarihi.Value = tarih.ToDateTime(TimeOnly.MinValue);
        }

        // Form alanlarini temizleme
        private void FormuTemizle()
        {
            seciliVizeBasvurusuId = -1;

            cboBasvuruSahibi.SelectedIndex = -1;
            cboPasaport.DataSource = null;
            cboVizeTuru.SelectedIndex = -1;

            txtAd.Clear();
            txtSoyad.Clear();
            txtBasvuruKodu.Clear();
            txtAra.Clear();

            dtpBasvuruTarihi.Value = DateTime.Today;

            dgvVizeBasvurulari.ClearSelection();
        }

        // Temizle butonu
        private void btnTemizle_Click(
            object sender, EventArgs e)
        {
            FormuTemizle();
            VizeBasvurulariniYukle();
        }

        // Pasaport varsa ID'sini bulur, yoksa yeni pasaport olusturur
        private int PasaportIdBulVeyaOlustur(
            NpgsqlConnection baglanti,
            int basvuruSahibiId)
        {
            string aramaSorgusu = @"
                SELECT pasaport_id
                FROM PASAPORT
                WHERE basvuru_sahibi_id = @id
                ORDER BY pasaport_id
                LIMIT 1";

            using (NpgsqlCommand aramaKomutu =
                new NpgsqlCommand(aramaSorgusu, baglanti))
            {
                aramaKomutu.Parameters.AddWithValue(
                    "@id", basvuruSahibiId);

                object mevcutPasaport =
                    aramaKomutu.ExecuteScalar();

                if (mevcutPasaport != null &&
                    mevcutPasaport != DBNull.Value)
                {
                    return Convert.ToInt32(mevcutPasaport);
                }
            }

            string eklemeSorgusu = @"
                INSERT INTO PASAPORT
                (
                    basvuru_sahibi_id,
                    ad,
                    soyad,
                    verildigi_ulke,
                    verilis_tarihi
                )
                SELECT
                    basvuru_sahibi_id,
                    ad,
                    soyad,
                    'Turkiye',
                    CURRENT_DATE
                FROM BASVURU_SAHIBI
                WHERE basvuru_sahibi_id = @id
                RETURNING pasaport_id";

            using (NpgsqlCommand eklemeKomutu =
                new NpgsqlCommand(eklemeSorgusu, baglanti))
            {
                eklemeKomutu.Parameters.AddWithValue(
                    "@id", basvuruSahibiId);

                object yeniPasaport =
                    eklemeKomutu.ExecuteScalar();

                if (yeniPasaport == null ||
                    yeniPasaport == DBNull.Value)
                {
                    throw new Exception(
                        "Pasaport kaydi olusturulamadi.");
                }

                return Convert.ToInt32(yeniPasaport);
            }
        }

        // Yeni vize basvurusu ekleme
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (cboBasvuruSahibi.SelectedIndex == -1 ||
                cboVizeTuru.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show(
                    "Lutfen tum alanlari doldurunuz.");
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    int basvuruSahibiId = Convert.ToInt32(
                        cboBasvuruSahibi.SelectedValue);

                    int pasaportId =
                        PasaportIdBulVeyaOlustur(
                            baglanti,
                            basvuruSahibiId);

                    string sorgu = @"
                        INSERT INTO VIZE_BASVURUSU
                        (
                            basvuru_sahibi_id,
                            pasaport_id,
                            ad,
                            soyad,
                            vize_turu,
                            basvuru_tarihi
                        )
                        VALUES
                        (
                            @basvuru_sahibi_id,
                            @pasaport_id,
                            @ad,
                            @soyad,
                            @vize_turu,
                            @basvuru_tarihi
                        )";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@basvuru_sahibi_id",
                            basvuruSahibiId);

                        komut.Parameters.AddWithValue(
                            "@pasaport_id",
                            pasaportId);

                        komut.Parameters.AddWithValue(
                            "@ad", txtAd.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@soyad", txtSoyad.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@vize_turu",
                            cboVizeTuru.SelectedItem.ToString());

                        komut.Parameters.AddWithValue(
                            "@basvuru_tarihi",
                            dtpBasvuruTarihi.Value.Date);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Vize basvurusu basariyla eklendi!");

                VizeBasvurulariniYukle();
                FormuTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Ekleme hatasi: " + hata.Message);
            }
        }

        // Vize basvurusunu guncelleme
        private void btnGuncelle_Click(
            object sender, EventArgs e)
        {
            if (seciliVizeBasvurusuId == -1)
            {
                MessageBox.Show(
                    "Lutfen guncellemek istediginiz basvuruyu tablodan seciniz.");
                return;
            }

            if (cboBasvuruSahibi.SelectedIndex == -1 ||
                cboVizeTuru.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show(
                    "Lutfen tum alanlari doldurunuz.");
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    int basvuruSahibiId = Convert.ToInt32(
                        cboBasvuruSahibi.SelectedValue);

                    int pasaportId =
                        PasaportIdBulVeyaOlustur(
                            baglanti,
                            basvuruSahibiId);

                    string sorgu = @"
                        UPDATE VIZE_BASVURUSU
                        SET
                            basvuru_sahibi_id = @basvuru_sahibi_id,
                            pasaport_id = @pasaport_id,
                            ad = @ad,
                            soyad = @soyad,
                            vize_turu = @vize_turu,
                            basvuru_tarihi = @basvuru_tarihi
                        WHERE vize_basvurusu_id = @id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@basvuru_sahibi_id",
                            basvuruSahibiId);

                        komut.Parameters.AddWithValue(
                            "@pasaport_id",
                            pasaportId);

                        komut.Parameters.AddWithValue(
                            "@ad", txtAd.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@soyad", txtSoyad.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@vize_turu",
                            cboVizeTuru.SelectedItem.ToString());

                        komut.Parameters.AddWithValue(
                            "@basvuru_tarihi",
                            dtpBasvuruTarihi.Value.Date);

                        komut.Parameters.AddWithValue(
                            "@id", seciliVizeBasvurusuId);

                        int etkilenenSatir =
                            komut.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            MessageBox.Show(
                                "Vize basvurusu basariyla guncellendi!");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Guncellenecek basvuru bulunamadi.");
                        }
                    }
                }

                VizeBasvurulariniYukle();
                FormuTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Guncelleme hatasi: " + hata.Message);
            }
        }

        // Vize basvurusunu silme
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliVizeBasvurusuId == -1)
            {
                MessageBox.Show(
                    "Lutfen silmek istediginiz basvuruyu tablodan seciniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Secilen vize basvurusunu silmek istediginize emin misiniz?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        DELETE FROM VIZE_BASVURUSU
                        WHERE vize_basvurusu_id = @id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@id", seciliVizeBasvurusuId);

                        int etkilenenSatir =
                            komut.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            MessageBox.Show(
                                "Vize basvurusu basariyla silindi!");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Silinecek basvuru bulunamadi.");
                        }
                    }
                }

                VizeBasvurulariniYukle();
                FormuTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Silme hatasi: " + hata.Message);
            }
        }

        // Vize basvurularinda arama yapma
        private void btnAra_Click(object sender, EventArgs e)
        {
            string aranan = txtAra.Text.Trim();

            if (string.IsNullOrWhiteSpace(aranan))
            {
                MessageBox.Show(
                    "Lutfen arama yapmak icin bir deger giriniz.");

                VizeBasvurulariniYukle();
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            v.vize_basvurusu_id,
                            v.basvuru_sahibi_id,
                            v.pasaport_id,
                            b.ad || ' ' || b.soyad AS basvuru_sahibi,
                            p.pasaport_no,
                            v.ad,
                            v.soyad,
                            v.basvuru_kodu,
                            v.vize_turu,
                            v.basvuru_tarihi
                        FROM VIZE_BASVURUSU v
                        INNER JOIN BASVURU_SAHIBI b
                            ON v.basvuru_sahibi_id =
                               b.basvuru_sahibi_id
                        INNER JOIN PASAPORT p
                            ON v.pasaport_id = p.pasaport_id
                        WHERE
                            b.ad ILIKE @aranan
                            OR b.soyad ILIKE @aranan
                            OR v.ad ILIKE @aranan
                            OR v.soyad ILIKE @aranan
                            OR v.basvuru_kodu ILIKE @aranan
                            OR p.pasaport_no ILIKE @aranan
                            OR v.vize_turu ILIKE @aranan
                        ORDER BY v.vize_basvurusu_id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@aranan",
                            "%" + aranan + "%");

                        using (NpgsqlDataAdapter adapter =
                            new NpgsqlDataAdapter(komut))
                        {
                            DataTable tablo = new DataTable();
                            adapter.Fill(tablo);

                            dgvVizeBasvurulari.DataSource = null;
                            dgvVizeBasvurulari.Columns.Clear();
                            dgvVizeBasvurulari.AutoGenerateColumns = true;
                            dgvVizeBasvurulari.DataSource = tablo;

                            TabloyuDuzenle();
                        }
                    }
                }

                if (dgvVizeBasvurulari.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Aranan kayit bulunamadi.");
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Arama hatasi: " + hata.Message);
            }
        }
    }
}
