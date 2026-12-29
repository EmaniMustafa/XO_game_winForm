using System;
using Microsoft.Data.Sqlite;
using System.Security.Cryptography;

namespace proje
{
    public static class Kullanici
    {
        public static string AktifKullanici = "";

        // 1 - Kullanıcı tablosu oluştur
        public static void Olustur()
        {
            Veritabani.Olustur();
        }

        // 2 - Şifre hash işlemi
        private static byte[] Hash(
            string sifre, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(
                sifre,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32
            );
        }

        // 3 - Kayıt ol
        public static bool KayitOl(
            string ad, string sifre)
        {
            ad = ad.Trim();

            if (string.IsNullOrWhiteSpace(ad) ||
                sifre.Length < 8)
            {
                return false;
            }

            Olustur();

            byte[] salt =
                RandomNumberGenerator.GetBytes(16);

            byte[] hash =
                Hash(sifre, salt);

            using var con = Veritabani.Baglan();
            using var cmd = con.CreateCommand();

            cmd.CommandText = @"
            INSERT INTO Kullanicilar
            (KullaniciAdi, Sifre, Salt)
            VALUES (@ad, @sifre, @salt)
            ON CONFLICT(KullaniciAdi) DO NOTHING;";

            cmd.Parameters.AddWithValue(
                "@ad", ad);

            cmd.Parameters.AddWithValue(
                "@sifre", Convert.ToBase64String(hash));

            cmd.Parameters.AddWithValue(
                "@salt", Convert.ToBase64String(salt));

            return cmd.ExecuteNonQuery() > 0;
        }

        // 4 - Kullanıcı doğrulama
        public static bool Dogrula(
            string ad, string sifre)
        {
            Olustur();

            using var con = Veritabani.Baglan();
            using var cmd = con.CreateCommand();

            cmd.CommandText = @"
            SELECT Sifre, Salt
            FROM Kullanicilar
            WHERE KullaniciAdi = @ad;";

            cmd.Parameters.AddWithValue(
                "@ad", ad.Trim());

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
                return false;

            byte[] eskiHash =
                Convert.FromBase64String(
                    reader.GetString(0));

            byte[] salt =
                Convert.FromBase64String(
                    reader.GetString(1));

            byte[] yeniHash =
                Hash(sifre, salt);

            return CryptographicOperations.FixedTimeEquals(
                eskiHash, yeniHash);
        }

        // 5 - Birinci oyuncu giriş
        public static bool GirisYap(
            string ad, string sifre)
        {
            if (!Dogrula(ad, sifre))
                return false;

            AktifKullanici = ad.Trim();

            return true;
        }

        // 6 - İkinci oyuncu doğrulama
        public static bool IkinciOyuncuGiris(
            string ad, string sifre)
        {
            ad = ad.Trim();

            if (string.IsNullOrWhiteSpace(AktifKullanici))
                return false;

            if (string.Equals(
                ad,
                AktifKullanici,
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return Dogrula(ad, sifre);
        }

        // 7 - Çıkış yap
        public static void CikisYap()
        {
            AktifKullanici = "";
        }
    }
}