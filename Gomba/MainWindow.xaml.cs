using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Gomba
{
    public partial class MainWindow : Window
    {
        Button[,] cells = new Button[8, 8];
        int px, py;
        string pieceEmoji = "";
        int mushroomsLeft = 4;
        Random rnd = new Random();

        public MainWindow()
        {
            InitializeComponent();
            InitBoard();
        }

        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            string piece = ((ComboBoxItem)PieceSelector.SelectedItem)?.Content.ToString();
            pieceEmoji = (piece ?? "").Split(' ')[0];

            SetupLevel();
        }
        private void NewGameButton_Click(object sender, RoutedEventArgs e)
        {
            SetupLevel();
        }

        void InitBoard()
        {
            Board.Children.Clear();

            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                {
                    Button b = new Button();
                    b.FontSize = 28;
                    b.Click += Cell_Click;

                    b.Background = ((x + y) % 2 == 0)
                        ? Brushes.LightGray
                        : Brushes.Blue;

                    cells[x, y] = b;
                    Board.Children.Add(b);
                }
        }

        void SetupLevel()
        {
            MenuPanel.Visibility = Visibility.Collapsed;
            Board.Visibility = Visibility.Visible;
            NewGameButton.Visibility = Visibility.Visible;
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    cells[x, y].Content = null;
            px = 0;
            py = 0;
            cells[px, py].Content = pieceEmoji;

            mushroomsLeft = 4;
            int cx = px;
            int cy = py;

            for (int i = 0; i < mushroomsLeft; i++)
            {
                List<(int x, int y)> moves = GetReachableSquares(cx, cy, pieceEmoji);
                if (moves.Count == 0)
                {
                    SetupLevel();
                    return;
                }
                (int x, int y) next;
                int guard = 0;
                do
                {
                    next = moves[rnd.Next(moves.Count)];
                    guard++;
                    if (guard > 200) break;
                } while (cells[next.x, next.y].Content != null);
                if (cells[next.x, next.y].Content != null)
                {
                    SetupLevel();
                    return;
                }
                cells[next.x, next.y].Content = "🍄";
                cx = next.x;
                cy = next.y;
            }
        }

        private List<(int x, int y)> GetReachableSquares(int x, int y, string piece)
        {
            List<(int x, int y)> list = new List<(int x, int y)>();

            if (piece == "♞")
            {
                int[,] moves = { { 1, 2 }, { 2, 1 }, { -1, 2 }, { -2, 1 }, { 1, -2 }, { 2, -1 }, { -1, -2 }, { -2, -1 } };
                for (int i = 0; i < moves.GetLength(0); i++)
                {
                    int nx = x + moves[i, 0];
                    int ny = y + moves[i, 1];
                    if (InBounds(nx, ny)) list.Add((nx, ny));
                }
                return list;
            }

            if (piece == "♚")
            {
                for (int dx = -1; dx <= 1; dx++)
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        int nx = x + dx, ny = y + dy;
                        if (InBounds(nx, ny)) list.Add((nx, ny));
                    }
                return list;
            }

            int[,] rookDirs = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
            int[,] bishopDirs = { { 1, 1 }, { 1, -1 }, { -1, 1 }, { -1, -1 } };

            if (piece == "♜" || piece == "♛")
            {
                for (int i = 0; i < rookDirs.GetLength(0); i++)
                {
                    int nx = x + rookDirs[i, 0];
                    int ny = y + rookDirs[i, 1];
                    while (InBounds(nx, ny))
                    {
                        list.Add((nx, ny));
                        nx += rookDirs[i, 0];
                        ny += rookDirs[i, 1];
                    }
                }
            }

            if (piece == "♝" || piece == "♛")
            {
                for (int i = 0; i < bishopDirs.GetLength(0); i++)
                {
                    int nx = x + bishopDirs[i, 0];
                    int ny = y + bishopDirs[i, 1];
                    while (InBounds(nx, ny))
                    {
                        list.Add((nx, ny));
                        nx += bishopDirs[i, 0];
                        ny += bishopDirs[i, 1];
                    }
                }
            }

            return list;
        }

        bool InBounds(int x, int y)
        {
            return x >= 0 && x < 8 && y >= 0 && y < 8;
        }

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            Button b = (Button)sender;

            int tx = -1, ty = -1;

            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    if (cells[x, y] == b)
                    {
                        tx = x;
                        ty = y;
                    }

            if (tx < 0) return;

            if (cells[tx, ty].Content?.ToString() != "🍄")
            {
                ShowEmoji("😢");
                return;
            }

            if (!IsValidMove(tx, ty))
            {
                ShowEmoji("😢");
                return;
            }

            ShowEmoji("😄");

            cells[px, py].Content = null;
            px = tx;
            py = ty;
            cells[px, py].Content = pieceEmoji;

            mushroomsLeft--;

            if (mushroomsLeft == 0)
            {
                ShowEmoji("🏆😄");
                MessageBox.Show("Nyertél!");
            }
        }
        bool IsValidMove(int x, int y)
        {
            int dx = Math.Abs(x - px);
            int dy = Math.Abs(y - py);

            if (pieceEmoji == "♞")
                return (dx == 1 && dy == 2) || (dx == 2 && dy == 1);

            if (pieceEmoji == "♝")
                return dx == dy && dx != 0;

            if (pieceEmoji == "♜")
                return (dx == 0 && dy != 0) || (dy == 0 && dx != 0);

            if (pieceEmoji == "♛")
                return dx == dy || dx == 0 || dy == 0;

            if (pieceEmoji == "♚")
                return dx <= 1 && dy <= 1 && !(dx == 0 && dy == 0);

            return false;
        }
        private void ShowEmoji(string emoji)
        {
            EmojiPopup.Text = emoji;
            EmojiPopup.Visibility = Visibility.Visible;

            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(800);
            timer.Tick += (s, e) =>
            {
                EmojiPopup.Visibility = Visibility.Collapsed;
                timer.Stop();
            };
            timer.Start();
        }
    }
}
