using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.Enums
{
    public enum MovementType
    {
        SupplierReceipt = 1,      // Supplier Receiving (+ Warehouse)
        StoreTransferOut = 2,     // Warehouse Shipment (- Warehouse)
        StoreTransferIn = 3,      // Store Receiving (+ Store)
        CustomerSale = 4,         // Customer Sale (- Store)
        InventoryAdjustment = 5   // Adjustment / Breakage (+/-)
    }
}
