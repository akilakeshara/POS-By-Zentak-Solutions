using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using PosApp.ViewModels;
using System;
using System.Diagnostics;
using System.Text;


namespace PosApp.Views;

public partial class PosView : UserControl
{
    private StringBuilder _barcodeBuffer = new StringBuilder();
    private Stopwatch _keystrokeTimer = new Stopwatch();

    public PosView()
    {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel != null)
        {
            topLevel.AddHandler(InputElement.KeyDownEvent, OnGlobalKeyDown, RoutingStrategies.Tunnel);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel != null)
        {
            topLevel.RemoveHandler(InputElement.KeyDownEvent, OnGlobalKeyDown);
        }
    }

    private void OnGlobalKeyDown(object? sender, KeyEventArgs e)
    {
        // Don't intercept if focus is inside a textbox that isn't the barcode search
        var focusManager = TopLevel.GetTopLevel(this)?.FocusManager;
        if (focusManager?.GetFocusedElement() is TextBox tb && tb.Name != "BarcodeTextBox")
        {
            return;
        }

        if (e.Key == Key.Enter)
        {
            if (_barcodeBuffer.Length > 0 && _keystrokeTimer.ElapsedMilliseconds < 100)
            {
                // This was a scanner input
                if (DataContext is PosViewModel vm)
                {
                    vm.BarcodeSearch = _barcodeBuffer.ToString();
                    vm.ScanBarcodeCommand.Execute(null);
                }
                e.Handled = true;
            }
            _barcodeBuffer.Clear();
            _keystrokeTimer.Reset();
        }
        else
        {
            // If more than 100ms between keystrokes, it's manual typing, so reset buffer
            if (_keystrokeTimer.IsRunning && _keystrokeTimer.ElapsedMilliseconds > 100)
            {
                _barcodeBuffer.Clear();
            }

            // Simple char extraction (for alphanumeric barcodes)
            string keyString = e.Key.ToString();
            if (keyString.Length == 1 || (keyString.StartsWith("D") && keyString.Length == 2))
            {
                char c = keyString.Length == 1 ? keyString[0] : keyString[1];
                _barcodeBuffer.Append(c);
                _keystrokeTimer.Restart();
            }
        }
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
            FocusBarcode();
        }
    }
}

