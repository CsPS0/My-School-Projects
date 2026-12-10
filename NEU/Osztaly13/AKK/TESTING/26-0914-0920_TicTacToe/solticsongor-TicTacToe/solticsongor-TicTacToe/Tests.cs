using JatekLogika;

namespace solticsongor_TicTacToe
{
    public class Tests
    {
        GameBoard board = null!;

        [SetUp]
        public void Setup()
        {
            board = new GameBoard();
        }

        // tobb lepes egymas utan, felvaltva X es O
        void Moves(params (int x, int y)[] moves)
        {
            foreach (var (x, y) in moves)
            {
                Assert.That(board.Move(x, y), Is.True, $"A(z) ({x},{y}) lépésnek sikeresnek kellett volna lennie!");
            }
        }

        [Test]
        public void StartingPointValueCheck()
        {
            //Players shoot = new Players();
            GameBoard board = new GameBoard();
            Assert.That(board.Move(0, 1), Is.True);
            Assert.That(board.Move(0, 1), Is.False);
        }

        [Test]
        public void EmptyBoardAtStart()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    Assert.That(board.GetCell(i, j), Is.EqualTo(""), "Kezdetben minden mezőnek üresnek kell lennie!");
            Assert.That(board.IsGameOver, Is.False);
            Assert.That(board.Winner, Is.EqualTo(""));
        }

        [Test]
        public void FirstPlayerIsX()
        {
            Assert.That(board.CurrentSymbol, Is.EqualTo("X"));
            board.Move(1, 1);
            Assert.That(board.GetCell(1, 1), Is.EqualTo("X"), "Az első lépés jele X kell legyen!");
        }

        [Test]
        public void IsSecondPlayerRoundComes()
        {
            board.Move(0, 0);
            Assert.That(board.playerId, Is.EqualTo(1), "Az első lépés után a második játékos jön!");
            Assert.That(board.CurrentSymbol, Is.EqualTo("O"));

            board.Move(1, 1);
            Assert.That(board.GetCell(1, 1), Is.EqualTo("O"), "A második lépés jele O kell legyen!");
            Assert.That(board.CurrentSymbol, Is.EqualTo("X"), "Az O lépése után újra X jön!");
        }

        [Test]
        public void OccupiedCellDoesNotChangeTurn()
        {
            board.Move(0, 0);
            Assert.That(board.Move(0, 0), Is.False, "Foglalt mezőre nem lehet lépni!");
            Assert.That(board.GetCell(0, 0), Is.EqualTo("X"), "A foglalt mező tartalma nem változhat!");
            Assert.That(board.CurrentSymbol, Is.EqualTo("O"), "Sikertelen lépés után nem változhat a soron következő!");
        }

