using Guna.UI2.WinForms;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace proje
{
    public partial class frmtwoplayer : Form
    {
        private Guna2Button[] Board => new[]
        {
buuton1, button2, button3,
button4, button5, button6,
button7, button8, button9
};

        private readonly Random rand = new();

        private readonly Seviye seviye;
        private readonly string oyuncu1;
        private readonly string oyuncu2;

        private readonly Stopwatch sure = new();

        private readonly System.Windows.Forms.Timer
            zamanlayici = new();

        private Label lblDurum = null!;

        private bool finished;
        private bool xTurn;

        private int scoreX;
        private int scoreO;

        public frmtwoplayer()
            : this(Seviye.Kolay, "", "")
        {
        }

        public frmtwoplayer(
            Seviye secilenSeviye,
            string birinci,
            string ikinci)
        {
            InitializeComponent();

            seviye = secilenSeviye;
            oyuncu1 = birinci;
            oyuncu2 = ikinci;

            Tema.Uygula(this);

            btnexit.Click += (_, _) => Close();

            zamanlayici.Interval = 100;
            zamanlayici.Tick += ZamanKontrol;

            lblDurum = new Label
            {
                Location = new Point(440, 195),
                Size = new Size(320, 90),
                ForeColor = Tema.Mavi,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Controls.Add(lblDurum);
            lblDurum.BringToFront();
        }

        // 1 - Form Load
        private void frmtwoplayer_Load(
            object? sender, EventArgs e)
        {
            lblmyscore.Text = oyuncu1;
            lblyourscore.Text = oyuncu2;

            scoreX = Veritabani.KazanmaSayisi(
                oyuncu1, "Iki Oyuncu");

            scoreO = Veritabani.KazanmaSayisi(
                oyuncu2, "Iki Oyuncu");

            lbl1.Text = scoreX.ToString();
            lbl2.Text = scoreO.ToString();

            lbl1.ForeColor = Tema.Mavi;
            lbl2.ForeColor = Tema.Yesil;

            foreach (var button in Board)
            {
                button.Click -= BoardClick;
                button.Click += BoardClick;
            }

            ResetRound();
        }

        // 2 - Oyuncu hamlesi
        private void BoardClick(
            object? sender, EventArgs e)
        {
            if (finished ||
                sender is not Guna2Button button ||
                button.Text != "")
            {
                return;
            }

            if (SureDoldu())
                return;

            if (seviye != Seviye.Kolay &&
                !sure.IsRunning)
            {
                sure.Start();
                zamanlayici.Start();
            }

            button.Text = xTurn ? "X" : "O";

            button.ForeColor =
                xTurn ? Tema.Mavi : Tema.Yesil;

            var board = Board;

            var result = OyunKurallari.Kazanan(board);

            if (result != null)
            {
                foreach (int index in result)
                {
                    board[index].ForeColor = Tema.Kazanma;
                    board[index].BorderColor = Tema.Kazanma;
                }

                MacBitir(board[result[0]].Text);
            }

            else if (OyunKurallari.Dolu(board))
            {
                MacBitir("BERABERE");
            }

            else
            {
                xTurn = !xTurn;
                DurumGuncelle();
            }
        }

        // 3 - Süre kontrolü
        private void ZamanKontrol(
            object? sender, EventArgs e)
        {
            if (!SureDoldu())
                DurumGuncelle();
        }

        private bool SureDoldu()
        {
            if (!finished &&
                seviye != Seviye.Kolay &&
                sure.IsRunning &&
                sure.Elapsed.TotalSeconds >= 20)
            {
                MacBitir("ZAMAN");
                return true;
            }

            return false;
        }

        // 4 - Oyuncu sırası ve süre
        private void DurumGuncelle()
        {
            string siradaki =
                xTurn ? oyuncu1 : oyuncu2;

            lblDurum.ForeColor =
                xTurn ? Tema.Mavi : Tema.Yesil;

            if (seviye == Seviye.Kolay)
            {
                lblDurum.Text =
                    "Kolay - Süresiz\nSıra: " + siradaki;
            }
            else
            {
                int kalan = Math.Max(0,
                (int)Math.Ceiling(
                20 - sure.Elapsed.TotalSeconds));

                lblDurum.Text =
                    seviye + " | " + kalan + " sn" +
                    "\nSıra: " + siradaki;
            }
        }

        // 5 - Maç bitirme
        private void MacBitir(string sonuc)
        {
            if (finished)
                return;

            finished = true;

            zamanlayici.Stop();
            sure.Stop();

            Veritabani.MacKaydet(
                oyuncu1,
                oyuncu2,
                "Iki Oyuncu",
                seviye.ToString(),
                sonuc);

            if (sonuc == "X")
            {
                scoreX++;
                lblDurum.Text = oyuncu1 + " kazandı!";
            }
            else if (sonuc == "O")
            {
                scoreO++;
                lblDurum.Text = oyuncu2 + " kazandı!";
            }
            else if (sonuc == "ZAMAN")
            {
                lblDurum.Text =
                    "Süre doldu!\nİki oyuncu da kaybetti.";
            }
            else
            {
                lblDurum.Text = "Berabere!";
            }

            lblDurum.ForeColor = Tema.Kazanma;

            lbl1.Text = scoreX.ToString();
            lbl2.Text = scoreO.ToString();
        }

        // 6 - Tekrar oyna
        private void btnplayagain_Click(
            object? sender, EventArgs e)
        {
            ResetRound();
        }

        // 7 - Yeni oyun
        private void ResetRound()
        {
            zamanlayici.Stop();
            sure.Reset();

            finished = false;
            xTurn = true;

            foreach (var button in Board)
            {
                button.Enabled = true;
                button.Text = "";
                button.FillColor = Tema.PanelRengi;
                button.BorderColor = Tema.Kenarlik;
                button.ForeColor = Color.White;
            }

            // Zor seviyede rastgele yasaklı kare
            if (seviye == Seviye.Zor)
            {
                int index = rand.Next(9);

                var yasak = Board[index];

                yasak.Text = "!";
                yasak.FillColor = Tema.Kirmizi;
                yasak.ForeColor = Color.White;

                yasak.DisabledState.FillColor = Tema.Kirmizi;
                yasak.DisabledState.ForeColor = Color.White;

                yasak.Enabled = false;
            }

            DurumGuncelle();
        }

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            zamanlayici.Stop();
            zamanlayici.Dispose();

            base.OnFormClosed(e);
        }
    }
}