using JatekLogika;

namespace MegjelenitesKonzol
{
    internal static class Program
    {
        static int Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string path =Path.Combine(AppContext.BaseDirectory, "players.csv");
            if (!File.Exists(path))
            {
                Console.WriteLine($"Nem található a players.csv: {path}");
                return 1;
            }

            List<Players> players = Players.LoadFromFile(path);
            if (players.Count < 2)
            {
                Console.WriteLine("Legalább két játékos kell a players.csv-ben.");
                return 1;
            }

            Console.WriteLine("=== TicTacToe ===");
            foreach (Players p in players)
            {
                Console.WriteLine($"  {p}");
            }

            Players? first = ChoosePlayer(players, "Az első játékos (X) sorszáma: ", null);
            if (first == null) return 0;
            Players? second = ChoosePlayer(players, "A második játékos (O) sorszáma: ", first);
            if (second == null) return 0;

            var board = new GameBoard(first, second);

            while (!board.IsGameOver)
            {
                PrintBoard(board);
                Players current = board.CurrentPlayer!;
                Console.Write($"{current.CharacterName} ({board.CurrentSymbol}) lép - sor és oszlop (1-3), pl. 2 3: ");
                string? input = Console.ReadLine();
                if (input == null) return 0;

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2 || !int.TryParse(parts[0], out int row) || !int.TryParse(parts[1], out int col))
                {
                    Console.WriteLine("Hibás formátum!");
                    continue;
                }

                if (!board.Move(row - 1, col - 1))
                {
                    Console.WriteLine("Foglalt vagy érvénytelen mező!");
                }
            }

            PrintBoard(board);
            if (board.IsTie)
            {
                Console.WriteLine("Döntetlen!");
            }
            else
            {
                Console.WriteLine($"{board.GetWinnerPlayer()!.CharacterName} ({board.Winner}) nyert!");
            }
            return 0;
        }

        static Players? ChoosePlayer(List<Players> players, string question, Players? taken)
        {
            while (true)
            {
                Console.Write(question);
                string? input = Console.ReadLine();
                if (input == null) return null;

                Players? found = int.TryParse(input.Trim(), out int turn)
                    ? players.FirstOrDefault(p => p.PlayerTurn == turn)
                    : null;

                if (found == null)
                {
                    Console.WriteLine("Nincs ilyen játékos!");
                }
                else if (found == taken)
                {
                    Console.WriteLine("Ezt a játékost már kiválasztották!");
                }
                else
                {
                    return found;
                }
            }
        }

        static void PrintBoard(GameBoard board)
        {
            Console.WriteLine();
            for (int i = 0; i < GameBoard.Size; i++)
            {
                var cells = new string[GameBoard.Size];
                for (int j = 0; j < GameBoard.Size; j++)
                {
                    string cell = board.GetCell(i, j);
                    cells[j] = cell == "" ? " " : cell;
                }
                Console.WriteLine(" " + string.Join(" | ", cells));
                if (i < GameBoard.Size - 1) Console.WriteLine("---+---+---");
            }
            Console.WriteLine();
        }
    }
}
