using Guna.UI2.WinForms;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace proje
{
    public partial class frmoneplayer : Form
    {
        private Guna2Button[] Board => new[]
        {
btn1, btn2, btn3,
btn4, btn5, btn6,
btn7, btn8, btn9
};

        private readonly Random rand = new();
        private readonly Seviye seviye;
        private readonly string oyuncu;

        private readonly Stopwatch sure = new();

        private readonly System.Windows.Forms.Timer
            zamanlayici = new();

        private Label lblDurum = null!;

        private bool win;
        private int player1score;
        private int player2score;

        public frmoneplayer() : this(Seviye.Kolay)
        {
        }

        public frmoneplayer(Seviye secilenSeviye)
        {
            InitializeComponent();

            seviye = secilenSeviye;
            oyuncu = Kullanici.AktifKullanici;

            Tema.Uygula(this);

            btnexit2.Click += (_, _) => Close();

            zamanlayici.Interval = 100;
            zamanlayici.Tick += ZamanKontrol;

            lblDurum = new Label
            {
                Location = new Point(440, 195),
                Size = new Size(320, 80),
                ForeColor = Tema.Mavi,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(lblDurum);
            lblDurum.BringToFront();
        }

        // 1 - Form Load
        private void frmoneplayer_Load(
            object? sender, EventArgs e)
        {
            lblmyscore.Text =
                oyuncu == "" ? "Misafir" : oyuncu;

            lblcomputer.Text = "Bilgisayar";

            player1score = Veritabani.KazanmaSayisi(
                oyuncu, "Tek Oyuncu");

            player2score =
                Veritabani.BilgisayarKazanmaSayisi(oyuncu);

            lbl3.Text = player1score.ToString();
            lbl4.Text = player2score.ToString();

            lbl3.ForeColor = Tema.Mavi;
            lbl4.ForeColor = Tema.Yesil;

            foreach (var button in Board)
            {
                button.Click -= button_click;
                button.Click += button_click;
            }

            ResetRound();
        }

        // 2 - Oyuncu hamlesi
        public void button_click(
            object? sender, EventArgs e)
        {
            if (win || move.Enabled ||
                sender is not Guna2Button button ||
                button.Text != "")
            {
                return;
            }

            if (SureDoldu())
                return;

            if (seviye == Seviye.Zor &&
                !sure.IsRunning)
            {
                sure.Start();
                zamanlayici.Start();
            }

            button.Text = "X";
            button.ForeColor = Tema.Mavi;

            CheckResult();

            if (!win)
                move.Start();
        }

        // 3 - Bilgisayar hamlesi
        private void move_Tick(
            object? sender, EventArgs e)
        {
            move.Stop();

            if (win || SureDoldu())
                return;

            int index = OyunKurallari.BilgisayarHamlesi(
                Board, seviye, rand);

            if (index < 0 || SureDoldu())
                return;

            Board[index].Text = "O";
            Board[index].ForeColor = Tema.Yesil;

            CheckResult();
        }

        // 4 - Kazanan kontrolü
        private void CheckResult()
        {
            if (win)
                return;

            var board = Board;

            var result = OyunKurallari.Kazanan(board);

            if (result != null)
            {
                foreach (int i in result)
                {
                    board[i].ForeColor = Tema.Kazanma;
                    board[i].BorderColor = Tema.Kazanma;
                }

                MacBitir(board[result[0]].Text);
            }

            else if (OyunKurallari.Dolu(board))
            {
                MacBitir("BERABERE");
            }
        }

        // 5 - Süre kontrolü
        private void ZamanKontrol(
            object? sender, EventArgs e)
        {
            if (!SureDoldu())
                DurumGuncelle();
        }

        private bool SureDoldu()
        {
            if (!win &&
                seviye == Seviye.Zor &&
                sure.IsRunning &&
                sure.Elapsed.TotalSeconds >= 20)
            {
                MacBitir("ZAMAN");
                return true;
            }

            return false;
        }
        private void DurumGuncelle()
        {
            if (seviye == Seviye.Zor)
            {
                int kalan = Math.Max(0,
                    (int)Math.Ceiling(
                    20 - sure.Elapsed.TotalSeconds));

                lblDurum.Text =
                    "Seviye: Zor\nSüre: " + kalan + " sn";
            }
            else
            {
                lblDurum.Text =
                    "Seviye: " + seviye + "\nSüresiz";
            }
        }

        // 6 - Maç bitirme
        private void MacBitir(string sonuc)
        {
            if (win)
                return;

            win = true;

            move.Stop();
            zamanlayici.Stop();
            sure.Stop();

            Veritabani.MacKaydet(
                oyuncu,
                "",
                "Tek Oyuncu",
                seviye.ToString(),
                sonuc);

            if (sonuc == "X")
            {
                player1score++;
                lblDurum.Text = "Kazandınız!";
            }
            else if (sonuc == "O")
            {
                player2score++;
                lblDurum.Text = "Bilgisayar kazandı!";
            }
            else if (sonuc == "ZAMAN")
            {
                player2score++;
                lblDurum.Text = "Süre doldu! Kaybettiniz.";
            }
            else
            {
                lblDurum.Text = "Berabere!";
            }

            lbl3.Text = player1score.ToString();
            lbl4.Text = player2score.ToString();
        }

        // 7 - Tekrar oyna
        private void btnplayagain2_Click(
            object? sender, EventArgs e)
        {
            ResetRound();
        }

        private void ResetRound()
        {
            move.Stop();
            zamanlayici.Stop();
            sure.Reset();

            win = false;

            foreach (var button in Board)
            {
                button.Text = "";
                button.Enabled = true;
                button.FillColor = Tema.PanelRengi;
                button.BorderColor = Tema.Kenarlik;
                button.ForeColor = Color.White;
            }

            DurumGuncelle();
        }

        // 8 - Form kapatma
        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            move.Stop();
            zamanlayici.Stop();
            zamanlayici.Dispose();

            base.OnFormClosed(e);
        }
    }
}