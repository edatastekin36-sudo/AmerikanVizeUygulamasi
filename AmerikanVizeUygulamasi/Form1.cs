
using System;
using System.Windows.Forms;
using Npgsql;

namespace AmerikanVizeUygulamasi
{
    public partial class Form1 : Form
    {
        private Veritabani veritabani = new Veritabani();

        public Form1()
        {
            InitializeComponent();

            VeritabaniBaglantisiniKontrolEt();
            IstatistikleriYukle();
        }

        // Veritabani baglantisini kontrol etme
        private void VeritabaniBaglantisiniKontrolEt()
        {
            try
            {
                string sonuc = veritabani.BaglantiTestEt();

                MessageBox.Show(
                    sonuc,
                    "Veritabani Baglantisi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Veritabani baglantisi basarisiz: " + hata.Message,
                    "Baglanti Hatasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Ana ekrandaki basvuru istatistiklerini yukleme
        private void IstatistikleriYukle()
        {
            try
            {
                using (NpgsqlConnection baglanti =
                    veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            (SELECT COUNT(*)
                             FROM vize_basvurusu) AS toplam,

                            (SELECT COUNT(*)
                             FROM vize_karari) AS sonuclanan";

                    using (NpgsqlCommand komut =
                        new NpgsqlCommand(sorgu, baglanti))
                    using (NpgsqlDataReader okuyucu =
                        komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            int toplam = Convert.ToInt32(
                                okuyucu["toplam"]);

                            int sonuclanan = Convert.ToInt32(
                                okuyucu["sonuclanan"]);

                            int bekleyen = toplam - sonuclanan;

                            lblToplamBasvuru.Text =
                                toplam.ToString();

                            lblSonuclananBasvuru.Text =
                                sonuclanan.ToString();

                            lblBekleyenRandevu.Text =
                                bekleyen.ToString();
                        }
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show(
                    "Istatistikler yuklenemedi: " + hata.Message,
                    "Istatistik Hatasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // Form acma islemi
        private void FormAc(Form form)
        {
            using (form)
            {
                form.ShowDialog();
            }

            // Alt form kapandiktan sonra istatistikleri yenile
            IstatistikleriYukle();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            IstatistikleriYukle();
        }

        // Basvuru sahibi formu
        private void btnBasvuruSahibi_Click(object sender, EventArgs e)
        {
            FormAc(new BasvuruSahibiForm());
        }

        // Vize basvurusu formu
        private void btnVizeBasvurusu_Click(object sender, EventArgs e)
        {
            FormAc(new VizeBasvurusuForm());
        }

        // Randevu formu
        private void btnRandevu_Click(object sender, EventArgs e)
        {
            FormAc(new RandevuForm());
        }

        // Mulakat formu
        private void btnMulakat_Click(object sender, EventArgs e)
        {
            FormAc(new MulakatForm());
        }

        // Belge islemleri formu
        private void btnBelge_Click(object sender, EventArgs e)
        {
            FormAc(new BelgeIslemleriForm());
        }

        // Vize karari formu
        private void btnVizeKarari_Click(object sender, EventArgs e)
        {
            FormAc(new VizeKarariForm());
        }

        // Odeme islemleri formu
        private void btnOdeme_Click(object sender, EventArgs e)
        {
            FormAc(new OdemeİslemleriForm());
        }
    }
}
