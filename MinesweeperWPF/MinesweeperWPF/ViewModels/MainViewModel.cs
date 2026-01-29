using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MinesweeperWPF.Models;
using MinesweeperWPF.Services;

namespace MinesweeperWPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly GameService _gameService;
        private DifficultySettings _currentDifficulty;
        private string _gameStatus = "Готов к игре";
        private int _timeElapsed;
        private System.Timers.Timer? _gameTimer;

        public ObservableCollection<ObservableCollection<Cell>>? GameBoard => _gameService.GameBoard;

        public string GameStatus
        {
            get => _gameStatus;
            set => SetField(ref _gameStatus, value);
        }

        public int TimeElapsed
        {
            get => _timeElapsed;
            set => SetField(ref _timeElapsed, value);
        }

        public int MinesRemaining => _gameService.MinesCount - _gameService.FlagsPlaced;
        public int CellsRemaining => _gameService.CellsRemaining;

        public ICommand CellLeftClickCommand { get; }
        public ICommand CellRightClickCommand { get; }
        public ICommand NewGameCommand { get; }

        public List<GameDifficulty> Difficulties { get; } = new List<GameDifficulty>
        {
            GameDifficulty.Beginner,
            GameDifficulty.Intermediate,
            GameDifficulty.Expert
        };

        public GameDifficulty SelectedDifficulty
        {
            get => _currentDifficulty.Name switch
            {
                "Новичок" => GameDifficulty.Beginner,
                "Средний" => GameDifficulty.Intermediate,
                "Эксперт" => GameDifficulty.Expert,
                _ => GameDifficulty.Beginner
            };
            set
            {
                _currentDifficulty = DifficultySettings.GetSettings(value);
                OnPropertyChanged(nameof(SelectedDifficulty));
                StartNewGame();
            }
        }

        public MainViewModel()
        {
            _gameService = new GameService();
            _currentDifficulty = DifficultySettings.GetSettings(GameDifficulty.Beginner);

            _gameService.InitializeGame(_currentDifficulty);

            _gameService.GameStarted += OnGameStarted;
            _gameService.GameEnded += OnGameEnded;
            _gameService.BoardUpdated += OnBoardUpdated;

            CellLeftClickCommand = new RelayCommand<Tuple<int, int>>(OnCellLeftClick);
            CellRightClickCommand = new RelayCommand<Tuple<int, int>>(OnCellRightClick);
            NewGameCommand = new RelayCommand(StartNewGame);
        }

        private void OnCellLeftClick(Tuple<int, int> coordinates)
        {
            _gameService.RevealCell(coordinates.Item1, coordinates.Item2);
        }

        private void OnCellRightClick(Tuple<int, int> coordinates)
        {
            _gameService.ToggleFlag(coordinates.Item1, coordinates.Item2);
            OnPropertyChanged(nameof(MinesRemaining));
        }

        private void StartNewGame()
        {
            StopTimer();
            TimeElapsed = 0;

            _gameService.InitializeGame(_currentDifficulty);
            GameStatus = "Готов к игре";

            OnPropertyChanged(nameof(GameBoard));
            OnPropertyChanged(nameof(MinesRemaining));
            OnPropertyChanged(nameof(CellsRemaining));
        }

        private void OnGameStarted()
        {
            GameStatus = "Игра идёт";
            StartTimer();
            OnPropertyChanged(nameof(MinesRemaining));
        }

        private void OnGameEnded(bool isWin)
        {
            StopTimer();
            GameStatus = isWin ? "Победа!" : "Поражение!";
        }

        private void OnBoardUpdated()
        {
            OnPropertyChanged(nameof(MinesRemaining));
            OnPropertyChanged(nameof(CellsRemaining));
        }

        private void StartTimer()
        {
            _gameTimer = new System.Timers.Timer(1000);
            _gameTimer.Elapsed += (s, e) => TimeElapsed++;
            _gameTimer.Start();
        }

        private void StopTimer()
        {
            _gameTimer?.Stop();
            _gameTimer?.Dispose();
            _gameTimer = null;
        }

        // INotifyPropertyChanged implementation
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
            return true;
        }
    }

    // RelayCommand implementation
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object? parameter) => _execute();
    }

    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool>? _canExecute;

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public RelayCommand(Action<T> execute, Func<T, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke((T)parameter!) ?? true;

        public void Execute(object? parameter) => _execute((T)parameter!);
    }
}