using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.Enums
{
    public enum TransferStatus
    {
        Requested = 1,
        InTransit = 2,
        Received = 3,
        Cancelled = 4
    }
}
