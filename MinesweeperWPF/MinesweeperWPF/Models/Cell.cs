using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MinesweeperWPF.Models
{
    public class Cell : INotifyPropertyChanged
    {
        private bool _isMine;
        private bool _isRevealed;
        private bool _isFlagged;
        private bool _isQuestion;
        private int _adjacentMines;
        private int _row;
        private int _column;

        public bool IsMine
        {
            get => _isMine;
            set => SetField(ref _isMine, value);
        }

        public bool IsRevealed
        {
            get => _isRevealed;
            set => SetField(ref _isRevealed, value);
        }

        public bool IsFlagged
        {
            get => _isFlagged;
            set => SetField(ref _isFlagged, value);
        }

        public bool IsQuestion
        {
            get => _isQuestion;
            set => SetField(ref _isQuestion, value);
        }

        public int AdjacentMines
        {
            get => _adjacentMines;
            set => SetField(ref _adjacentMines, value);
        }

        public int Row
        {
            get => _row;
            set => SetField(ref _row, value);
        }

        public int Column
        {
            get => _column;
            set => SetField(ref _column, value);
        }

        public string DisplayText
        {
            get
            {
                if (!IsRevealed)
                {
                    if (IsFlagged) return "🚩";
                    if (IsQuestion) return "?";
                    return "";
                }

                if (IsMine) return "💣";
                if (AdjacentMines > 0) return AdjacentMines.ToString();
                return "";
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);

            // Обновляем DisplayText при изменении свойств
            if (propertyName != nameof(DisplayText))
                OnPropertyChanged(nameof(DisplayText));

            return true;
        }

        public Cell(int row, int column)
        {
            Row = row;
            Column = column;
        }
    }
}