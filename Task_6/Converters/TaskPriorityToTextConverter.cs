using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Task_6.Models;
namespace Task_6.Converters;

public class TaskPriorityToTextConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is not TaskPriority priority)
            return string.Empty;

        return priority switch
        {
            TaskPriority.Low => "Низкий",
            TaskPriority.Normal => "Обычный",
            TaskPriority.High => "Высокий",
            _ => string.Empty
        };
    }

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}