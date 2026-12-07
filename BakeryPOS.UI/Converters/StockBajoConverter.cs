using System.Globalization;
using System.Windows.Data;

namespace BakeryPOS.UI.Converters;

public sealed class StockBajoConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 2 && values[0] is decimal stockActual && values[1] is decimal stockMinimo)
        {
            return stockActual <= stockMinimo;
        }

        return false;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
