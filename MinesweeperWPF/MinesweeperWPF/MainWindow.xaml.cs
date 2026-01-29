using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace MinesweeperWPF
{
    public partial class MainWindow : Window
    {
        // === СУЩЕСТВУЮЩИЕ ПОЛЯ ===
        private int _rows = 9, _cols = 9, _mines = 10;
        private bool[,] _mineField = null!;
        private int[,] _adjacentField = null!;
        private bool[,] _revealedField = null!;
        private bool[,] _flaggedField = null!;
        private bool _gameRunning = false;
        private bool _firstClick = true;
        private int _cellsToOpen;
        private DispatcherTimer _gameTimer = null!;
        private int _secondsElapsed = 0;

        // === ДОБАВЬТЕ ЭТО ЗДЕСЬ ===
        private bool _gameEnded = false;  // Новый флаг для отслеживания окончания игры

        // Цвета для цифр
        private SolidColorBrush[] _numberColors = new SolidColorBrush[]
        {
            Brushes.Transparent,
            Brushes.Blue,
            Brushes.Green,
            Brushes.Red,
            Brushes.DarkBlue,
            Brushes.DarkRed,
            Brushes.Teal,
            Brushes.Black,
            Brushes.Gray
        };

        public MainWindow()
        {
            InitializeComponent();
            SetupNewGame();
        }

        private void SetupNewGame()
        {
            // Остановка таймера
            if (_gameTimer != null)
            {
                _gameTimer.Stop();
                _secondsElapsed = 0;
                TimerText.Text = "0";
            }

            _gameRunning = false;
            _gameEnded = false;  // Сбрасываем флаг окончания игры
            _firstClick = true;
            StatusText.Text = "ГОТОВ К ИГРЕ";
            GameFieldGrid.Children.Clear();

            // Сброс цвета статуса (ваш код уже был, я добавил обновление)
            var statusBorder = VisualTreeHelper.GetParent(StatusText) as Border;
            if (statusBorder != null)
                statusBorder.Background = Brushes.Green;  // Возвращаем зеленый цвет

            // Определение сложности
            switch (DifficultyCombo.SelectedIndex)
            {
                case 0: _rows = 9; _cols = 9; _mines = 10; break;
                case 1: _rows = 16; _cols = 16; _mines = 40; break;
                case 2: _rows = 16; _cols = 30; _mines = 99; break;
            }

            MinesCountText.Text = _mines.ToString();
            GameFieldGrid.Columns = _cols;
            _cellsToOpen = _rows * _cols - _mines;

            // Создание кнопок поля
            for (int r = 0; r < _rows; r++)
            {
                for (int c = 0; c < _cols; c++)
                {
                    Button cellBtn = new Button
                    {
                        Style = (Style)FindResource("CellButtonStyle"),
                        Tag = new System.Windows.Point(r, c),
                        IsEnabled = true  // Явно включаем кнопки
                    };

                    cellBtn.Click += CellButton_Click;
                    cellBtn.MouseRightButtonDown += CellButton_RightClick;

                    GameFieldGrid.Children.Add(cellBtn);
                }
            }

            // Инициализация массивов состояния
            _mineField = new bool[_rows, _cols];
            _adjacentField = new int[_rows, _cols];
            _revealedField = new bool[_rows, _cols];
            _flaggedField = new bool[_rows, _cols];
        }

        // === ИСПРАВЛЕННЫЙ метод CellButton_Click ===
        private void CellButton_Click(object sender, RoutedEventArgs e)
        {
            // Блокируем все клики после окончания игры
            if (_gameEnded) return;

            if (!(sender is Button btn) || !(btn.Tag is System.Windows.Point coord)) return;
            int row = (int)coord.X;
            int col = (int)coord.Y;

            if (_revealedField[row, col] || _flaggedField[row, col]) return;

            if (_firstClick)
            {
                GenerateMines(row, col);
                _gameRunning = true;  // Игра началась
            }

            if (_mineField[row, col])
            {
                // Проигрыш
                _gameRunning = false;
                _gameEnded = true;  // Устанавливаем флаг окончания игры

                btn.Content = "💥";
                btn.Background = Brushes.Red;
                btn.Foreground = Brushes.White;
                btn.FontSize = 18;

                RevealAllMines();
                DisableAllCells();  // Отключаем все клетки

                if (_gameTimer != null)
                    _gameTimer.Stop();

                StatusText.Text = "ПОРАЖЕНИЕ";

                // Меняем цвет статуса на красный
                var statusBorder = VisualTreeHelper.GetParent(StatusText) as Border;
                if (statusBorder != null)
                    statusBorder.Background = Brushes.Red;

                // Показываем сообщение
                MessageBox.Show("Вы наступили на мину! Игра окончена.", "Сапёр");
                return;
            }

            RevealCell(row, col);

            if (_cellsToOpen <= 0 && _gameRunning)
            {
                // Победа
                _gameRunning = false;
                _gameEnded = true;  // Устанавливаем флаг окончания игры

                if (_gameTimer != null)
                    _gameTimer.Stop();

                StatusText.Text = "ПОБЕДА!";

                // Меняем цвет статуса на зеленый
                var statusBorder = VisualTreeHelper.GetParent(StatusText) as Border;
                if (statusBorder != null)
                    statusBorder.Background = Brushes.Green;

                DisableAllCells();  // Отключаем все клетки

                MessageBox.Show($"Поздравляем! Вы выиграли за {_secondsElapsed} секунд.", "Сапёр");
            }
        }

        private void GenerateMines(int safeRow, int safeCol)
        {
            Random rand = new Random();
            int minesPlaced = 0;

            while (minesPlaced < _mines)
            {
                int r = rand.Next(_rows);
                int c = rand.Next(_cols);

                if (Math.Abs(r - safeRow) <= 1 && Math.Abs(c - safeCol) <= 1) continue;
                if (_mineField[r, c]) continue;

                _mineField[r, c] = true;
                minesPlaced++;
            }

            // Подсчет мин вокруг каждой клетки
            for (int r = 0; r < _rows; r++)
            {
                for (int c = 0; c < _cols; c++)
                {
                    if (_mineField[r, c]) continue;
                    int count = 0;
                    for (int dr = -1; dr <= 1; dr++)
                    {
                        for (int dc = -1; dc <= 1; dc++)
                        {
                            int nr = r + dr, nc = c + dc;
                            if (nr >= 0 && nr < _rows && nc >= 0 && nc < _cols && _mineField[nr, nc])
                                count++;
                        }
                    }
                    _adjacentField[r, c] = count;
                }
            }

            _firstClick = false;
            StatusText.Text = "ИГРА ИДЁТ";

            // Запуск таймера
            _gameTimer = new DispatcherTimer();
            _gameTimer.Interval = TimeSpan.FromSeconds(1);
            _gameTimer.Tick += (s, e) =>
            {
                _secondsElapsed++;
                TimerText.Text = _secondsElapsed.ToString();
            };
            _gameTimer.Start();
        }

        private void RevealCell(int row, int col)
        {
            if (row < 0 || row >= _rows || col < 0 || col >= _cols) return;
            if (_revealedField[row, col] || _flaggedField[row, col]) return;

            _revealedField[row, col] = true;
            _cellsToOpen--;

            Button btn = GameFieldGrid.Children[row * _cols + col] as Button;
            if (btn == null) return;

            btn.Background = Brushes.LightGray;
            btn.BorderBrush = Brushes.DarkGray;

            if (_adjacentField[row, col] > 0)
            {
                btn.Content = _adjacentField[row, col].ToString();
                btn.Foreground = _numberColors[_adjacentField[row, col]];
            }
            else
            {
                btn.Content = "";
                // Рекурсивное открытие соседей
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        if (dr == 0 && dc == 0) continue;
                        RevealCell(row + dr, col + dc);
                    }
                }
            }
        }

        private void CellButton_RightClick(object sender, MouseButtonEventArgs e)
        {
            // Блокируем правые клики после окончания игры
            if (!_gameRunning || _gameEnded) return;

            if (!(sender is Button btn) || !(btn.Tag is System.Windows.Point coord)) return;

            int row = (int)coord.X;
            int col = (int)coord.Y;
            if (_revealedField[row, col]) return;

            if (!_flaggedField[row, col])
            {
                // Ставим флаг
                _flaggedField[row, col] = true;
                btn.Content = "🚩";
                btn.Foreground = Brushes.Red;
                int currentMines = int.Parse(MinesCountText.Text) - 1;
                MinesCountText.Text = currentMines.ToString();

                // Проверяем победу через флаги (опционально)
                CheckWinByFlags();
            }
            else
            {
                // Убираем флаг
                _flaggedField[row, col] = false;
                btn.Content = "";
                int currentMines = int.Parse(MinesCountText.Text) + 1;
                MinesCountText.Text = currentMines.ToString();
            }

            e.Handled = true;
        }

        // === НОВЫЙ метод для отключения всех клеток ===
        private void DisableAllCells()
        {
            foreach (var child in GameFieldGrid.Children)
            {
                if (child is Button btn)
                {
                    btn.IsEnabled = false;
                }
            }
        }

        // === НОВЫЙ метод для проверки победы через флаги ===
        private void CheckWinByFlags()
        {
            if (!_gameRunning || _gameEnded) return;

            bool allMinesFlagged = true;
            for (int r = 0; r < _rows; r++)
            {
                for (int c = 0; c < _cols; c++)
                {
                    if (_mineField[r, c] && !_flaggedField[r, c])
                    {
                        allMinesFlagged = false;
                        break;
                    }
                }
                if (!allMinesFlagged) break;
            }

            if (allMinesFlagged)
            {
                // Все мины отмечены флагами
                _gameRunning = false;
                _gameEnded = true;

                if (_gameTimer != null)
                    _gameTimer.Stop();

                StatusText.Text = "ПОБЕДА!";

                var statusBorder = VisualTreeHelper.GetParent(StatusText) as Border;
                if (statusBorder != null)
                    statusBorder.Background = Brushes.Green;

                DisableAllCells();

                MessageBox.Show($"Отличная работа! Все мины найдены за {_secondsElapsed} секунд.", "Сапёр");
            }
        }

        private void RevealAllMines()
        {
            for (int r = 0; r < _rows; r++)
            {
                for (int c = 0; c < _cols; c++)
                {
                    if (_mineField[r, c] && !_flaggedField[r, c])
                    {
                        Button btn = GameFieldGrid.Children[r * _cols + c] as Button;
                        if (btn != null)
                        {
                            btn.Content = "💣";
                            btn.Background = Brushes.LightPink;
                            btn.Foreground = Brushes.DarkRed;
                        }
                    }
                    else if (!_mineField[r, c] && _flaggedField[r, c])
                    {
                        // Показать неверно поставленные флаги
                        Button btn = GameFieldGrid.Children[r * _cols + c] as Button;
                        if (btn != null)
                        {
                            btn.Content = "❌";
                            btn.Background = Brushes.LightYellow;
                            btn.Foreground = Brushes.DarkRed;
                        }
                    }
                }
            }
        }

        // === Обработчики событий ===
        private void NewGameBtn_Click(object sender, RoutedEventArgs e)
        {
            SetupNewGame();
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "🎮 ПРАВИЛА ИГРЫ:\n\n" +
                "• Левый клик - открыть клетку\n" +
                "• Правый клик - поставить/убрать флаг\n" +
                "• Цифра показывает количество мин вокруг\n" +
                "• Откройте все безопасные клетки, чтобы победить!\n\n" +
                "💡 СОВЕТЫ:\n" +
                "• Начните с углов - там обычно безопаснее\n" +
                "• Используйте логику, а не угадывайте",
                "❓ Помощь по игре");
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}