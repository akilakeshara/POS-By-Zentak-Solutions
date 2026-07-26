namespace PosApp.Models;

public class AppConfig
{
    public string StoreName { get; set; } = "ZENTAK POS";
    public string ReceiptFooter { get; set; } = "Thank you for your business!";
    public decimal TaxRate { get; set; } = 0.00m;
}
