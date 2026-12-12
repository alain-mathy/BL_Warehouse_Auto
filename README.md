# BL Warehouse Auto — Central Warehouse & Multi-Store Inventory System

**BL Warehouse Auto** is a full-stack **Blazor Web App (.NET Interactive Auto)** logistics and inventory management solution designed to manage a central distribution warehouse and multiple retail stores.

It provides end-to-end stock traceability, role-based access control, real-time barcode scanning (USB HID scanner, mobile camera, and Smartphone-to-PC SignalR bridge), store replenishment workflows, and automated PDF dispatch slip generation.

---

## Key Features

### 1. Role-Based Access Control & Administration
* **Custom Cookie Authentication** with persistent client authentication state (`PersistentClientAuthenticationStateProvider`).
* **Three Operational Roles**:
  * **`Admin`**: Full access to system configuration, user registration (`/register`), user & site assignments (`/usersmanagement`), and locations (`/locationsmanagement`).
  * **`WarehouseManager`**: Manages central warehouse operations, inbound supplier receipts, product catalog, and transfer dispatches.
  * **`StoreManager`**: Views catalog and stock levels, creates store replenishment requests, confirms incoming deliveries, and records store sales.
* **Address Autocomplete**: Integrated geocoding proxy (`/api/addresses/address-proxy`) powered by Photon (OpenStreetMap).

### 2. Product Catalog & Barcode Ecosystem (`/products`)
* Full CRUD management with strict uniqueness enforcement on **SKU** and **EAN-13 barcodes**.
* Automatic purchase/selling margin calculation and customizable **Reorder Alert Thresholds** (`ReorderPoint`).
* **Built-in Code 128 / EAN-13 Generator**: Renders high-definition barcodes directly on the PC screen for testing and labeling.
* **Hardware & Mobile Scanning (`BarcodeScannerSimulator`)**:
  * Supports physical USB barcode scanners (keyboard HID + `Enter`).
  * Supports mobile camera scanning via native browser `BarcodeDetector` / `getUserMedia`.
  * **Real-Time SignalR Bridge (`/scannerhub`)**: Scan a barcode on a smartphone and automatically populate or open the product creation form on the desktop workstation.

### 3. Inventory Control & Immutable Audit Ledger (`/stocks`, `/movements`, `/receipts`)
* **Multi-Line Supplier Receipts (`/receipts`)**: Batch inbound receiving at central warehouses with automatic quantity increment on repeated scans.
* **Atomic SQL Transactions & Optimistic Concurrency**: Every inventory change updates `LocationStocks` (protected by SQL `RowVersion`) and writes an immutable entry in `StockMovements` (`SupplierReceipt`, `StoreTransferOut`, `StoreTransferIn`, `CustomerSale`, `InventoryAdjustment`).
* **Low-Stock Monitoring (`/stocks`)**: Real-time calculation of `AvailableQuantity = QuantityOnHand - QuantityReserved` with visual alerts.

### 4. Store Replenishment & PDF Dispatch Slips (`/transfers`)
* Complete transfer order lifecycle:
  1. **`Requested`**: Store requests items; available warehouse stock is immediately reserved (`QuantityReserved`).
  2. **`InTransit`**: Warehouse ships the order; reservation is released, physical warehouse stock is deducted (`StoreTransferOut`).
  3. **`Received`**: Destination store confirms delivery; store stock is incremented (`StoreTransferIn`).
  4. **`Cancelled`**: Releases reserved stock back to available warehouse inventory.
* **PDF Transfer Slips**: Generates printable A4 dispatch & receiving documents via **QuestPDF** (`/api/transfers/{id}/pdf`).

### 5. Real-Time Logistics Dashboard (`/`)
* Live KPIs for total inventory valuation, units on hand, pending/in-transit transfers, low-stock alerts, and recent stock movements.

---

## Solution Architecture

The solution follows a clean 3-project **Blazor Web App Interactive Auto** architecture:

```text
BL_Warehouse_Auto.sln
├── BL_Warehouse_Auto/              # ASP.NET Core Server (API Controllers, EF Core, SignalR Hub, QuestPDF)
│   ├── Controllers/                # REST API endpoints (Auth, Users, Locations, Products, Stocks, Transfers, Dashboard, Addresses)
│   ├── Data/                       # AppDbContext, Entity configurations & Migrations
│   ├── Hubs/                       # ScannerHub (Real-time Smartphone -> PC barcode relay)
│   └── Services/                   # Server-side business logic & QuestPDF generators
│
├── BL_Warehouse_Auto.Client/       # Blazor WebAssembly Client (Interactive UI, HttpClient services, Components)
│   ├── Components/                 # Reusable UI (AddressAutocomplete, BarcodeScannerSimulator, ToastContainer)
│   ├── Pages/                      # Razor pages (Home Dashboard, Products, Stocks, Movements, Receipts, Transfers, Admin)
│   ├── Security/                   # Client-side AuthenticationStateProvider
│   └── Services/                   # Typed HttpClient implementations of Shared interfaces
│
└── BL_Warehouse_Auto.Shared/       # Shared Class Library (Zero duplication)
    ├── DTOs/                       # Request/Response Data Transfer Objects & DataAnnotations
    ├── Enums/                      # RoleType, LocationType, MovementType, TransferStatus
    └── Interfaces/                 # Service contracts shared between Server and Client
```

---

## Tech Stack

* **Framework**: .NET / ASP.NET Core Blazor Web App (`InteractiveAuto` & `InteractiveServer`)
* **Database & ORM**: SQL Server + Entity Framework Core (Code-First, SQL Transactions, `RowVersion` concurrency tokens)
* **Real-Time Communication**: ASP.NET Core SignalR
* **PDF Generation**: QuestPDF (Community License)
* **Frontend**: Bootstrap 5, Bootstrap Icons, Custom Toast Notification System, HTML5 Canvas Code 128 Renderer & Camera `BarcodeDetector` API

---

## Getting Started

### Prerequisites
* [.NET SDK](https://microsoft.com) (8.0 / 9.0 / 10.0)
* SQL Server (LocalDB, Express, or Developer Edition)
* Visual Studio 2022+ (with **Dev Tunnels** enabled if testing mobile camera scanning over HTTPS)

### Setup & Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com
   cd BL_Warehouse_Auto
   ```

2. **Configure the Database Connection**
   Update the `DefaultConnection` string in `BL_Warehouse_Auto/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BL_Warehouse_AutoDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Create & Apply Entity Framework Migrations**

   * **Using Visual Studio Package Manager Console** (Default project: `BL_Warehouse_Auto`):
     ```powershell
     Add-Migration InitialCreate
     Update-Database
     ```

   * **Or using .NET CLI**:
     ```bash
     dotnet ef migrations add InitialCreate --project BL_Warehouse_Auto
     dotnet ef database update --project BL_Warehouse_Auto
     ```


4. **Run the Application**
   ```bash
   dotnet run --project BL_Warehouse_Auto
   ```
   Or press **F5** in Visual Studio.

### Testing Smartphone Barcode Scanning (Dev Tunnels)
1. In Visual Studio, select **Dev Tunnels -> Create a Tunnel** (Access: **Public**) next to the HTTPS launch button.
2. Start the application (`F5`) and open the generated `https://<tunnel-id>.devtunnels.ms` URL on both your **PC** and your **smartphone**.
3. On the **PC**, open **Products** -> **Show Barcode** -> **Generate New EAN** to display a barcode on screen.
4. On the **smartphone**, tap **Camera**, scan the PC screen, and watch the product creation modal open automatically on your PC via SignalR.

---

## License

This project is developed for educational and portfolio demonstration purposes.
