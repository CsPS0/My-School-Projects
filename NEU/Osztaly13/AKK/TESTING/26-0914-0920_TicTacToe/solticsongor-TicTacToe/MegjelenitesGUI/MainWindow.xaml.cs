using System.IO;
using System.Windows;
using System.Windows.Controls;
using JatekLogika;

namespace MegjelenitesGUI
{
    public partial class MainWindow : Window
    {
        GameBoard? board;
        readonly Button[,] cells = new Button[GameBoard.Size, GameBoard.Size];

        public MainWindow()
        {
            InitializeComponent();

            for (int i = 0; i < GameBoard.Size; i++)
            {
                for (int j = 0; j < GameBoard.Size; j++)
                {
                    var cell = new Button { FontSize = 48, Tag = (i, j), IsEnabled = false };
                    cell.Click += Cell_Click;
                    cells[i, j] = cell;
                    BoardGrid.Children.Add(cell);
                }
            }

            string path = Path.Combine(AppContext.BaseDirectory, "players.csv");
            if (File.Exists(path))
            {
                List<Players> players = Players.LoadFromFile(path);
                FirstPlayerBox.ItemsSource = players;
                SecondPlayerBox.ItemsSource = players;
                if (players.Count >= 2)
                {
                    FirstPlayerBox.SelectedIndex = 0;
                    SecondPlayerBox.SelectedIndex = 1;
                }
                StatusText.Text = "Válassz két játékost, majd Új játék!";
            }
            else
            {
                StatusText.Text = "Nem található a players.csv!";
                NewGameButton.IsEnabled = false;
            }
        }

        void NewGame_Click(object sender, RoutedEventArgs e)
        {
            if (FirstPlayerBox.SelectedItem is not Players first || SecondPlayerBox.SelectedItem is not Players second)
            {
                StatusText.Text = "Válassz két játékost!";
                return;
            }
            if (first == second)
            {
                StatusText.Text = "Két különböző játékos kell!";
                return;
            }

            board = new GameBoard(first, second);
            foreach (Button cell in cells)
            {
                cell.Content = "";
                cell.IsEnabled = true;
            }
            UpdateStatus();
        }

        void Cell_Click(object sender, RoutedEventArgs e)
        {
            if (board == null) return;
            var button = (Button)sender;
            var (x, y) = ((int, int))button.Tag;

            if (board.Move(x, y))
            {
                button.Content = board.GetCell(x, y);
                UpdateStatus();
            }
        }

        void UpdateStatus()
        {
            if (board == null) return;
            if (board.IsGameOver)
            {
                foreach (Button cell in cells) cell.IsEnabled = false;
                StatusText.Text = board.IsTie
                    ? "Döntetlen!"
                    : $"{board.GetWinnerPlayer()!.CharacterName} ({board.Winner}) nyert!";
            }
            else
            {
                StatusText.Text = $"{board.CurrentPlayer!.CharacterName} ({board.CurrentSymbol}) következik";
            }
        }
    }
}
