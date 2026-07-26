using Avalonia.Controls;

namespace PosApp.Views;

public partial class PosView : UserControl
{
    public PosView()
    {
        InitializeComponent();
        this.Loaded += (s, e) => FocusBarcode();
    }

    private void FocusBarcode()
    {
        var tb = this.FindControl<TextBox>("BarcodeTextBox");
        if (tb != null)
        {
            tb.Focus();
        }
    }

    private void BarcodeTextBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        if (e.Key == Avalonia.Input.Key.Enter)
        {
            // The command already executed because of KeyBinding, so just refocus and clear selection
            FocusBarcode();
        }
    }
}
