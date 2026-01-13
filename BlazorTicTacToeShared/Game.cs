namespace BlazorTicTacToeShared
{
    public class Game
    {
        private const int TicTacToeBoardSize = 5;
        private const int WinStreak = 5;
        public string? PlayerXId { get; set; }
        public string? PlayerOId { get; set; }
        public string? CurrentPlayerId { get; set; }
        public string CurrentPlayerSymbol => CurrentPlayerId == PlayerXId ? "X" : "O";
        public bool GameStarted { get; set; } = false;
        public bool GameOver { get; set; } = false;
        public bool IsDraw { get; set; } = false;
        public string Winner { get; set; } = string.Empty;
        public List<List<string>> Board { get; set; } = new List<List<string>>(TicTacToeBoardSize);
        public Game()
        {
            InitializeBoard();
        }
        public void StartGame()
        {
            CurrentPlayerId = PlayerXId;
            GameStarted = true;
            GameOver = false;
            Winner = string.Empty;
            IsDraw = false;
            InitializeBoard();
        }
        private void InitializeBoard()
        {
            Board.Clear();
            for (int i = 0; i < TicTacToeBoardSize; i++)
            {
                var row = new List<string>(TicTacToeBoardSize);
                for (int j = 0; j < TicTacToeBoardSize; j++)
                {
                    row.Add(string.Empty);
                }
                Board.Add(row);
            }
        }
        public void TogglePlayer()
        {
            CurrentPlayerId = CurrentPlayerId == PlayerXId ? PlayerOId : PlayerXId;
        }
        public bool MakeMove(int row, int col, string playerId)
        {
            if (playerId != CurrentPlayerId || row < 0 || row >= TicTacToeBoardSize || col < 0 || col >= TicTacToeBoardSize || Board[row][col] != String.Empty)
            {
                return false;
            }
            Board[row][col] = CurrentPlayerSymbol;
            TogglePlayer();
            return true;
        }
        public string CheckWinner()
        {
            // Check rows
            for (int i = 0; i < TicTacToeBoardSize; i++)
            {
                for (int start = 0; start <= TicTacToeBoardSize - WinStreak; start++)
                {
                    string sym = Board[i][start];
                    if (string.IsNullOrEmpty(sym)) continue;
                    bool allSame = true;
                    for (int k = 1; k < WinStreak; k++)
                    {
                        if (Board[i][start + k] != sym)
                        {
                            allSame = false;
                            break;
                        }
                    }
                    if (allSame) return sym;
                }
            }

            // Check columns
            for (int i = 0; i < TicTacToeBoardSize; i++)
            {
                for (int start = 0; start <= TicTacToeBoardSize - WinStreak; start++)
                {
                    string sym = Board[start][i];
                    if (string.IsNullOrEmpty(sym)) continue;
                    bool allSame = true;
                    for (int k = 1; k < WinStreak; k++)
                    {
                        if (Board[start + k][i] != sym)
                        {
                            allSame = false;
                            break;
                        }
                    }
                    if (allSame) return sym;
                }
            }

            // Check main diagonals (\)
            for (int startRow = 0; startRow <= TicTacToeBoardSize - WinStreak; startRow++)
            {
                for (int startCol = 0; startCol <= TicTacToeBoardSize - WinStreak; startCol++)
                {
                    string sym = Board[startRow][startCol];
                    if (string.IsNullOrEmpty(sym)) continue;
                    bool allSame = true;
                    for (int k = 1; k < WinStreak; k++)
                    {
                        if (Board[startRow + k][startCol + k] != sym)
                        {
                            allSame = false;
                            break;
                        }
                    }
                    if (allSame) return sym;
                }
            }

            // Check anti-diagonals (/)
            for (int startRow = 0; startRow <= TicTacToeBoardSize - WinStreak; startRow++)
            {
                for (int startCol = WinStreak - 1; startCol < TicTacToeBoardSize; startCol++)
                {
                    string sym = Board[startRow][startCol];
                    if (string.IsNullOrEmpty(sym)) continue;
                    bool allSame = true;
                    for (int k = 1; k < WinStreak; k++)
                    {
                        if (Board[startRow + k][startCol - k] != sym)
                        {
                            allSame = false;
                            break;
                        }
                    }
                    if (allSame) return sym;
                }
            }

            return string.Empty;
        }
        public bool CheckDraw()
        {
            return IsDraw = Board.All(row => row.All(cell => !string.IsNullOrEmpty(cell)));
        }
    }
}