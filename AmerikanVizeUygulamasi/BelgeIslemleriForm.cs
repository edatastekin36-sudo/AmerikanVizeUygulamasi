using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace AmerikanVizeUygulamasi
{
    public partial class BelgeIslemleriForm : Form
    {
        Veritabani veritabani = new Veritabani();

        int seciliBelgeId = -1;

        public BelgeIslemleriForm()
        {
            InitializeComponent();

            cboVizeBasvurusu.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboBelgeTuru.DropDownStyle =
                ComboBoxStyle.DropDownList;

            Load += BelgeIslemleriForm_Load;

            btnEkle.Click += btnEkle_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnAra.Click += btnAra_Click;

            dgvBelgeler.CellClick += dgvBelgeler_CellClick;

            cboVizeBasvurusu.SelectedIndexChanged +=
                cboVizeBasvurusu_SelectedIndexChanged;
        }

        // Form acildiginda verileri yukle
        private void BelgeIslemleriForm_Load(
            object sender, EventArgs e)
        {
            BasvurulariYukle();
            BelgeTurleriniYukle();
            BelgeleriYukle();
        }

        // Vize basvurularini ComboBox'a yukle
        private void BasvurulariYukle()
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
                            v.basvuru_kodu || ' - ' ||
                            v.ad || ' ' || v.soyad
                            AS basvuru_bilgisi,
                            v.ad,
                            v.soyad
                        FROM vize_basvurusu v
                        ORDER BY v.vize_basvurusu_id";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        cboVizeBasvurusu.DataSource = tablo;
                        cboVizeBasvurusu.DisplayMember =
                            "basvuru_bilgisi";

                        cboVizeBasvurusu.ValueMember =
                            "vize_basvurusu_id";

                        cboVizeBasvurusu.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Basvurular yuklenemedi: " + hata.Message);
            }
        }

        // Belge turlerini ComboBox'a yukle
        private void BelgeTurleriniYukle()
        {
            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            belge_turu_id,
                            belge_adi
                        FROM belge_turu
                        ORDER BY belge_turu_id";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        cboBelgeTuru.DataSource = tablo;
                        cboBelgeTuru.DisplayMember = "belge_adi";
                        cboBelgeTuru.ValueMember = "belge_turu_id";
                        cboBelgeTuru.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Belge turleri yuklenemedi: " + hata.Message);
            }
        }

        // Basvuru secilince ad ve soyadi otomatik doldur,
        // basvurunun belgelerini fonksiyonla listele
        private void cboVizeBasvurusu_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cboVizeBasvurusu.SelectedItem is DataRowView satir)
            {
                txtAd.Text = satir["ad"].ToString();
                txtSoyad.Text = satir["soyad"].ToString();

                try
                {
                    int basvuruId =
                        Convert.ToInt32(satir["vize_basvurusu_id"]);

                    lblBelgeListesi.Text =
                        veritabani.BasvuruBelgeleriniListele(basvuruId);
                }
                catch (Exception hata)
                {
                    MessageBox.Show(
                        "Belgeler listelenirken hata olustu: " +
                        hata.Message);
                }
            }
            else
            {
                lblBelgeListesi.Text = "";
            }
        }

        // Belgeleri listele
        private void BelgeleriYukle(string arama = "")
        {
            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            bb.basvuru_belgesi_id,
                            bb.vize_basvurusu_id,
                            bb.belge_turu_id,
                            v.basvuru_kodu,
                            bb.ad,
                            bb.soyad,
                            bb.belge_adi,
                            bt.zorunlu_mu
                        FROM basvuru_belgesi bb
                        INNER JOIN vize_basvurusu v
                            ON bb.vize_basvurusu_id =
                               v.vize_basvurusu_id
                        INNER JOIN belge_turu bt
                            ON bb.belge_turu_id =
                               bt.belge_turu_id";

                    if (!string.IsNullOrWhiteSpace(arama))
                    {
                        sorgu += @"
                            WHERE
                                bb.ad ILIKE @arama
                                OR bb.soyad ILIKE @arama
                                OR bb.belge_adi ILIKE @arama
                                OR v.basvuru_kodu ILIKE @arama";
                    }

                    sorgu += " ORDER BY bb.basvuru_belgesi_id";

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

                            dgvBelgeler.DataSource = null;
                            dgvBelgeler.Columns.Clear();
                            dgvBelgeler.AutoGenerateColumns = true;
                            dgvBelgeler.DataSource = tablo;

                            TabloyuDuzenle();
                        }
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Belgeler yuklenirken hata olustu: " +
                    hata.Message);
            }
        }

        // Tablo gorunumunu duzenle
        private void TabloyuDuzenle()
        {
            dgvBelgeler.ReadOnly = true;
            dgvBelgeler.AllowUserToAddRows = false;
            dgvBelgeler.MultiSelect = false;

            dgvBelgeler.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvBelgeler.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvBelgeler.Columns["basvuru_belgesi_id"].Visible =
                false;

            dgvBelgeler.Columns["vize_basvurusu_id"].Visible =
                false;

            dgvBelgeler.Columns["belge_turu_id"].Visible =
                false;

            dgvBelgeler.Columns["basvuru_kodu"].HeaderText =
                "Basvuru Kodu";

            dgvBelgeler.Columns["ad"].HeaderText = "Ad";
            dgvBelgeler.Columns["soyad"].HeaderText = "Soyad";

            dgvBelgeler.Columns["belge_adi"].HeaderText =
                "Belge Turu";

            dgvBelgeler.Columns["zorunlu_mu"].HeaderText =
                "Zorunlu Mu";
        }

        // Alanlari kontrol et
        private bool AlanlariKontrolEt()
        {
            if (cboVizeBasvurusu.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen vize basvurusu seciniz.");
                return false;
            }

            if (cboBelgeTuru.SelectedIndex == -1)
            {
                MessageBox.Show("Lutfen belge turu seciniz.");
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

            return true;
        }

        // Belge ekle
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!AlanlariKontrolEt())
                return;

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        INSERT INTO basvuru_belgesi
                        (
                            vize_basvurusu_id,
                            belge_turu_id,
                            belge_adi,
                            ad,
                            soyad
                        )
                        VALUES
                        (
                            @vize_basvurusu_id,
                            @belge_turu_id,
                            @belge_adi,
                            @ad,
                            @soyad
                        )";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@vize_basvurusu_id",
                            Convert.ToInt32(
                                cboVizeBasvurusu.SelectedValue));

                        komut.Parameters.AddWithValue(
                            "@belge_turu_id",
                            Convert.ToInt32(
                                cboBelgeTuru.SelectedValue));

                        komut.Parameters.AddWithValue(
                            "@belge_adi", cboBelgeTuru.Text);

                        komut.Parameters.AddWithValue(
                            "@ad", txtAd.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@soyad", txtSoyad.Text.Trim());

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Belge basariyla eklendi.");

                FormuTemizle();
                BelgeleriYukle();
            }
            catch (PostgresException hata)
            {
                if (hata.SqlState == "23505")
                {
                    MessageBox.Show(
                        "Bu basvuru icin secilen belge turu zaten kayitli.");
                }
                else
                {
                    MessageBox.Show(
                        "Ekleme hatasi: " + hata.MessageText);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Ekleme hatasi: " + hata.Message);
            }
        }

        // Belge guncelle
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliBelgeId == -1)
            {
                MessageBox.Show(
                    "Lutfen guncellenecek belgeyi seciniz.");
                return;
            }

            if (!AlanlariKontrolEt())
                return;

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        UPDATE basvuru_belgesi
                        SET
                            vize_basvurusu_id = @vize_basvurusu_id,
                            belge_turu_id = @belge_turu_id,
                            belge_adi = @belge_adi,
                            ad = @ad,
                            soyad = @soyad
                        WHERE basvuru_belgesi_id =
                              @basvuru_belgesi_id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@vize_basvurusu_id",
                            Convert.ToInt32(
                                cboVizeBasvurusu.SelectedValue));

                        komut.Parameters.AddWithValue(
                            "@belge_turu_id",
                            Convert.ToInt32(
                                cboBelgeTuru.SelectedValue));

                        komut.Parameters.AddWithValue(
                            "@belge_adi", cboBelgeTuru.Text);

                        komut.Parameters.AddWithValue(
                            "@ad", txtAd.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@soyad", txtSoyad.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@basvuru_belgesi_id", seciliBelgeId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Belge basariyla guncellendi.");

                FormuTemizle();
                BelgeleriYukle();
            }
            catch (PostgresException hata)
            {
                if (hata.SqlState == "23505")
                {
                    MessageBox.Show(
                        "Bu basvuru icin secilen belge turu zaten kayitli.");
                }
                else
                {
                    MessageBox.Show(
                        "Guncelleme hatasi: " + hata.MessageText);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Guncelleme hatasi: " + hata.Message);
            }
        }

        // Tablodan belge sec
        private void dgvBelgeler_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir =
                dgvBelgeler.Rows[e.RowIndex];

            seciliBelgeId = Convert.ToInt32(
                satir.Cells["basvuru_belgesi_id"].Value);

            int basvuruId = Convert.ToInt32(
                satir.Cells["vize_basvurusu_id"].Value);

            int belgeTuruId = Convert.ToInt32(
                satir.Cells["belge_turu_id"].Value);

            cboVizeBasvurusu.SelectedValue = basvuruId;
            cboBelgeTuru.SelectedValue = belgeTuruId;

            txtAd.Text = satir.Cells["ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["soyad"].Value.ToString();
        }

        // Belge sil
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliBelgeId == -1)
            {
                MessageBox.Show(
                    "Lutfen silinecek belgeyi seciniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Secilen belge kaydini silmek istiyor musunuz?",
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
                        DELETE FROM basvuru_belgesi
                        WHERE basvuru_belgesi_id =
                              @basvuru_belgesi_id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@basvuru_belgesi_id", seciliBelgeId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Belge kaydi silindi.");

                FormuTemizle();
                BelgeleriYukle();
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Silme hatasi: " + hata.Message);
            }
        }

        // Arama yap
        private void btnAra_Click(object sender, EventArgs e)
        {
            BelgeleriYukle(txtAra.Text.Trim());
        }

        // Alanlari temizle
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            BelgeleriYukle();
        }

        private void FormuTemizle()
        {
            seciliBelgeId = -1;

            cboVizeBasvurusu.SelectedIndex = -1;
            cboBelgeTuru.SelectedIndex = -1;

            txtAd.Clear();
            txtSoyad.Clear();
            txtAra.Clear();

            lblBelgeListesi.Text = "";

            dgvBelgeler.ClearSelection();
        }
    }
}
