using Microsoft.Data.Sqlite;
using System;
using System.IO;

namespace proje
{
    public static class Veritabani
    {
        public static string DosyaYolu =>
        Path.Combine(AppContext.BaseDirectory, "oyun.db");

        // 1 - Veritabanı bağlantısı
        public static SqliteConnection Baglan()
        {
            var baglanti = new SqliteConnection(
                "Data Source=" + DosyaYolu);

            baglanti.Open();

            return baglanti;
        }

        // 2 - Tabloları oluştur
        public static void Olustur()
        {
            using var baglanti = Baglan();
            using var komut = baglanti.CreateCommand();

            komut.CommandText = @"

            CREATE TABLE IF NOT EXISTS Skorlar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Oyuncu TEXT NOT NULL,
                Skor INTEGER NOT NULL,
                Tarih TEXT DEFAULT CURRENT_TIMESTAMP
            );

            CREATE TABLE IF NOT EXISTS Maclar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Oyuncu1 TEXT,
                Oyuncu2 TEXT,
                Mod TEXT NOT NULL,
                Seviye TEXT NOT NULL,
                Sonuc TEXT NOT NULL,
                Tarih TEXT DEFAULT CURRENT_TIMESTAMP
            );

            CREATE TABLE IF NOT EXISTS Kullanicilar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciAdi TEXT NOT NULL UNIQUE,
                Sifre TEXT NOT NULL,
                Salt TEXT NOT NULL
            );
        ";

            komut.ExecuteNonQuery();
        }

        // 3 - Eski skorları kaydet
        public static void SkorKaydet(
            string oyuncu, int skor)
        {
            using var baglanti = Baglan();
            using var komut = baglanti.CreateCommand();

            komut.CommandText = @"
            INSERT INTO Skorlar (Oyuncu, Skor)
            VALUES (@oyuncu, @skor);";

            komut.Parameters.AddWithValue("@oyuncu", oyuncu);
            komut.Parameters.AddWithValue("@skor", skor);

            komut.ExecuteNonQuery();
        }

        // 4 - Eski skorları getir
        public static int SkorGetir(string oyuncu)
        {
            using var baglanti = Baglan();
            using var komut = baglanti.CreateCommand();

            komut.CommandText = @"
            SELECT COALESCE(SUM(Skor), 0)
            FROM Skorlar
            WHERE Oyuncu = @oyuncu;";

            komut.Parameters.AddWithValue("@oyuncu", oyuncu);

            return Convert.ToInt32(komut.ExecuteScalar());
        }

        // 5 - Maç sonucu kaydet
        public static void MacKaydet(
            string oyuncu1,
            string oyuncu2,
            string mod,
            string seviye,
            string sonuc)
        {
            using var baglanti = Baglan();
            using var komut = baglanti.CreateCommand();

            komut.CommandText = @"
            INSERT INTO Maclar
            (Oyuncu1, Oyuncu2, Mod, Seviye, Sonuc)
            VALUES
            (@o1, @o2, @mod, @seviye, @sonuc);";

            komut.Parameters.AddWithValue(
                "@o1",
                string.IsNullOrWhiteSpace(oyuncu1)
                    ? (object)DBNull.Value : oyuncu1);

            komut.Parameters.AddWithValue(
                "@o2",
                string.IsNullOrWhiteSpace(oyuncu2)
                    ? (object)DBNull.Value : oyuncu2);

            komut.Parameters.AddWithValue("@mod", mod);

            komut.Parameters.AddWithValue(
                "@seviye", seviye);

            komut.Parameters.AddWithValue(
                "@sonuc", sonuc);

            komut.ExecuteNonQuery();
        }

        // 6 - Kullanıcının galibiyet sayısı
        public static int KazanmaSayisi(
            string oyuncu, string mod)
        {
            if (string.IsNullOrWhiteSpace(oyuncu))
                return 0;

            using var baglanti = Baglan();
            using var komut = baglanti.CreateCommand();

            komut.CommandText = @"
            SELECT COUNT(*)
            FROM Maclar
            WHERE Mod = @mod
            AND (
                (Oyuncu1 = @oyuncu AND Sonuc = 'X')
                OR
                (Oyuncu2 = @oyuncu AND Sonuc = 'O')
            );";

            komut.Parameters.AddWithValue(
                "@oyuncu", oyuncu);

            komut.Parameters.AddWithValue("@mod", mod);

            return Convert.ToInt32(
                komut.ExecuteScalar());
        }

        // 7 - Bilgisayarın galibiyet sayısı
        public static int BilgisayarKazanmaSayisi(
            string oyuncu)
        {
            if (string.IsNullOrWhiteSpace(oyuncu))
                return 0;

            using var baglanti = Baglan();
            using var komut = baglanti.CreateCommand();

            komut.CommandText = @"
            SELECT COUNT(*)
            FROM Maclar
            WHERE Mod = 'Tek Oyuncu'
            AND Oyuncu1 = @oyuncu
            AND Sonuc IN ('O', 'ZAMAN');";

            komut.Parameters.AddWithValue(
                "@oyuncu", oyuncu);

            return Convert.ToInt32(
                komut.ExecuteScalar());
        }
    }
}