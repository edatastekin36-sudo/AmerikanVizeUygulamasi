using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;
using NpgsqlTypes;

namespace AmerikanVizeUygulamasi
{
    public partial class VizeKarariForm : Form
    {
        private Veritabani veritabani = new Veritabani();
        private int seciliKararId = -1;

        public VizeKarariForm()
        {
            InitializeComponent();


            cboKararDurumu.Items.Clear();
            cboKararDurumu.Items.Add("Onay");
            cboKararDurumu.Items.Add("Ret");
            cboKararDurumu.DropDownStyle = ComboBoxStyle.DropDownList;

            cboRedKodu.Items.Clear();
            cboRedKodu.Items.Add("214(b)");
            cboRedKodu.DropDownStyle = ComboBoxStyle.DropDown;

            cboRedKodu.Enabled = false;

            btnEkle.Click += btnEkle_Click;
            btnGuncelle.Click += btnGuncelle_Click;
            btnSil.Click += btnSil_Click;
            btnTemizle.Click += btnTemizle_Click;
            btnAra.Click += btnAra_Click;

            cboVizeBasvurusu.SelectedIndexChanged +=
                cboVizeBasvurusu_SelectedIndexChanged;

            cboKararDurumu.SelectedIndexChanged +=
                cboKararDurumu_SelectedIndexChanged;

            dgvVizeKararlari.CellClick +=
                dgvVizeKararlari_CellClick;

            this.Load += VizeKarariForm_Load;
        }

        private void VizeKarariForm_Load(object sender, EventArgs e)
        {
            BasvurulariGetir();
            KararlariGetir();

            dgvVizeKararlari.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvVizeKararlari.MultiSelect = false;
            dgvVizeKararlari.ReadOnly = true;
            dgvVizeKararlari.AllowUserToAddRows = false;
        }

