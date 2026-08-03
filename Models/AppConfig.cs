namespace PosApp.Models;

public class AppConfig
{
    public string StoreName { get; set; } = "ZENTAK POS";
    public string ReceiptFooter { get; set; } = "Thank you for your business!";
    public decimal TaxRate { get; set; } = 0.00m;
    
    // Hardware Settings
    public bool IsPrinterEnabled { get; set; } = false;
    public string PrinterPort { get; set; } = "192.168.1.100:9100"; // Can be COM1 or IP:Port
    
    public bool IsScaleEnabled { get; set; } = false;
    public string ScalePort { get; set; } = "COM2";
}
