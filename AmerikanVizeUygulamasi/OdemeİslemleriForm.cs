using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Npgsql;
using NpgsqlTypes;

namespace AmerikanVizeUygulamasi
{
    public partial class OdemeİslemleriForm : Form
    {
        private Veritabani veritabani = new Veritabani();

        public OdemeİslemleriForm()
        {
            InitializeComponent();

            // ComboBox ayarlari
            cboVizeBasvurusu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTarife.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOdemeYontemi.DropDownStyle = ComboBoxStyle.DropDownList;

            cboOdemeYontemi.Items.Clear();
            cboOdemeYontemi.Items.Add("Kredi Karti");
            cboOdemeYontemi.Items.Add("Banka Havalesi");

            // Click olaylarini garantiye al
            btnEkle.Click -= btnEkle_Click;
            btnEkle.Click += btnEkle_Click;

            btnSil.Click -= btnSil_Click;
            btnSil.Click += btnSil_Click;

            btnGuncelle.Click -= btnGuncelle_Click;
            btnGuncelle.Click += btnGuncelle_Click;

            btnTemizle.Click -= btnTemizle_Click;
            btnTemizle.Click += btnTemizle_Click;

            btnAra.Click -= btnAra_Click;
            btnAra.Click += btnAra_Click;

            // Diger olaylar
            cboVizeBasvurusu.SelectedIndexChanged -= cboVizeBasvurusu_SelectedIndexChanged;
            cboVizeBasvurusu.SelectedIndexChanged += cboVizeBasvurusu_SelectedIndexChanged;

            dgvOdemeler.CellClick -= dgvOdemeler_CellClick;
            dgvOdemeler.CellClick += dgvOdemeler_CellClick;

            BasvurulariGetir();
            OdemeleriGetir();
        }

        private int SeciliDeger(ComboBox combo)
        {
            if (combo.SelectedValue == null ||
                combo.SelectedValue is DataRowView)
            {
                return -1;
            }

            return Convert.ToInt32(combo.SelectedValue);
        }

        // Basvurulari ComboBox'a yukler
        private void BasvurulariGetir()
        {
            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            vize_basvurusu_id,
                            basvuru_kodu || ' - ' || ad || ' ' || soyad AS basvuru_bilgisi,
                            ad,
                            soyad,
                            vize_turu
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
                MessageBox.Show("Basvurular yuklenemedi: " + hata.Message);
            }
        }

