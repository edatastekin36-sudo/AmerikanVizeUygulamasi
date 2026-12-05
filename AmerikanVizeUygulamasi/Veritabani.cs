using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace AmerikanVizeUygulamasi
{
    internal class Veritabani
    {
        private readonly string baglantiAdresi =
            "Host=localhost;Port=5432;Database=AmerikanVizeDB;Username=postgres;Password=1234";

        public NpgsqlConnection BaglantiOlustur()
        {
            return new NpgsqlConnection(baglantiAdresi);
        }
        public string BaglantiTestEt()
        {
            try
            {
                using (NpgsqlConnection baglanti = BaglantiOlustur())
                {
                    baglanti.Open();
                    return "Veritabani baglantisi basarili!";
                }
            }
            catch (Exception hata)
            {
                return "Baglanti hatasi: " + hata.Message;
            }
        }

        public long BasvuruSayisiBul(int basvuruSahibiId)
        {
            using (NpgsqlConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "SELECT toplam_vize_basvuru FROM basvuru_sayisi_bul(@id)";
                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", basvuruSahibiId);
                    object sonuc = komut.ExecuteScalar();
                    return sonuc == null ? 0 : Convert.ToInt64(sonuc);
                }
            }
        }
        public decimal? HarcBul(string vizeTuru)
        {
            using (NpgsqlConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "SELECT harc_tutari_usd FROM vize_turune_gore_harc_bul(@tur)";
                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@tur", vizeTuru);
                    object sonuc = komut.ExecuteScalar();
                    return sonuc == null ? (decimal?)null : Convert.ToDecimal(sonuc);
                }
            }
        }
        public string VizeKarariSorgula(int vizeBasvurusuId)
        {
            using (NpgsqlConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "SELECT karar_durumu, karar_tarihi, red_kodu FROM vize_kararini_sorgula(@id)";
                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", vizeBasvurusuId);
                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (!okuyucu.Read() || okuyucu.IsDBNull(0))
                            return "Bu basvuru icin henuz karar verilmemis.";

                        string metin = "Karar: " + okuyucu.GetString(0);

                        if (!okuyucu.IsDBNull(1))
                        {
                            object tarihDegeri = okuyucu.GetValue(1);
                            DateTime tarih = tarihDegeri is DateOnly dateOnly
                                ? dateOnly.ToDateTime(TimeOnly.MinValue)
                                : Convert.ToDateTime(tarihDegeri);

                            metin += " - Tarih: " + tarih.ToString("dd.MM.yyyy");
                        }

                        if (!okuyucu.IsDBNull(2))
                            metin += " - Red kodu: " + okuyucu.GetString(2);

                        return metin;
                    }
                }
            }

        }
        public string BasvuruBelgeleriniListele(int vizeBasvurusuId)
        {
            using (NpgsqlConnection baglanti = BaglantiOlustur())
            {
                baglanti.Open();
                string sql = "SELECT belge_adi FROM basvuru_belgelerini_listele(@id)";
                using (NpgsqlCommand komut = new NpgsqlCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", vizeBasvurusuId);
                    using (NpgsqlDataReader okuyucu = komut.ExecuteReader())
                    {
                        List<string> belgeler = new List<string>();

                        while (okuyucu.Read())
                        {
                            if (!okuyucu.IsDBNull(0))
                                belgeler.Add("- " + okuyucu.GetString(0));
                        }

                        if (belgeler.Count == 0)
                            return "Bu basvuru icin kayitli belge yok.";

                        return "Belgeler (" + belgeler.Count + "):" +
                               Environment.NewLine +
                               string.Join(Environment.NewLine, belgeler);
                    }
                }
            }
        }
    }
    }
