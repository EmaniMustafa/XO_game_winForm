using System;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace proje
{
    public static class Tema
    {
        // 1 - Renkler
        public static readonly Color ArkaPlan =
        Color.FromArgb(17, 24, 39);

        public static readonly Color PanelRengi =
            Color.FromArgb(31, 41, 55);

        public static readonly Color Kenarlik =
            Color.FromArgb(55, 65, 81);

        public static readonly Color Mavi =
            Color.FromArgb(56, 189, 248);

        public static readonly Color Yesil =
            Color.FromArgb(74, 222, 128);

        public static readonly Color ButonMavi =
            Color.RoyalBlue;

        public static readonly Color Kirmizi =
            Color.FromArgb(153, 27, 27);

        public static readonly Color Kazanma =
            Color.FromArgb(250, 204, 21);

        // 2 - Form teması
        public static void Uygula(Form form)
        {
            form.BackColor = ArkaPlan;

            foreach (Control kontrol in form.Controls)
            {
                Renklendir(kontrol);
            }
        }

        // 3 - Kontrolleri renklendirme
        private static void Renklendir(Control kontrol)
        {
            if (kontrol is Guna2Panel panel)
            {
                panel.FillColor = PanelRengi;
                panel.BackColor = ArkaPlan;
            }

            else if (kontrol is Panel normalPanel)
            {
                normalPanel.BackColor = Kenarlik;
            }

            else if (kontrol is Guna2Button buton)
            {
                string ad = buton.Name.ToLowerInvariant();

                buton.ForeColor = Color.White;
                buton.BorderRadius = 8;

                if (ad.Contains("exit") ||
                    ad == "guna2button3")
                {
                    buton.FillColor = Kirmizi;
                }

                else if (ad.Contains("playagain"))
                {
                    buton.FillColor = ButonMavi;
                }

                else if (ad == "btnoneplayer")
                {
                    buton.FillColor = ButonMavi;
                }

                else if (ad == "guna2button2")
                {
                    buton.FillColor = Color.SeaGreen;
                }

                else
                {
                    buton.FillColor = PanelRengi;
                    buton.BorderColor = Kenarlik;
                    buton.BorderThickness = 1;
                }
            }

            else if (kontrol is Label lbl)
            {
                lbl.ForeColor = Color.White;
                lbl.BackColor = Color.Transparent;
            }

            foreach (Control altKontrol in kontrol.Controls)
            {
                Renklendir(altKontrol);
            }
        }
    }
}