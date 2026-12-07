using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace BakeryPOS.UI.Views;

public partial class CobroView : Window
{
    private readonly decimal total;

    public decimal MontoRecibido { get; private set; }
    public bool GenerarNotaPdf => GenerarNotaPdfCheckBox.IsChecked == true;

    public CobroView(decimal total)
    {
        InitializeComponent();
        this.total = total;
        TotalText.Text = total.ToString("C2", CultureInfo.CurrentCulture);
        MontoTextBox.Text = total.ToString("0.00", CultureInfo.CurrentCulture);
        MontoTextBox.SelectAll();
        MontoTextBox.Focus();
    }

    private void MontoTextBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        if (CambioText is null)
        {
            return;
        }

        if (decimal.TryParse(MontoTextBox.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out var monto))
        {
            CambioText.Text = monto >= total
                ? $"Cambio: {(monto - total):C2}"
                : "El pago no cubre el total";
            CambioText.Foreground = monto >= total
                ? (System.Windows.Media.Brush)FindResource("ColorPrimario")
                : System.Windows.Media.Brushes.Firebrick;
        }
        else
        {
            CambioText.Text = string.Empty;
        }
    }

    private void Confirmar_OnClick(object sender, RoutedEventArgs e)
    {
        if (!decimal.TryParse(MontoTextBox.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out var monto) || monto < total)
        {
            CambioText.Text = "Ingresa un monto válido que cubra el total.";
            CambioText.Foreground = System.Windows.Media.Brushes.Firebrick;
            return;
        }

        MontoRecibido = monto;
        DialogResult = true;
    }
}