        [TestCase(-1, 0)]
        [TestCase(0, -1)]
        [TestCase(3, 0)]
        [TestCase(0, 3)]
        public void MoveOutsideBoardIsRejected(int x, int y)
        {
            Assert.That(board.Move(x, y), Is.False, "Táblán kívüli lépés nem lehet sikeres!");
            Assert.That(board.CurrentSymbol, Is.EqualTo("X"));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void WinInRow(int row)
        {
            int other = row == 0 ? 1 : 0;
            Moves((row, 0), (other, 0), (row, 1), (other, 1), (row, 2));
            Assert.That(board.Winner, Is.EqualTo("X"), $"Vízszintes ({row}. sor) győzelmet nem ismert fel!");
            Assert.That(board.IsGameOver, Is.True);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void WinInColumn(int col)
        {
            int other = col == 0 ? 1 : 0;
            Moves((0, col), (0, other), (1, col), (1, other), (2, col));
            Assert.That(board.Winner, Is.EqualTo("X"), $"Függőleges ({col}. oszlop) győzelmet nem ismert fel!");
        }

        [Test]
        public void WinInMainDiagonal()
        {
            Moves((0, 0), (0, 1), (1, 1), (0, 2), (2, 2));
            Assert.That(board.Winner, Is.EqualTo("X"), "Átlós győzelmet nem ismert fel!");
        }

        [Test]
        public void WinInAntiDiagonal()
        {
            Moves((0, 2), (0, 0), (1, 1), (0, 1), (2, 0));
            Assert.That(board.Winner, Is.EqualTo("X"), "Mellékátlós győzelmet nem ismert fel!");
        }

        [Test]
        public void IsGameWon()
        {
            // O nyer a kozepso oszloppal
            Moves((0, 0), (0, 1), (2, 2), (1, 1), (1, 0), (2, 1));
            Assert.That(board.Winner, Is.EqualTo("O"), "Az O győzelmét nem ismerte fel!");
            Assert.That(board.IsGameOver, Is.True);
            Assert.That(board.IsTie, Is.False);
        }

        [Test]
        public void NoWinnerWithMixedLine()
        {
            Moves((0, 0), (0, 1), (0, 2));
            Assert.That(board.Winner, Is.EqualTo(""), "Vegyes jelekkel teli sor nem győzelem!");
            Assert.That(board.IsGameOver, Is.False);
        }

        [Test]
        public void NoMoveAfterGameOver()
        {
            Moves((0, 0), (1, 0), (0, 1), (1, 1), (0, 2));
            Assert.That(board.Move(2, 2), Is.False, "Játék vége után nem lehet lépni!");
            Assert.That(board.GetCell(2, 2), Is.EqualTo(""));
        }

        [Test]
        public void IsGameTie()
        {
            // X O X
            // X O O
            // O X X
            Moves((0, 0), (0, 1), (0, 2), (1, 1), (1, 0), (1, 2), (2, 1), (2, 0), (2, 2));
            Assert.That(board.IsFull(), Is.True);
            Assert.That(board.Winner, Is.EqualTo(""), "Döntetlennél nincs nyertes!");
            Assert.That(board.IsTie, Is.True, "A döntetlent nem ismerte fel!");
            Assert.That(board.IsGameOver, Is.True);
        }

        [Test]
        public void WinOnLastMoveIsNotTie()
        {
            // X O X
            // O X O
            // O X X  <- az utolso (9.) lepes atlot zar
            Moves((0, 0), (0, 1), (0, 2), (1, 0), (1, 1), (1, 2), (2, 1), (2, 0), (2, 2));
            Assert.That(board.Winner, Is.EqualTo("X"), "Az utolsó lépéssel elért győzelem győzelem!");
            Assert.That(board.IsTie, Is.False, "Győzelem esetén nem lehet döntetlen!");
        }

        [Test]
        public void ResetClearsBoard()
        {
            Moves((0, 0), (1, 0), (0, 1), (1, 1), (0, 2));
            board.Reset();
            Assert.That(board.IsGameOver, Is.False);
            Assert.That(board.GetCell(0, 0), Is.EqualTo(""));
            Assert.That(board.CurrentSymbol, Is.EqualTo("X"), "Újrakezdésnél X kezd!");
        }

        [Test]
        public void WhatIsTheNameOfTheTwoPlayers()
        {
            var players = Players.LoadFromLines(new[] { "turn;name", "1;Anita Job", "2;Barry Cade", "3;Chris P. Bacon" });
            var game = new GameBoard(players[0], players[1]);

            Assert.That(game.FirstPlayer!.CharacterName, Is.EqualTo("Anita Job"));
            Assert.That(game.SecondPlayer!.CharacterName, Is.EqualTo("Barry Cade"));
        }

        [Test]
        public void PlayerStepFollowsMoves()
        {
            var first = new Players(1, "Anita Job");
            var second = new Players(2, "Barry Cade");
            var game = new GameBoard(first, second);

            Assert.That(first.PlayerStep, Is.True, "Az első játékos kezd!");
            Assert.That(second.PlayerStep, Is.False);
            Assert.That(game.CurrentPlayer, Is.SameAs(first));

            game.Move(0, 0);

            Assert.That(first.PlayerStep, Is.False);
            Assert.That(second.PlayerStep, Is.True, "Lépés után a második játékos jön!");
            Assert.That(game.CurrentPlayer, Is.SameAs(second));
        }

        [Test]
        public void WinnerPlayerName()
        {
            var game = new GameBoard(new Players(1, "Anita Job"), new Players(2, "Barry Cade"));
            game.Move(0, 0); game.Move(1, 0); game.Move(0, 1); game.Move(1, 1); game.Move(0, 2);
            Assert.That(game.GetWinnerPlayer()!.CharacterName, Is.EqualTo("Anita Job"));
        }

        [Test]
        public void PlayerFromCsvLine()
        {
            var player = new Players("7;Gladys Eeya");
            Assert.That(player.PlayerTurn, Is.EqualTo(7));
            Assert.That(player.CharacterName, Is.EqualTo("Gladys Eeya"));
            Assert.That(player.PlayerStep, Is.False);
        }

        [TestCase("turn;name")]
        [TestCase("abc")]
        [TestCase("5;")]
        public void InvalidCsvLineThrows(string line)
        {
            Assert.That(() => new Players(line), Throws.TypeOf<FormatException>());
        }

        [Test]
        public void EmptyNameThrows()
        {
            Assert.That(() => new Players(1, " "), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        public void LoaderSkipsHeaderAndEmptyLines()
        {
            var players = Players.LoadFromLines(new[] { "turn;name", "1;Anita Job", "", "  ", "2;Barry Cade" });
            Assert.That(players, Has.Count.EqualTo(2));
            Assert.That(players.Select(p => p.PlayerTurn), Is.EqualTo(new[] { 1, 2 }));
        }

        [Test]
        public void LoadFromFile()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllLines(path, new[] { "turn;name", "1;Anita Job", "2;Barry Cade" });
                var players = Players.LoadFromFile(path);
                Assert.That(players.Select(p => p.CharacterName), Is.EqualTo(new[] { "Anita Job", "Barry Cade" }));
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