        // Basvuru secildiginde ad, soyad, tarife ve harc tutarini getirir
        private void cboVizeBasvurusu_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cboVizeBasvurusu.SelectedItem is DataRowView satir)
            {
                txtAd.Text = satir["ad"].ToString();
                txtSoyad.Text = satir["soyad"].ToString();

                string vizeTuru = satir["vize_turu"].ToString();

                TarifeleriGetir(vizeTuru);

                try
                {
                    decimal? harc = veritabani.HarcBul(vizeTuru);
                    lblHarcTutari.Text = harc.HasValue
                        ? "Harc tutari: " + harc.Value + " USD"
                        : "Harc tarifesi bulunamadi.";
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Harc tutari alinirken hata olustu: " + hata.Message);
                }
            }
            else
            {
                lblHarcTutari.Text = "";
            }
        }

        // Vize turune uygun harc tarifelerini getirir
        private void TarifeleriGetir(string vizeTuru)
        {
            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            tarife_id,
                            vize_turu || ' - ' ||
                            harc_tutari_usd || ' USD' AS tarife_bilgisi
                        FROM VIZE_HARC_TARIFESI
                        WHERE vize_turu = @vizeTuru
                        ORDER BY tarife_id";

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@vizeTuru", vizeTuru);

                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        cboTarife.DataSource = tablo;
                        cboTarife.DisplayMember = "tarife_bilgisi";
                        cboTarife.ValueMember = "tarife_id";
                        cboTarife.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Harc tarifeleri yuklenemedi: " + hata.Message);
            }
        }

        // Odeme tarihini guvenli sekilde DateTime'a cevirir
        private DateTime TarihiCevir(object deger)
        {
            if (deger == null || deger == DBNull.Value)
            {
                throw new Exception("Odeme tarihi bos olamaz.");
            }

            DateTime sonuc;

            if (deger is DateOnly tarih)
            {
                sonuc = tarih.ToDateTime(TimeOnly.MinValue);
            }
            else if (deger is DateTime tarihSaat)
            {
                sonuc = tarihSaat;
            }
            else
            {
                string metin = deger.ToString();

                if (!DateTime.TryParse(
                    metin,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out sonuc))
                {
                    throw new Exception("Odeme tarihi okunamadi: " + metin);
                }
            }

            if (sonuc < dtpOdemeTarihi.MinDate ||
                sonuc > dtpOdemeTarihi.MaxDate)
            {
                throw new Exception("Odeme tarihi DateTimePicker araliginin disinda.");
            }

            return sonuc.Date;
        }

        // DataGridView sutunlarini ayarlar
        private void TabloyuAyarla()
        {
            if (dgvOdemeler.Columns.Count == 0)
                return;

            dgvOdemeler.Columns["dekont_id"].Visible = false;
            dgvOdemeler.Columns["vize_basvurusu_id"].Visible = false;
            dgvOdemeler.Columns["tarife_id"].Visible = false;

            dgvOdemeler.Columns["basvuru_kodu"].HeaderText = "Basvuru Kodu";
            dgvOdemeler.Columns["ad"].HeaderText = "Ad";
            dgvOdemeler.Columns["soyad"].HeaderText = "Soyad";
            dgvOdemeler.Columns["vize_turu"].HeaderText = "Vize Turu";
            dgvOdemeler.Columns["harc_tutari_usd"].HeaderText = "Harc Tutari (USD)";
            dgvOdemeler.Columns["odeme_tarihi"].HeaderText = "Odeme Tarihi";
            dgvOdemeler.Columns["odeme_yontemi"].HeaderText = "Odeme Yontemi";
        }

        // Tum odemeleri listeler
        private void OdemeleriGetir()
        {
            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            o.dekont_id,
                            o.vize_basvurusu_id,
                            o.tarife_id,
                            v.basvuru_kodu,
                            o.ad,
                            o.soyad,
                            t.vize_turu,
                            t.harc_tutari_usd,
                            o.odeme_tarihi,
                            o.odeme_yontemi
                        FROM ODEME_DEKONTU o
                        INNER JOIN VIZE_BASVURUSU v
                            ON o.vize_basvurusu_id = v.vize_basvurusu_id
                        INNER JOIN VIZE_HARC_TARIFESI t
                            ON o.tarife_id = t.tarife_id
                        ORDER BY o.dekont_id";

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvOdemeler.DataSource = tablo;
                        TabloyuAyarla();
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Odemeler listelenemedi: " + hata.Message);
            }
        }

        // Odeme ekleme
        private void btnEkle_Click(object sender, EventArgs e)
        {
            int basvuruId = SeciliDeger(cboVizeBasvurusu);
            int tarifeId = SeciliDeger(cboTarife);

            if (basvuruId == -1 || tarifeId == -1 ||
                string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                cboOdemeYontemi.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen tum alanlari doldurun.");
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        INSERT INTO ODEME_DEKONTU
                        (vize_basvurusu_id, ad, soyad, tarife_id,
                         odeme_tarihi, odeme_yontemi)
                        VALUES
                        (@basvuruId, @ad, @soyad, @tarifeId,
                         @odemeTarihi, @odemeYontemi)";

                    using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@basvuruId", basvuruId);
                        komut.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                        komut.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                        komut.Parameters.AddWithValue("@tarifeId", tarifeId);

                        komut.Parameters.Add("@odemeTarihi", NpgsqlDbType.Date)
                            .Value = dtpOdemeTarihi.Value.Date;

                        komut.Parameters.AddWithValue(
                            "@odemeYontemi",
                            cboOdemeYontemi.SelectedItem.ToString());

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Odeme kaydi basariyla eklendi.");

                OdemeleriGetir();
                AlanlariTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Odeme eklenemedi: " + hata.Message);
            }
        }

        // Odeme guncelleme
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvOdemeler.CurrentRow == null ||
                dgvOdemeler.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lutfen guncellenecek odemeyi secin.");
                return;
            }

            int dekontId = Convert.ToInt32(
                dgvOdemeler.CurrentRow.Cells["dekont_id"].Value);

            int basvuruId = SeciliDeger(cboVizeBasvurusu);
            int tarifeId = SeciliDeger(cboTarife);

            if (basvuruId == -1 || tarifeId == -1 ||
                string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                cboOdemeYontemi.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen tum alanlari doldurun.");
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        UPDATE ODEME_DEKONTU
                        SET
                            vize_basvurusu_id = @basvuruId,
                            ad = @ad,
                            soyad = @soyad,
                            tarife_id = @tarifeId,
                            odeme_tarihi = @odemeTarihi,
                            odeme_yontemi = @odemeYontemi
                        WHERE dekont_id = @dekontId";

                    using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@basvuruId", basvuruId);
                        komut.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                        komut.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                        komut.Parameters.AddWithValue("@tarifeId", tarifeId);

                        komut.Parameters.Add("@odemeTarihi", NpgsqlDbType.Date)
                            .Value = dtpOdemeTarihi.Value.Date;

                        komut.Parameters.AddWithValue(
                            "@odemeYontemi",
                            cboOdemeYontemi.SelectedItem.ToString());

                        komut.Parameters.AddWithValue("@dekontId", dekontId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Odeme kaydi guncellendi.");

                OdemeleriGetir();
                AlanlariTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Guncelleme hatasi: " + hata.Message);
            }
        }

        // Odeme silme
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvOdemeler.CurrentRow == null ||
                dgvOdemeler.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Lutfen silinecek odemeyi secin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Secili odeme kaydini silmek istiyor musunuz?",
                "Odeme Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
                return;

            int dekontId = Convert.ToInt32(
                dgvOdemeler.CurrentRow.Cells["dekont_id"].Value);

            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        DELETE FROM ODEME_DEKONTU
                        WHERE dekont_id = @dekontId";

                    using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@dekontId", dekontId);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Odeme kaydi silindi.");

                OdemeleriGetir();
                AlanlariTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Silme hatasi: " + hata.Message);
            }
        }

        // Odeme arama
        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            o.dekont_id,
                            o.vize_basvurusu_id,
                            o.tarife_id,
                            v.basvuru_kodu,
                            o.ad,
                            o.soyad,
                            t.vize_turu,
                            t.harc_tutari_usd,
                            o.odeme_tarihi,
                            o.odeme_yontemi
                        FROM ODEME_DEKONTU o
                        INNER JOIN VIZE_BASVURUSU v
                            ON o.vize_basvurusu_id = v.vize_basvurusu_id
                        INNER JOIN VIZE_HARC_TARIFESI t
                            ON o.tarife_id = t.tarife_id
                        WHERE
                            o.ad ILIKE @arama OR
                            o.soyad ILIKE @arama OR
                            v.basvuru_kodu ILIKE @arama OR
                            t.vize_turu ILIKE @arama OR
                            o.odeme_yontemi ILIKE @arama
                        ORDER BY o.dekont_id";

                    using (NpgsqlDataAdapter adapter =
                           new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@arama", "%" + txtAra.Text.Trim() + "%");

                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvOdemeler.DataSource = tablo;
                        TabloyuAyarla();
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Arama hatasi: " + hata.Message);
            }
        }

        // Secilen odeme bilgilerini alanlara getirir
        private void dgvOdemeler_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvOdemeler.Rows[e.RowIndex];

            if (satir.IsNewRow)
                return;

            try
            {
                int basvuruId = Convert.ToInt32(
                    satir.Cells["vize_basvurusu_id"].Value);

                int tarifeId = Convert.ToInt32(
                    satir.Cells["tarife_id"].Value);

                // Basvuru secilince tarifeler yeniden yuklenir
                cboVizeBasvurusu.SelectedValue = basvuruId;

                // Tarifeler yuklendikten sonra tarife secilir
                cboTarife.SelectedValue = tarifeId;

                txtAd.Text = satir.Cells["ad"].Value.ToString();
                txtSoyad.Text = satir.Cells["soyad"].Value.ToString();

                object tarihDegeri = satir.Cells["odeme_tarihi"].Value;

                dtpOdemeTarihi.Value = TarihiCevir(tarihDegeri);

                cboOdemeYontemi.SelectedItem =
                    satir.Cells["odeme_yontemi"].Value.ToString();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Odeme bilgileri secilemedi: " + hata.Message);
            }
        }

        // Alanlari temizler
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
        }

        private void AlanlariTemizle()
        {
            cboVizeBasvurusu.SelectedIndex = -1;
            cboTarife.DataSource = null;

            txtAd.Clear();
            txtSoyad.Clear();
            txtAra.Clear();

            cboOdemeYontemi.SelectedIndex = -1;
            dtpOdemeTarihi.Value = DateTime.Today;

            dgvOdemeler.ClearSelection();
            dgvOdemeler.CurrentCell = null;
        }
    }
}
