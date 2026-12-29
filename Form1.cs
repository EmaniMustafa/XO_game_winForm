using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proje
{
    public partial class FrmMain : Form
    {
        private Guna2Panel girisPanel = null!;
        private Guna2TextBox txtAd = null!;
        private Guna2TextBox txtSifre = null!;

        private Guna2Button btnCikis = null!;
        private Guna2Button btnIstatistik = null!;

        public FrmMain()
        {
            InitializeComponent();

            Tema.Uygula(this);

            GirisEkraniOlustur();
        }

        // 1 - Form Load
        private void Form1_Load(
            object sender, EventArgs e)
        {
        }

        private void guna2Panel1_Paint(
            object sender, PaintEventArgs e)
        {
        }

        // 2 - Tek kişilik oyun
        private void btnoneplayer_Click(
            object sender, EventArgs e)
        {
            using var ayarlar =
                new OyunSecenekleri(false);

            if (ayarlar.ShowDialog(this) != DialogResult.OK)
                return;

            using var frm = new frmoneplayer(
                ayarlar.SecilenSeviye);

            Hide();

            try
            {
                frm.ShowDialog();
            }
            finally
            {
                Show();
            }
        }

        // 3 - İki kişilik oyun
        private void guna2Button2_Click(
            object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                Kullanici.AktifKullanici))
            {
                MessageBox.Show(
                    "İki kişilik oyun için giriş yapmalısınız!");

                GirisEkraninaDon();

                return;
            }

            using var ayarlar =
                new OyunSecenekleri(true);

            if (ayarlar.ShowDialog(this) != DialogResult.OK)
                return;

            using var frm = new frmtwoplayer(
                ayarlar.SecilenSeviye,
                Kullanici.AktifKullanici,
                ayarlar.IkinciOyuncu);

            Hide();

            try
            {
                frm.ShowDialog();
            }
            finally
            {
                Show();
            }
        }

        // 4 - Uygulamadan çıkış
        private void guna2Button3_Click(
            object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 5 - Buton oluşturma
        private Guna2Button ButonOlustur(
            string yazi,
            Color renk,
            int x,
            int y,
            int genislik)
        {
            return new Guna2Button
            {
                Text = yazi,
                FillColor = renk,
                ForeColor = Color.White,
                BorderRadius = 8,
                Location = new Point(x, y),
                Size = new Size(genislik, 40)
            };
        }

        // 6 - Giriş ekranı
        private void GirisEkraniOlustur()
        {
            girisPanel = new Guna2Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FillColor = Tema.ArkaPlan
            };

            var kutu = new Guna2Panel
            {
                Size = new Size(300, 390),
                BorderRadius = 18,
                FillColor = Tema.PanelRengi
            };

            void Ortala()
            {
                kutu.Location = new Point(
                    Math.Max(0,
                    (girisPanel.Width - kutu.Width) / 2),

                    Math.Max(0,
                    (girisPanel.Height - kutu.Height) / 2));
            }

            girisPanel.Resize += (_, _) => Ortala();

            var logo = new Label
            {
                Text = "X  O",
                ForeColor = Tema.Mavi,
                BackColor = Color.Transparent,

                Font = new Font(
                    "Segoe UI", 26, FontStyle.Bold),

                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(15, 10),
                Size = new Size(270, 50)
            };

            var baslik = new Label
            {
                Text = "Kullanıcı Girişi",
                ForeColor = Color.White,
                BackColor = Color.Transparent,

                Font = new Font(
                    "Segoe UI", 15, FontStyle.Bold),

                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(15, 65),
                Size = new Size(270, 35)
            };

            txtAd = new Guna2TextBox
            {
                PlaceholderText = "Kullanıcı Adı",
                BorderRadius = 8,
                Location = new Point(25, 110),
                Size = new Size(250, 42)
            };

            txtSifre = new Guna2TextBox
            {
                PlaceholderText = "Şifre",
                PasswordChar = '*',
                BorderRadius = 8,
                Location = new Point(25, 165),
                Size = new Size(250, 42)
            };

            var btnGiris = ButonOlustur(
                "Giriş Yap", Tema.ButonMavi,
                25, 225, 250);

            var btnKayit = ButonOlustur(
                "Kayıt Ol", Color.SeaGreen,
                25, 280, 250);

            var btnMisafir = ButonOlustur(
                "Misafir Olarak Devam Et",
                Color.DimGray,
                25, 335, 250);

            // 7 - Giriş işlemi
            btnGiris.Click += (_, _) =>
            {
                try
                {
                    if (Kullanici.GirisYap(
                        txtAd.Text, txtSifre.Text))
                    {
                        MessageBox.Show(
                            "Hoş geldiniz, " +
                            Kullanici.AktifKullanici);

                        OyunuAc();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Kullanıcı adı veya şifre yanlış!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            };

            // 8 - Kayıt işlemi
            btnKayit.Click += (_, _) =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtAd.Text))
                    {
                        MessageBox.Show(
                            "Kullanıcı adı boş olamaz!");

                        return;
                    }

                    if (txtSifre.Text.Length < 8)
                    {
                        MessageBox.Show(
                            "Şifre en az 8 karakter olmalıdır!");

                        return;
                    }

                    if (Kullanici.KayitOl(
                        txtAd.Text, txtSifre.Text))
                    {
                        MessageBox.Show(
                            "Kayıt başarılı!");

                        txtSifre.Clear();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Bu kullanıcı adı zaten mevcut!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            };

            // 9 - Misafir girişi
            btnMisafir.Click += (_, _) =>
            {
                Kullanici.CikisYap();
                OyunuAc();
            };

            // 10 - Oturumu kapat
            btnCikis = ButonOlustur(
                "Oturumu Kapat",
                Tema.Kirmizi,
                Math.Max(0, ClientSize.Width - 160),
                Math.Max(0, ClientSize.Height - 50),
                150);

            btnCikis.Anchor =
                AnchorStyles.Bottom | AnchorStyles.Right;

            btnCikis.Visible = false;

            btnCikis.Click += (_, _) =>
            {
                GirisEkraninaDon();
            };

            // 11 - İstatistik butonu
            btnIstatistik = ButonOlustur(
                "İstatistikler",
                Tema.ButonMavi,
                10,
                Math.Max(0, ClientSize.Height - 50),
                150);

            btnIstatistik.Anchor =
                AnchorStyles.Bottom | AnchorStyles.Left;

            btnIstatistik.Visible = false;

            btnIstatistik.Click += (_, _) =>
            {
                using var istatistik =
                    new FrmIstatistik(
                        Kullanici.AktifKullanici);

                istatistik.ShowDialog(this);
            };

            kutu.Controls.Add(logo);
            kutu.Controls.Add(baslik);
            kutu.Controls.Add(txtAd);
            kutu.Controls.Add(txtSifre);
            kutu.Controls.Add(btnGiris);
            kutu.Controls.Add(btnKayit);
            kutu.Controls.Add(btnMisafir);

            girisPanel.Controls.Add(kutu);

            Controls.Add(btnCikis);
            Controls.Add(btnIstatistik);
            Controls.Add(girisPanel);

            girisPanel.BringToFront();

            Ortala();
        }

        // 12 - Ana menüyü aç
        private void OyunuAc()
        {
            txtSifre.Clear();

            girisPanel.Visible = false;

            btnCikis.Visible = true;
            btnCikis.BringToFront();

            btnIstatistik.Visible =
                !string.IsNullOrWhiteSpace(
                    Kullanici.AktifKullanici);

            btnIstatistik.BringToFront();
        }

        // 13 - Giriş ekranına geri dön
        private void GirisEkraninaDon()
        {
            Kullanici.CikisYap();

            txtAd.Clear();
            txtSifre.Clear();

            btnCikis.Visible = false;
            btnIstatistik.Visible = false;

            girisPanel.Visible = true;
            girisPanel.BringToFront();
        }
    }
}