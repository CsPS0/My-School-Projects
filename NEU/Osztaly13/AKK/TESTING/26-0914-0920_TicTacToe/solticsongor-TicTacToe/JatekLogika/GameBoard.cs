namespace JatekLogika
{
    public class GameBoard
    {
        public const int Size = 3;

        string[,] matrix = new string[Size, Size];

        // 0 = X kovetkezik, 1 = O kovetkezik
        public int playerId = 0;

        public Players? FirstPlayer { get; }
        public Players? SecondPlayer { get; }

        public string Winner { get; private set; } = "";
        public bool IsTie { get; private set; }
        public bool IsGameOver => Winner != "" || IsTie;

        public string CurrentSymbol => playerId == 1 ? "O" : "X";

        public Players? CurrentPlayer
        {
            get
            {
                if (FirstPlayer == null || SecondPlayer == null) return null;
                return FirstPlayer.PlayerStep ? FirstPlayer : SecondPlayer;
            }
        }

        public GameBoard()
        {
            Reset();
        }

        public GameBoard(Players firstPlayer, Players secondPlayer) : this()
        {
            FirstPlayer = firstPlayer;
            SecondPlayer = secondPlayer;
            FirstPlayer.PlayerStep = true;
            SecondPlayer.PlayerStep = false;
        }

        public bool Move(int x, int y)
        {
            if (IsGameOver) return false;
            if (x < 0 || x >= Size || y < 0 || y >= Size) return false;
            if (matrix[x, y] != "") return false;

            matrix[x, y] = CurrentSymbol;

            Winner = CheckWinner();
            if (Winner == "" && IsFull())
            {
                IsTie = true;
            }

            if (!IsGameOver)
            {
                playerId = playerId == 0 ? 1 : 0;
                if (FirstPlayer != null && SecondPlayer != null)
                {
                    FirstPlayer.PlayerStep = !FirstPlayer.PlayerStep;
                    SecondPlayer.PlayerStep = !SecondPlayer.PlayerStep;
                }
            }
            return true;
        }

        public string GetCell(int x, int y)
        {
            return matrix[x, y];
        }

        public bool IsFull()
        {
            foreach (string cell in matrix)
            {
                if (cell == "") return false;
            }
            return true;
        }

        public string CheckWinner()
        {
            for (int i = 0; i < Size; i++)
            {
                // sor
                if (Same(matrix[i, 0], matrix[i, 1], matrix[i, 2])) return matrix[i, 0];
                // oszlop
                if (Same(matrix[0, i], matrix[1, i], matrix[2, i])) return matrix[0, i];
            }
            // atlok
            if (Same(matrix[0, 0], matrix[1, 1], matrix[2, 2])) return matrix[1, 1];
            if (Same(matrix[0, 2], matrix[1, 1], matrix[2, 0])) return matrix[1, 1];
            return "";
        }

        public Players? GetWinnerPlayer()
        {
            if (Winner == "" || FirstPlayer == null || SecondPlayer == null) return null;
            // az elso jatekos mindig X
            return Winner == "X" ? FirstPlayer : SecondPlayer;
        }

        public void Reset()
        {
            for (int i = 0; i < Size; i++)
            {
                for (int j = 0; j < Size; j++)
                {
                    matrix[i, j] = "";
                }
            }
            playerId = 0;
            Winner = "";
            IsTie = false;
            if (FirstPlayer != null && SecondPlayer != null)
            {
                FirstPlayer.PlayerStep = true;
                SecondPlayer.PlayerStep = false;
            }
        }

        static bool Same(string a, string b, string c)
        {
            return a != "" && a == b && b == c;
        }
    }
}
