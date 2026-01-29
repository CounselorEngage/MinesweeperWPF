using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using MinesweeperWPF.Models;

namespace MinesweeperWPF.Converters
{
    public class CellColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Cell cell)
            {
                if (cell.IsRevealed)
                {
                    if (cell.IsMine) return new SolidColorBrush(Colors.Red);
                    return new SolidColorBrush(Colors.LightGray);
                }
                return new SolidColorBrush(Colors.DarkGray);
            }
            return new SolidColorBrush(Colors.DarkGray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class TextColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Cell cell && cell.IsRevealed && !cell.IsMine)
            {
                return cell.AdjacentMines switch
                {
                    1 => new SolidColorBrush(Colors.Blue),
                    2 => new SolidColorBrush(Colors.Green),
                    3 => new SolidColorBrush(Colors.Red),
                    4 => new SolidColorBrush(Colors.DarkBlue),
                    5 => new SolidColorBrush(Colors.DarkRed),
                    6 => new SolidColorBrush(Colors.Teal),
                    7 => new SolidColorBrush(Colors.Black),
                    8 => new SolidColorBrush(Colors.Gray),
                    _ => new SolidColorBrush(Colors.Black)
                };
            }
            return new SolidColorBrush(Colors.Black);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}