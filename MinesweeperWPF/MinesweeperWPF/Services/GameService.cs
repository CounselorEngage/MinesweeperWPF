using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using MinesweeperWPF.Models;

namespace MinesweeperWPF.Services
{
    public class GameService
    {
        private Random _random = new Random();
        private Cell[,]? _cells;
        private bool _isFirstClick = true;
        private int _minesCount;
        private int _flagsPlaced;
        private int _cellsRevealed;
        private int _totalSafeCells;

        public ObservableCollection<ObservableCollection<Cell>>? GameBoard { get; private set; }
        public GameState State { get; private set; } = GameState.NotStarted;
        public int MinesCount => _minesCount;
        public int FlagsPlaced => _flagsPlaced;
        public int CellsRemaining => _totalSafeCells - _cellsRevealed;

        public event System.Action? GameStarted;
        public event System.Action<bool>? GameEnded;
        public event System.Action? BoardUpdated;

        public enum GameState
        {
            NotStarted,
            InProgress,
            Won,
            Lost
        }

        public void InitializeGame(DifficultySettings settings)
        {
            var rows = settings.Rows;
            var columns = settings.Columns;

            _cells = new Cell[rows, columns];
            GameBoard = new ObservableCollection<ObservableCollection<Cell>>();

            for (int row = 0; row < rows; row++)
            {
                var rowCollection = new ObservableCollection<Cell>();
                for (int col = 0; col < columns; col++)
                {
                    var cell = new Cell(row, col);
                    _cells[row, col] = cell;
                    rowCollection.Add(cell);
                }
                GameBoard.Add(rowCollection);
            }

            _minesCount = settings.Mines;
            _totalSafeCells = rows * columns - _minesCount;
            _isFirstClick = true;
            _flagsPlaced = 0;
            _cellsRevealed = 0;
            State = GameState.NotStarted;
        }

        public void PlaceMines(int safeRow, int safeColumn)
        {
            if (_cells == null) return;

            int minesPlaced = 0;
            int rows = _cells.GetLength(0);
            int columns = _cells.GetLength(1);

            var safeCells = GetNeighbors(safeRow, safeColumn);
            safeCells.Add(Tuple.Create(safeRow, safeColumn));

            while (minesPlaced < _minesCount)
            {
                int row = _random.Next(rows);
                int col = _random.Next(columns);

                if (safeCells.Contains(Tuple.Create(row, col))) continue;

                if (!_cells[row, col].IsMine)
                {
                    _cells[row, col].IsMine = true;
                    minesPlaced++;
                }
            }

            CalculateAdjacentMines();
        }

        private void CalculateAdjacentMines()
        {
            if (_cells == null) return;

            int rows = _cells.GetLength(0);
            int columns = _cells.GetLength(1);

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    if (!_cells[row, col].IsMine)
                    {
                        _cells[row, col].AdjacentMines = CountAdjacentMines(row, col);
                    }
                }
            }
        }

        private int CountAdjacentMines(int row, int col)
        {
            if (_cells == null) return 0;

            int count = 0;
            for (int r = System.Math.Max(0, row - 1); r <= System.Math.Min(_cells.GetLength(0) - 1, row + 1); r++)
            {
                for (int c = System.Math.Max(0, col - 1); c <= System.Math.Min(_cells.GetLength(1) - 1, col + 1); c++)
                {
                    if (r == row && c == col) continue;
                    if (_cells[r, c].IsMine) count++;
                }
            }
            return count;
        }

        public void RevealCell(int row, int col)
        {
            if (_cells == null || State == GameState.Won || State == GameState.Lost) return;

            var cell = _cells[row, col];

            if (cell.IsRevealed || cell.IsFlagged) return;

            if (_isFirstClick)
            {
                StartGame(row, col);
                _isFirstClick = false;
            }

            if (cell.IsMine)
            {
                cell.IsRevealed = true;
                RevealAllMines();
                State = GameState.Lost;
                GameEnded?.Invoke(false);
                return;
            }

            RevealCellRecursive(row, col);
            BoardUpdated?.Invoke();

            if (_cellsRevealed >= _totalSafeCells)
            {
                State = GameState.Won;
                GameEnded?.Invoke(true);
            }
        }

        private void RevealCellRecursive(int row, int col)
        {
            if (_cells == null) return;

            var cell = _cells[row, col];

            if (cell.IsRevealed || cell.IsFlagged || cell.IsQuestion) return;

            cell.IsRevealed = true;
            _cellsRevealed++;

            if (cell.AdjacentMines == 0)
            {
                var neighbors = GetNeighbors(row, col);
                foreach (var neighbor in neighbors)
                {
                    RevealCellRecursive(neighbor.Item1, neighbor.Item2);
                }
            }
        }

        public void ToggleFlag(int row, int col)
        {
            if (_cells == null || _cells[row, col].IsRevealed) return;

            var cell = _cells[row, col];

            if (!cell.IsFlagged && !cell.IsQuestion && _flagsPlaced < _minesCount)
            {
                cell.IsFlagged = true;
                cell.IsQuestion = false;
                _flagsPlaced++;
            }
            else if (cell.IsFlagged)
            {
                cell.IsFlagged = false;
                cell.IsQuestion = true;
                _flagsPlaced--;
            }
            else if (cell.IsQuestion)
            {
                cell.IsQuestion = false;
            }

            BoardUpdated?.Invoke();
        }

        private List<Tuple<int, int>> GetNeighbors(int row, int col)
        {
            var neighbors = new List<Tuple<int, int>>();

            if (_cells == null) return neighbors;

            for (int r = System.Math.Max(0, row - 1); r <= System.Math.Min(_cells.GetLength(0) - 1, row + 1); r++)
            {
                for (int c = System.Math.Max(0, col - 1); c <= System.Math.Min(_cells.GetLength(1) - 1, col + 1); c++)
                {
                    if (r == row && c == col) continue;
                    neighbors.Add(Tuple.Create(r, c));
                }
            }
            return neighbors;
        }

        private void StartGame(int firstRow, int firstCol)
        {
            State = GameState.InProgress;
            PlaceMines(firstRow, firstCol);
            GameStarted?.Invoke();
        }

        private void RevealAllMines()
        {
            if (_cells == null) return;

            int rows = _cells.GetLength(0);
            int columns = _cells.GetLength(1);

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    if (_cells[row, col].IsMine)
                    {
                        _cells[row, col].IsRevealed = true;
                    }
                }
            }
            BoardUpdated?.Invoke();
        }

        public void RevealAdjacentCells(int row, int col)
        {
            if (_cells == null) return;

            var cell = _cells[row, col];
            if (!cell.IsRevealed || cell.AdjacentMines == 0) return;

            var neighbors = GetNeighbors(row, col);
            int flagCount = 0;
            foreach (var neighbor in neighbors)
            {
                if (_cells[neighbor.Item1, neighbor.Item2].IsFlagged)
                    flagCount++;
            }

            if (flagCount == cell.AdjacentMines)
            {
                foreach (var neighbor in neighbors)
                {
                    if (!_cells[neighbor.Item1, neighbor.Item2].IsFlagged &&
                        !_cells[neighbor.Item1, neighbor.Item2].IsQuestion)
                    {
                        RevealCell(neighbor.Item1, neighbor.Item2);
                    }
                }
            }
        }
    }
}