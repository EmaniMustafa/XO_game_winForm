using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proje
{
    public class OyunSecenekleri : Form
    {
        public Seviye SecilenSeviye { get; private set; }

        public string IkinciOyuncu { get; private set; } = "";

        public OyunSecenekleri(bool ikiOyuncu)
        {
            Text = "Oyun Ayarları";

            ClientSize = new Size(
                380, ikiOyuncu ? 365 : 200);

            BackColor = Tema.ArkaPlan;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var baslik = new Label
            {
                Text = "Seviye Seçiniz",
                ForeColor = Tema.Mavi,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                Location = new Point(25, 15),
                Size = new Size(330, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var combo = new Guna2ComboBox
            {
                Location = new Point(25, 65),
                Size = new Size(330, 40),
                BorderRadius = 8,
                FillColor = Tema.PanelRengi,
                ForeColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            combo.Items.AddRange(
                new object[] { "Kolay", "Orta", "Zor" });

            combo.SelectedIndex = 0;

            var txtAd = new Guna2TextBox
            {
                PlaceholderText = "2. Oyuncu Kullanıcı Adı",
                Location = new Point(25, 155),
                Size = new Size(330, 40),
                BorderRadius = 8
            };

            var txtSifre = new Guna2TextBox
            {
                PlaceholderText = "2. Oyuncu Şifresi",
                PasswordChar = '*',
                Location = new Point(25, 205),
                Size = new Size(330, 40),
                BorderRadius = 8
            };

            var btnBasla = new Guna2Button
            {
                Text = "Oyunu Başlat",
                ForeColor = Color.White,
                FillColor = Tema.ButonMavi,
                BorderRadius = 8,
                Location = new Point(
                    25, ikiOyuncu ? 310 : 135),
                Size = new Size(330, 40)
            };

            Controls.Add(baslik);
            Controls.Add(combo);
            Controls.Add(btnBasla);

            if (ikiOyuncu)
            {
                var oyuncuLabel = new Label
                {
                    Text = "İkinci Oyuncu Girişi",
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 12),
                    Location = new Point(25, 120),
                    Size = new Size(330, 30)
                };

                var btnKayit = new Guna2Button
                {
                    Text = "İkinci Oyuncu Kayıt Ol",
                    FillColor = Color.SeaGreen,
                    ForeColor = Color.White,
                    BorderRadius = 8,
                    Location = new Point(25, 255),
                    Size = new Size(330, 40)
                };

                btnKayit.Click += (_, _) =>
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                            txtSifre.Text.Length < 8)
                        {
                            MessageBox.Show(
                                "Kullanıcı adı ve en az 8 karakterli şifre giriniz.");

                            return;
                        }

                        bool sonuc = Kullanici.KayitOl(
                            txtAd.Text, txtSifre.Text);

                        MessageBox.Show(sonuc
                            ? "Kayıt başarılı! Oyunu başlatabilirsiniz."
                            : "Bu kullanıcı adı zaten mevcut!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                };

                Controls.Add(oyuncuLabel);
                Controls.Add(txtAd);
                Controls.Add(txtSifre);
                Controls.Add(btnKayit);
            }

            btnBasla.Click += (_, _) =>
            {
            try
            {
                if (ikiOyuncu)
                {
                    if (!Kullanici.IkinciOyuncuGiris(txtAd.Text, txtSifre.Text))
                        {
                            MessageBox.Show(
                                "Farklı ve geçerli bir kullanıcı hesabı giriniz.");

                            return;
                        }

                        IkinciOyuncu = txtAd.Text.Trim();
                        txtSifre.Clear();
                    }

                    SecilenSeviye =
                        (Seviye)combo.SelectedIndex;

                    DialogResult = DialogResult.OK;

                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            };
        }
    }
}