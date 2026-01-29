namespace MinesweeperWPF.Models
{
    public enum GameDifficulty
    {
        Beginner,    // 9x9, 10 мин
        Intermediate, // 16x16, 40 мин
        Expert       // 16x30, 99 мин
    }

    public class DifficultySettings
    {
        public int Rows { get; set; }
        public int Columns { get; set; }
        public int Mines { get; set; }
        public string Name { get; set; }

        public DifficultySettings(int rows, int columns, int mines, string name)
        {
            Rows = rows;
            Columns = columns;
            Mines = mines;
            Name = name;
        }

        public static DifficultySettings GetSettings(GameDifficulty difficulty)
        {
            return difficulty switch
            {
                GameDifficulty.Beginner => new DifficultySettings(9, 9, 10, "Новичок"),
                GameDifficulty.Intermediate => new DifficultySettings(16, 16, 40, "Средний"),
                GameDifficulty.Expert => new DifficultySettings(16, 30, 99, "Эксперт"),
                _ => GetSettings(GameDifficulty.Beginner)
            };
        }
    }
}