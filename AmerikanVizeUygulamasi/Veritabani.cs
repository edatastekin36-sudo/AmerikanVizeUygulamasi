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
    }
}
