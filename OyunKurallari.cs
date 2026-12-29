using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace proje
{
    public enum Seviye
    {
        Kolay,
        Orta,
        Zor
    }

    public static class OyunKurallari
    {
        private static readonly int[][] Lines =
        {
        new[] { 0, 1, 2 },
        new[] { 3, 4, 5 },
        new[] { 6, 7, 8 },
        new[] { 0, 3, 6 },
        new[] { 1, 4, 7 },
        new[] { 2, 5, 8 },
        new[] { 0, 4, 8 },
        new[] { 2, 4, 6 }
    };

        // 1 - Kazanan kontrolü
        public static int[]? Kazanan(Control[] board)
        {
            string[] values = new string[9];

            for (int i = 0; i < 9; i++)
                values[i] = board[i].Text.ToUpperInvariant();

            return KazananCizgi(values);
        }

        private static int[]? KazananCizgi(string[] board)
        {
            foreach (var line in Lines)
            {
                string value = board[line[0]];

                if ((value == "X" || value == "O") &&
                    value == board[line[1]] &&
                    value == board[line[2]])
                {
                    return line;
                }
            }

            return null;
        }

        // 2 - Beraberlik kontrolü
        public static bool Dolu(Control[] board)
        {
            foreach (var cell in board)
            {
                if (cell.Text == "")
                    return false;
            }

            return true;
        }

        // 3 - Bilgisayar hamlesi
        public static int BilgisayarHamlesi(
            Control[] board,
            Seviye seviye,
            Random rand)
        {
            string[] values = new string[9];

            List<int> bos = new List<int>();

            for (int i = 0; i < 9; i++)
            {
                values[i] = board[i].Text.ToUpperInvariant();

                if (values[i] == "")
                    bos.Add(i);
            }

            if (bos.Count == 0)
                return -1;

            // Kolay: Rastgele hamle
            if (seviye == Seviye.Kolay)
            {
                return bos[rand.Next(bos.Count)];
            }

            // Orta: Kazanmaya ve savunmaya çalış
            if (seviye == Seviye.Orta)
            {
                if (rand.Next(100) < 80)
                {
                    int hamle = KazanmaHamlesi(values, "O");

                    if (hamle != -1)
                        return hamle;

                    hamle = KazanmaHamlesi(values, "X");

                    if (hamle != -1)
                        return hamle;

                    if (values[4] == "")
                        return 4;
                }

                return bos[rand.Next(bos.Count)];
            }

            // Zor: Minimax algoritması
            int enIyiPuan = int.MinValue;
            int enIyiHamle = bos[0];

            foreach (int i in bos)
            {
                values[i] = "O";

                int puan = Minimax(values, false, 0);

                values[i] = "";

                if (puan > enIyiPuan)
                {
                    enIyiPuan = puan;
                    enIyiHamle = i;
                }
            }

            return enIyiHamle;
        }

        private static int KazanmaHamlesi(
            string[] board, string oyuncu)
        {
            for (int i = 0; i < 9; i++)
            {
                if (board[i] != "")
                    continue;

                board[i] = oyuncu;

                bool kazanir =
                    KazananCizgi(board) != null;

                board[i] = "";

                if (kazanir)
                    return i;
            }

            return -1;
        }

        // 4 - Minimax
        private static int Minimax(
            string[] board,
            bool bilgisayar,
            int depth)
        {
            var result = KazananCizgi(board);

            if (result != null)
            {
                if (board[result[0]] == "O")
                    return 10 - depth;

                return depth - 10;
            }

            bool bosVar = false;

            foreach (string cell in board)
            {
                if (cell == "")
                    bosVar = true;
            }

            if (!bosVar)
                return 0;

            int best = bilgisayar
                ? int.MinValue
                : int.MaxValue;

            for (int i = 0; i < 9; i++)
            {
                if (board[i] != "")
                    continue;

                board[i] = bilgisayar ? "O" : "X";

                int puan = Minimax(board, !bilgisayar, depth + 1);

                board[i] = "";

                best = bilgisayar
                    ? Math.Max(best, puan)
                    : Math.Min(best, puan);
            }

            return best;
        }
    }
}