        // Basvurulari ComboBox'a yukler
        private void BasvurulariGetir()
        {
            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT vize_basvurusu_id,
                               basvuru_kodu,
                               ad,
                               soyad,
                               basvuru_kodu || ' - ' || ad || ' ' || soyad AS gorunum
                        FROM vize_basvurusu
                        ORDER BY vize_basvurusu_id";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        cboVizeBasvurusu.DataSource = tablo;
                        cboVizeBasvurusu.DisplayMember = "gorunum";
                        cboVizeBasvurusu.ValueMember =
                            "vize_basvurusu_id";
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Basvurular yuklenemedi: " +
                    hata.Message);
            }
        }

        // Secilen basvurunun bilgilerini, mulakatlarini ve kararini getirir
        private void cboVizeBasvurusu_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            int? basvuruId = SeciliDeger(cboVizeBasvurusu);

            if (basvuruId == null)
            {
                lblKararSonucu.Text = "";
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT ad, soyad
                        FROM vize_basvurusu
                        WHERE vize_basvurusu_id = @id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@id", basvuruId.Value);

                        using (NpgsqlDataReader okuyucu =
                            komut.ExecuteReader())
                        {
                            if (okuyucu.Read())
                            {
                                txtAd.Text =
                                    okuyucu["ad"].ToString();

                                txtSoyad.Text =
                                    okuyucu["soyad"].ToString();
                            }
                        }
                    }
                }

                MulakatlariGetir(basvuruId.Value);

                lblKararSonucu.Text =
                    veritabani.VizeKarariSorgula(basvuruId.Value);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Basvuru bilgileri alinamadi: " +
                    hata.Message);
            }
        }

        // Secilen basvuruya ait mulakatlari getirir
        private void MulakatlariGetir(int basvuruId)
        {
            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT m.mulakat_id,
                               'Mulakat #' || m.mulakat_id::text ||
                               ' - ' ||
                               TO_CHAR(m.mulakat_tarihi, 'DD.MM.YYYY')
                               AS gorunum
                        FROM mulakat_kaydi m
                        INNER JOIN randevu r
                        ON m.randevu_id = r.randevu_id
                        WHERE r.vize_basvurusu_id = @id
                        ORDER BY m.mulakat_tarihi";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@id", basvuruId);

                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        cboMulakat.DataSource = null;
                        cboMulakat.DataSource = tablo;
                        cboMulakat.DisplayMember = "gorunum";
                        cboMulakat.ValueMember = "mulakat_id";
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Mulakatlar yuklenemedi: " +
                    hata.Message);
            }
        }

        // Karar durumuna gore red kodu alanini acar veya kapatir
        private void cboKararDurumu_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (cboKararDurumu.Text == "Ret")
            {
                cboRedKodu.Enabled = true;
            }
            else
            {
                cboRedKodu.Enabled = false;
                cboRedKodu.Text = "";
            }
        }

        // Veritabanindaki karar kayitlarini listeler
        private void KararlariGetir(string arama = "")
        {
            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            vk.karar_id,
                            vk.vize_basvurusu_id,
                            vk.mulakat_id,
                            vb.basvuru_kodu,
                            vk.ad,
                            vk.soyad,
                            vk.karar_durumu,
                            vk.karar_tarihi,
                            vk.red_kodu,
                            mk.mulakat_tarihi
                        FROM vize_karari vk
                        INNER JOIN vize_basvurusu vb
                        ON vk.vize_basvurusu_id =
                           vb.vize_basvurusu_id
                        INNER JOIN mulakat_kaydi mk
                        ON vk.mulakat_id = mk.mulakat_id
                        WHERE
                            vk.ad ILIKE @arama
                            OR vk.soyad ILIKE @arama
                            OR vb.basvuru_kodu ILIKE @arama
                            OR vk.karar_durumu ILIKE @arama
                            OR COALESCE(vk.red_kodu, '') ILIKE @arama
                        ORDER BY vk.karar_id";

                    using (NpgsqlDataAdapter adapter =
                        new NpgsqlDataAdapter(sorgu, baglanti))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@arama", "%" + arama + "%");

                        DataTable tablo = new DataTable();
                        adapter.Fill(tablo);

                        dgvVizeKararlari.DataSource = tablo;

                        if (dgvVizeKararlari.Columns.Contains("karar_id"))
                            dgvVizeKararlari.Columns["karar_id"].Visible = false;

                        if (dgvVizeKararlari.Columns.Contains(
                            "vize_basvurusu_id"))
                            dgvVizeKararlari.Columns[
                                "vize_basvurusu_id"].Visible = false;

                        if (dgvVizeKararlari.Columns.Contains("mulakat_id"))
                            dgvVizeKararlari.Columns[
                                "mulakat_id"].Visible = false;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kararlar listelenemedi: " +
                    hata.Message);
            }
        }

        // Yeni karar ekler
        private void btnEkle_Click(object sender, EventArgs e)
        {
            int? basvuruId = SeciliDeger(cboVizeBasvurusu);
            int? mulakatId = SeciliDeger(cboMulakat);

            if (basvuruId == null || mulakatId == null ||
                cboKararDurumu.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Basvuru, mulakat ve karar durumunu seciniz.");
                return;
            }

            string redKodu = null;

            if (cboKararDurumu.Text == "Ret")
            {
                redKodu = cboRedKodu.Text.Trim();

                if (redKodu == "")
                    redKodu = null;
            }

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        INSERT INTO vize_karari
                        (vize_basvurusu_id, mulakat_id, ad, soyad,
                         karar_durumu, karar_tarihi, red_kodu)
                        VALUES
                        (@basvuru, @mulakat, @ad, @soyad,
                         @durum, @tarih, @red)";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@basvuru", basvuruId.Value);

                        komut.Parameters.AddWithValue(
                            "@mulakat", mulakatId.Value);

                        komut.Parameters.AddWithValue(
                            "@ad", txtAd.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@soyad", txtSoyad.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@durum", cboKararDurumu.Text);

                        komut.Parameters.Add(
                            "@tarih", NpgsqlDbType.Date).Value =
                            dtpKararTarihi.Value.Date;

                        komut.Parameters.AddWithValue(
                            "@red", (object)redKodu ?? DBNull.Value);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Vize karari eklendi.");
                KararlariGetir();
                AlanlariTemizle();
            }
            catch (PostgresException hata)
            {
                if (hata.SqlState == "23505")
                {
                    MessageBox.Show(
                        "Bu basvuruya veya mulakata ait bir karar zaten mevcut.");
                }
                else
                {
                    MessageBox.Show("Ekleme hatasi: " + hata.Message);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ekleme hatasi: " + hata.Message);
            }
        }

        // Secilen karari gunceller
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            int? basvuruId = SeciliDeger(cboVizeBasvurusu);
            int? mulakatId = SeciliDeger(cboMulakat);

            if (seciliKararId == -1)
            {
                MessageBox.Show("Guncellenecek karari tablodan seciniz.");
                return;
            }

            if (basvuruId == null || mulakatId == null ||
                cboKararDurumu.SelectedIndex == -1)
            {
                MessageBox.Show("Gerekli alanlari doldurunuz.");
                return;
            }

            string redKodu = null;

            if (cboKararDurumu.Text == "Ret")
            {
                redKodu = cboRedKodu.Text.Trim();

                if (redKodu == "")
                    redKodu = null;
            }

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        UPDATE vize_karari
                        SET
                            vize_basvurusu_id = @basvuru,
                            mulakat_id = @mulakat,
                            ad = @ad,
                            soyad = @soyad,
                            karar_durumu = @durum,
                            karar_tarihi = @tarih,
                            red_kodu = @red
                        WHERE karar_id = @id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@basvuru", basvuruId.Value);

                        komut.Parameters.AddWithValue(
                            "@mulakat", mulakatId.Value);

                        komut.Parameters.AddWithValue(
                            "@ad", txtAd.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@soyad", txtSoyad.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@durum", cboKararDurumu.Text);

                        komut.Parameters.Add(
                            "@tarih", NpgsqlDbType.Date).Value =
                            dtpKararTarihi.Value.Date;

                        komut.Parameters.AddWithValue(
                            "@red", (object)redKodu ?? DBNull.Value);

                        komut.Parameters.AddWithValue(
                            "@id", seciliKararId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Vize karari guncellendi.");
                KararlariGetir();
                AlanlariTemizle();
            }
            catch (PostgresException hata)
            {
                if (hata.SqlState == "23505")
                {
                    MessageBox.Show(
                        "Bu basvuruya veya mulakata ait baska bir karar mevcut.");
                }
                else
                {
                    MessageBox.Show("Guncelleme hatasi: " + hata.Message);
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Guncelleme hatasi: " + hata.Message);
            }
        }

        // Secilen karari siler
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliKararId == -1)
            {
                MessageBox.Show("Silinecek karari tablodan seciniz.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Secilen karari silmek istiyor musunuz?",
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
                        DELETE FROM vize_karari
                        WHERE karar_id = @id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@id", seciliKararId);

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Vize karari silindi.");
                KararlariGetir();
                AlanlariTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Silme hatasi: " + hata.Message);
            }
        }

        // Arama yapar
        private void btnAra_Click(object sender, EventArgs e)
        {
            KararlariGetir(txtAra.Text.Trim());
        }

        // Form alanlarini temizler
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
            KararlariGetir();
        }

        private void AlanlariTemizle()
        {
            seciliKararId = -1;

            cboVizeBasvurusu.SelectedIndex = -1;
            cboMulakat.DataSource = null;

            txtAd.Clear();
            txtSoyad.Clear();

            cboKararDurumu.SelectedIndex = -1;

            cboRedKodu.Text = "";
            cboRedKodu.Enabled = false;

            dtpKararTarihi.Value = DateTime.Today;
            txtAra.Clear();

            lblKararSonucu.Text = "";

            dgvVizeKararlari.ClearSelection();
        }

        // Tablodan secilen kaydin bilgilerini alanlara aktarir
        private void dgvVizeKararlari_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir =
                dgvVizeKararlari.Rows[e.RowIndex];

            seciliKararId =
                Convert.ToInt32(satir.Cells["karar_id"].Value);

            int basvuruId =
                Convert.ToInt32(
                    satir.Cells["vize_basvurusu_id"].Value);

            int mulakatId =
                Convert.ToInt32(
                    satir.Cells["mulakat_id"].Value);

            cboVizeBasvurusu.SelectedValue = basvuruId;

            txtAd.Text = satir.Cells["ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["soyad"].Value.ToString();

            cboMulakat.SelectedValue = mulakatId;

            cboKararDurumu.SelectedItem =
                satir.Cells["karar_durumu"].Value.ToString();

            object tarihDegeri = satir.Cells["karar_tarihi"].Value;

            if (tarihDegeri is DateOnly tarih)
            {
                dtpKararTarihi.Value = tarih.ToDateTime(TimeOnly.MinValue);
            }
            else
            {
                dtpKararTarihi.Value = Convert.ToDateTime(tarihDegeri);
            }

            object redDegeri = satir.Cells["red_kodu"].Value;

            if (redDegeri == DBNull.Value)
                cboRedKodu.Text = "";
            else
                cboRedKodu.Text = redDegeri.ToString();

            cboRedKodu.Enabled =
                cboKararDurumu.Text == "Ret";
        }

        // ComboBox secili degerini guvenli sekilde alir
        private int? SeciliDeger(ComboBox combo)
        {
            if (combo.SelectedValue == null)
                return null;

            if (combo.SelectedValue is DataRowView)
                return null;

            int sonuc;

            if (int.TryParse(
                combo.SelectedValue.ToString(), out sonuc))
            {
                return sonuc;
            }

            return null;
        }
    }
}
