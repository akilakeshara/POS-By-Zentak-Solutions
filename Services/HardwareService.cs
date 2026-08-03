using PosApp.Models;
using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace PosApp.Services;

public class HardwareService : IHardwareService
{
    // ESC/POS Commands
    private static readonly byte[] InitPrinter = new byte[] { 27, 64 };
    private static readonly byte[] CutPaper = new byte[] { 29, 86, 0 };
    private static readonly byte[] OpenDrawer = new byte[] { 27, 112, 0, 25, 250 };
    private static readonly byte[] AlignCenter = new byte[] { 27, 97, 1 };
    private static readonly byte[] AlignLeft = new byte[] { 27, 97, 0 };
    private static readonly byte[] BoldOn = new byte[] { 27, 69, 1 };
    private static readonly byte[] BoldOff = new byte[] { 27, 69, 0 };

    public async Task OpenCashDrawerAsync(AppConfig config)
    {
        if (!config.IsPrinterEnabled || string.IsNullOrWhiteSpace(config.PrinterPort))
            return;

        await SendBytesAsync(config.PrinterPort, OpenDrawer);
    }

    public async Task PrintReceiptAsync(Order order, AppConfig config)
    {
        if (!config.IsPrinterEnabled || string.IsNullOrWhiteSpace(config.PrinterPort))
            return;

        try
        {
            var sb = new StringBuilder();
            
            // Generate receipt content
            sb.AppendLine();
            sb.AppendLine(config.StoreName);
            sb.AppendLine("================================");
            sb.AppendLine($"Order ID: {order.Id}");
            sb.AppendLine($"Date: {order.OrderDate:yyyy-MM-dd HH:mm}");
            sb.AppendLine("--------------------------------");
            
            foreach (var item in order.OrderItems)
            {
                var line = $"{item.Product?.Name ?? "Item"} x{item.Quantity}";
                var priceStr = item.Subtotal.ToString("C");
                
                // Simple formatting to pad spaces
                if (line.Length + priceStr.Length > 32)
                {
                    sb.AppendLine(line);
                    sb.AppendLine(priceStr.PadLeft(32));
                }
                else
                {
                    sb.AppendLine(line.PadRight(32 - priceStr.Length) + priceStr);
                }
            }
            
            sb.AppendLine("--------------------------------");
            sb.AppendLine($"Subtotal: {order.TotalAmount + order.DiscountAmount,10:C}");
            sb.AppendLine($"Discount: {-order.DiscountAmount,10:C}");
            sb.AppendLine($"Total:    {order.TotalAmount,10:C}");
            sb.AppendLine("================================");
            sb.AppendLine(config.ReceiptFooter);
            sb.AppendLine();
            sb.AppendLine();

            byte[] textBytes = Encoding.ASCII.GetBytes(sb.ToString());

            // Compile all bytes
            byte[] payload = new byte[InitPrinter.Length + AlignCenter.Length + textBytes.Length + CutPaper.Length];
            int offset = 0;
            
            Buffer.BlockCopy(InitPrinter, 0, payload, offset, InitPrinter.Length);
            offset += InitPrinter.Length;
            
            Buffer.BlockCopy(AlignCenter, 0, payload, offset, AlignCenter.Length);
            offset += AlignCenter.Length;
            
            Buffer.BlockCopy(textBytes, 0, payload, offset, textBytes.Length);
            offset += textBytes.Length;
            
            Buffer.BlockCopy(CutPaper, 0, payload, offset, CutPaper.Length);

            await SendBytesAsync(config.PrinterPort, payload);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Printer Error: {ex.Message}");
        }
    }

    private async Task SendBytesAsync(string port, byte[] data)
    {
        try
        {
            // Simple TCP/IP printer support (e.g. 192.168.1.100:9100)
            if (port.Contains(":"))
            {
                var parts = port.Split(':');
                if (parts.Length == 2 && int.TryParse(parts[1], out int portNum))
                {
                    using var client = new TcpClient();
                    // Connect with short timeout
                    var connectTask = client.ConnectAsync(parts[0], portNum);
                    if (await Task.WhenAny(connectTask, Task.Delay(2000)) == connectTask)
                    {
                        using var stream = client.GetStream();
                        await stream.WriteAsync(data, 0, data.Length);
                    }
                }
            }
            else
            {
                // For COM1 or LPT1 etc on Windows, typically you can write to the port as a file stream,
                // but we will skip full COM port implementation to keep this light/cross-platform.
                Console.WriteLine($"Raw printer port '{port}' detected. Only TCP/IP (IP:Port) is fully supported in this version.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hardware Error: {ex.Message}");
        }
    }
}
