using System.Globalization;
using System.Windows.Data;

namespace Engine;

public sealed class LinearTransformConverter(double scale = 1, double offset = 0) : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not double num) return Binding.DoNothing;
        return num * scale + offset;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not double num) return Binding.DoNothing;
        return (num - offset) / scale;
    }
}