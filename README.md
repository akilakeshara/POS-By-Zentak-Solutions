# Enterprise POS System (Sri Lanka) 🛒

A modern, high-performance, and enterprise-grade Point of Sale (POS) application built for Sri Lankan grocery stores and supermarkets. 

This application was meticulously designed focusing on **Performance**, **Aesthetics**, and **Offline Reliability**. It features a stunning Dark Mode UI with Glassmorphism (Fluent Design) elements, making it one of the most visually appealing POS systems available.

## 🚀 Key Features

*   **Modern UI/UX:** Built with Avalonia UI and FluentAvalonia, featuring beautiful gradients, smooth transitions, and a premium dark mode aesthetic.
*   **Lightning-Fast Checkout:** Dedicated Barcode Scanner Mode that auto-focuses and captures USB barcode scanner input instantly without requiring mouse interaction.
*   **Customer Loyalty Program:** Built-in rewards system. Customers earn points based on their purchases (linked via Phone Number) and can redeem points for discounts instantly at checkout.
*   **Advanced Inventory Management:** Manage thousands of products, track stock levels, and receive low-stock alerts. Seeded with 150+ real Sri Lankan grocery items.
*   **Enterprise Reporting & Analytics:** A beautiful Dashboard with KPI cards. Filter sales by date range and export comprehensive Sales Reports to **CSV/Excel** for accounting.
*   **Professional Invoicing:** High-quality, physical-paper style Receipt UI. Generate and save bills as high-resolution PNG images for printing or sending via WhatsApp.
*   **Role-Based Security:** Secure login system with `Admin` and `Cashier` roles. Admins have exclusive access to Staff Management, Inventory, and Data Backup.
*   **Offline First & Data Security:** Powered by an offline SQLite database. Built-in Database Backup and Restore functionality ensures your data is never lost, even without internet access.

## 🛠️ Technology Stack

*   **Framework:** .NET 8.0
*   **UI Framework:** Avalonia UI (Cross-Platform)
*   **UI Toolkit:** FluentAvalonia.UI
*   **Architecture:** Strict MVVM (Model-View-ViewModel) via `CommunityToolkit.Mvvm`
*   **Database:** SQLite via Entity Framework Core (EF Core)
*   **Dependency Injection:** Microsoft.Extensions.DependencyInjection

## 📦 Getting Started

### Prerequisites
*   [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed on your machine.

### Installation & Running

1. Open your terminal and navigate to the project directory:
   ```bash
   cd "POS By ZENTAK/PosApp"
   ```
2. Build and Run the application:
   ```bash
   dotnet run
   ```

### Default Credentials
Upon first launch, you can log in using the default Administrator account:
*   **Username:** `admin`
*   **Password:** `admin123`

*(Note: Ensure you change this or add your own Cashier accounts via the Staff Management tab once logged in).*

## 📖 Application Modules

1.  **Dashboard:** Real-time metrics, low stock warnings, and Excel data exporting.
2.  **Point of Sale (POS):** Fast checkout interface, Barcode support, Cart management, and Loyalty point redemption.
3.  **Inventory:** Full CRUD (Create, Read, Update, Delete) operations for Products and Categories.
4.  **Order History:** View past transactions and reprint/export receipts as images.
5.  **Customers:** Register loyal customers and view their point balances.
6.  **Staff Management:** (Admin Only) Create and manage system users.
7.  **Settings:** (Admin Only) Configure Store Name, Tax Rate, Receipt Footer, and Database Backup/Restore.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---
*Designed & Developed with ❤️ by Akila Keshara*
