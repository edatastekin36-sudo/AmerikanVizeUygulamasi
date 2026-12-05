using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace AmerikanVizeUygulamasi
{
    public partial class BasvuruSahibiForm : Form
    {
        private Veritabani veritabani = new Veritabani();
        private int seciliBasvuruSahibiId = -1;

        public BasvuruSahibiForm()
        {
            InitializeComponent();
            btnAra.Click += btnAra_Click;
            dgvBasvuruSahipleri.CellClick += dgvBasvuruSahipleri_CellClick;
            btnTemizle.Click += btnTemizle_Click;
            BasvuruSahipleriniYukle();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string eksikAlanlar = "";

            if (string.IsNullOrWhiteSpace(txtAd.Text))
                eksikAlanlar += "Ad\n";

            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
                eksikAlanlar += "Soyad\n";

            if (string.IsNullOrWhiteSpace(txtTcKimlikNo.Text))
                eksikAlanlar += "TC Kimlik No\n";

            if (string.IsNullOrWhiteSpace(txtEposta.Text))
                eksikAlanlar += "E-posta\n";

            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
                eksikAlanlar += "Telefon\n";

            if (string.IsNullOrWhiteSpace(txtAdres.Text))
                eksikAlanlar += "Adres\n";

            if (eksikAlanlar != "")
            {
                MessageBox.Show(
                    "Lutfen asagidaki alanlari doldurun:\n" + eksikAlanlar
                );
                return;
            }

            if (txtTcKimlikNo.Text.Trim().Length != 11)
            {
                MessageBox.Show(
                    "TC kimlik numarasi 11 karakter olmalidir."
                );
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        INSERT INTO basvuru_sahibi
                        (ad, soyad, tc_kimlik_no, dogum_tarihi,
                         eposta, telefon, adres)
                        VALUES
                        (@ad, @soyad, @tc, @dogum,
                         @eposta, @telefon, @adres)";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@ad", txtAd.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@soyad", txtSoyad.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@tc", txtTcKimlikNo.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@dogum", dtpDogumTarihi.Value.Date);

                        komut.Parameters.AddWithValue(
                            "@eposta", txtEposta.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@telefon", txtTelefon.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@adres", txtAdres.Text.Trim());

                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Basvuru sahibi basariyla eklendi."
                );

                BasvuruSahipleriniYukle();
                AlanlariTemizle();
                seciliBasvuruSahibiId = -1;
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Kayit eklenirken hata olustu: " + hata.Message
                );
            }
        }

        private void dgvBasvuruSahipleri_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir =
                dgvBasvuruSahipleri.Rows[e.RowIndex];

            if (satir.Cells["basvuru_sahibi_id"].Value == null)
                return;

            seciliBasvuruSahibiId = Convert.ToInt32(
                satir.Cells["basvuru_sahibi_id"].Value
            );

            txtAd.Text = Convert.ToString(
                satir.Cells["ad"].Value);

            txtSoyad.Text = Convert.ToString(
                satir.Cells["soyad"].Value);

            txtTcKimlikNo.Text = Convert.ToString(
                satir.Cells["tc_kimlik_no"].Value);

            txtEposta.Text = Convert.ToString(
                satir.Cells["eposta"].Value);

            txtTelefon.Text = Convert.ToString(
                satir.Cells["telefon"].Value);

            txtAdres.Text = Convert.ToString(
                satir.Cells["adres"].Value);

            dtpDogumTarihi.Value = Convert.ToDateTime(
                satir.Cells["dogum_tarihi"].Value
            );

            try
            {
                long sayi = veritabani.BasvuruSayisiBul(seciliBasvuruSahibiId);
                lblBasvuruSayisi.Text = "Toplam vize basvurusu: " + sayi;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Basvuru sayisi alinirken hata olustu: " + hata.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliBasvuruSahibiId == -1)
            {
                MessageBox.Show(
                    "Lutfen guncellenecek kaydi secin."
                );
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                string.IsNullOrWhiteSpace(txtSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtTcKimlikNo.Text) ||
                string.IsNullOrWhiteSpace(txtEposta.Text) ||
                string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtAdres.Text))
            {
                MessageBox.Show(
                    "Lutfen tum alanlari doldurun."
                );
                return;
            }

            if (txtTcKimlikNo.Text.Trim().Length != 11)
            {
                MessageBox.Show(
                    "TC kimlik numarasi 11 karakter olmalidir."
                );
                return;
            }

            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        UPDATE basvuru_sahibi
                        SET ad = @ad,
                            soyad = @soyad,
                            tc_kimlik_no = @tc,
                            dogum_tarihi = @dogum,
                            eposta = @eposta,
                            telefon = @telefon,
                            adres = @adres
                        WHERE basvuru_sahibi_id = @id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@ad", txtAd.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@soyad", txtSoyad.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@tc", txtTcKimlikNo.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@dogum", dtpDogumTarihi.Value.Date);

                        komut.Parameters.AddWithValue(
                            "@eposta", txtEposta.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@telefon", txtTelefon.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@adres", txtAdres.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@id", seciliBasvuruSahibiId);

                        int sonuc = komut.ExecuteNonQuery();

                        if (sonuc > 0)
                        {
                            MessageBox.Show(
                                "Basvuru sahibi basariyla guncellendi."
                            );

                            BasvuruSahipleriniYukle();
                            AlanlariTemizle();
                            seciliBasvuruSahibiId = -1;
                        }
                        else
                        {
                            MessageBox.Show(
                                "Guncellenecek kayit bulunamadi."
                            );
                        }
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Guncelleme hatasi: " + hata.Message
                );
            }
        }
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliBasvuruSahibiId == -1)
            {
                MessageBox.Show("Lutfen silinecek kaydi secin.");
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "Secili basvuru sahibini silmek istiyor musunuz?",
                "Silme Onayi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (cevap != DialogResult.Yes)
                return;

            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                DELETE FROM basvuru_sahibi
                WHERE basvuru_sahibi_id = @id";

                    using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@id", seciliBasvuruSahibiId);

                        int etkilenenSatir = komut.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            MessageBox.Show("Kayit basariyla silindi.");

                            seciliBasvuruSahibiId = -1;
                            AlanlariTemizle();
                            BasvuruSahipleriniYukle();
                        }
                        else
                        {
                            MessageBox.Show("Silinecek kayit bulunamadi.");
                        }
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Silme hatasi: " + hata.Message);
            }
        }
        private void btnAra_Click(object sender, EventArgs e)
        {
            string aranan = txtAra.Text.Trim();

            try
            {
                using (NpgsqlConnection baglanti = veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                SELECT basvuru_sahibi_id,
                       ad,
                       soyad,
                       tc_kimlik_no,
                       dogum_tarihi::text AS dogum_tarihi,
                       eposta,
                       telefon,
                       adres
                FROM basvuru_sahibi
                WHERE ad ILIKE @aranan
                   OR soyad ILIKE @aranan
                   OR tc_kimlik_no ILIKE @aranan
                ORDER BY basvuru_sahibi_id";

                    using (NpgsqlCommand komut = new NpgsqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@aranan", "%" + aranan + "%");

                        using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                        {
                            DataTable tablo = new DataTable();
                            tablo.Load(okuyucu);

                            dgvBasvuruSahipleri.DataSource = null;
                            dgvBasvuruSahipleri.Columns.Clear();
                            dgvBasvuruSahipleri.AutoGenerateColumns = true;
                            dgvBasvuruSahipleri.DataSource = tablo;
                        }
                    }
                }

                seciliBasvuruSahibiId = -1;
            }
            catch (Exception hata)
            {
                MessageBox.Show("Arama hatasi: " + hata.Message);
            }
        }
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTcKimlikNo.Clear();
            txtEposta.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();
            txtAra.Clear();

            dtpDogumTarihi.Value = DateTime.Today;

            seciliBasvuruSahibiId = -1;

            BasvuruSahipleriniYukle();
        }
        private void AlanlariTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTcKimlikNo.Clear();
            txtEposta.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();

            dtpDogumTarihi.Value = DateTime.Today;
        }

        private void BasvuruSahipleriniYukle()
        {
            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT basvuru_sahibi_id,
                               ad,
                               soyad,
                               tc_kimlik_no,
                               dogum_tarihi::text AS dogum_tarihi,
                               eposta,
                               telefon,
                               adres
                        FROM basvuru_sahibi
                        ORDER BY basvuru_sahibi_id";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    using (NpgsqlDataReader okuyucu =
                        komut.ExecuteReader())
                    {
                        DataTable tablo = new DataTable();
                        tablo.Load(okuyucu);

                        dgvBasvuruSahipleri.DataSource = null;
                        dgvBasvuruSahipleri.Columns.Clear();
                        dgvBasvuruSahipleri.AutoGenerateColumns = true;
                        dgvBasvuruSahipleri.DataSource = tablo;
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Tablo yuklenirken hata olustu: " + hata.Message
                );
            }
        }
    }
}
