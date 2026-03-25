using System;
using System.Globalization;
using System.Windows.Data;

namespace SAMS.WPF.Helpers
{
    /// <summary>
    /// Converts double to formatted Indian currency string
    /// </summary>
    public class CurrencyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double d) return $"₹ {d:N2}";
            if (value is decimal dec) return $"₹ {dec:N2}";
            return "₹ 0.00";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string s && double.TryParse(s.Replace("₹", "").Replace(",", "").Trim(), out double result))
                return result;
            return 0.0;
        }
    }

    /// <summary>
    /// Converts null or empty to placeholder
    /// </summary>
    public class NullPlaceholderConverter : IValueConverter
    {
        public string Placeholder { get; set; } = "-";

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return Placeholder;
            if (value is string s && string.IsNullOrWhiteSpace(s)) return Placeholder;
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value;
    }

    /// <summary>
    /// Formats date/datetime nicely
    /// </summary>
    public class DateConverter : IValueConverter
    {
        public string Format { get; set; } = "dd/MM/yyyy";

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dt) return dt.ToString(Format);
            if (value is DateTime? dt2 && dt2.HasValue) return dt2.Value.ToString(Format);
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string s && DateTime.TryParse(s, out DateTime dt)) return dt;
            return null!;
        }
    }
}
