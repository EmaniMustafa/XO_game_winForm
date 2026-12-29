using System;
using System.Drawing;
using System.Windows.Forms;

namespace proje
{
    public class FrmIstatistik : Form
    {
        public FrmIstatistik(string oyuncu)
        {
            Text = "Oyuncu İstatistikleri";

            ClientSize = new Size(520, 450);
            BackColor = Tema.ArkaPlan;

            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            int galibiyet = 0;
            int maglubiyet = 0;
            int beraberlik = 0;
            int zaman = 0;

            using var con = Veritabani.Baglan();
            using var cmd = con.CreateCommand();

            cmd.CommandText = @"
            SELECT Oyuncu1, Oyuncu2, Sonuc
            FROM Maclar
            WHERE Oyuncu1 = @ad
            OR Oyuncu2 = @ad;";

            cmd.Parameters.AddWithValue("@ad", oyuncu);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string o1 = reader.IsDBNull(0)
                    ? "" : reader.GetString(0);

                string o2 = reader.IsDBNull(1)
                    ? "" : reader.GetString(1);

                string sonuc = reader.GetString(2);

                if (sonuc == "BERABERE")
                {
                    beraberlik++;
                }
                else if (sonuc == "ZAMAN")
                {
                    zaman++;
                    maglubiyet++;
                }
                else if ((sonuc == "X" && o1 == oyuncu) ||
                         (sonuc == "O" && o2 == oyuncu))
                {
                    galibiyet++;
                }
                else
                {
                    maglubiyet++;
                }
            }

            int toplam = galibiyet +
                         maglubiyet +
                         beraberlik;

            var baslik = new Label
            {
                Text = oyuncu + " - İstatistikler",
                Location = new Point(20, 20),
                Size = new Size(480, 45),
                ForeColor = Tema.Mavi,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var bilgi = new Label
            {
                Text = "Toplam Maç: " + toplam +
                       "   |   Puan: " + galibiyet,

                Location = new Point(20, 75),
                Size = new Size(480, 40),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(baslik);
            Controls.Add(bilgi);

            GrafikEkle(
                "Galibiyet", galibiyet,
                toplam, Tema.Yesil, 140);

            GrafikEkle(
                "Mağlubiyet", maglubiyet,
                toplam, Color.IndianRed, 205);

            GrafikEkle(
                "Beraberlik", beraberlik,
                toplam, Tema.Kazanma, 270);

            var lblZaman = new Label
            {
                Text = "Süre nedeniyle kayıp: " + zaman,
                ForeColor = Color.White,
                Location = new Point(25, 335),
                Size = new Size(470, 35),
                Font = new Font("Segoe UI", 12)
            };

            var btnKapat = new Button
            {
                Text = "Kapat",
                FlatStyle = FlatStyle.Flat,
                BackColor = Tema.ButonMavi,
                ForeColor = Color.White,
                Location = new Point(185, 390),
                Size = new Size(150, 40)
            };

            btnKapat.Click += (_, _) => Close();

            Controls.Add(lblZaman);
            Controls.Add(btnKapat);
        }

        // Grafik oluşturma
        private void GrafikEkle(
            string baslik,
            int deger,
            int toplam,
            Color renk,
            int y)
        {
            var label = new Label
            {
                Text = baslik + ": " + deger,
                ForeColor = Color.White,
                Location = new Point(25, y),
                Size = new Size(470, 25),
                Font = new Font("Segoe UI", 11)
            };

            var arka = new Panel
            {
                Location = new Point(25, y + 30),
                Size = new Size(470, 22),
                BackColor = Tema.PanelRengi
            };

            int genislik = toplam == 0
                ? 0
                : (int)(470.0 * deger / toplam);

            var bar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(genislik, 22),
                BackColor = renk
            };

            arka.Controls.Add(bar);

            Controls.Add(label);
            Controls.Add(arka);
        }
    }
}