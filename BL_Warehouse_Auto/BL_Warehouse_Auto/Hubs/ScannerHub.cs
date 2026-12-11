using Microsoft.AspNetCore.SignalR;

namespace BL_Warehouse_Auto.Hubs
{
    public class ScannerHub : Hub
    {
        public async Task BroadcastBarcodeScan(string ean)
        {
            // Send the scanned barcode to all connected clients (including your PC)
            await Clients.Others.SendAsync("ReceiveBarcodeScan", ean);
        }
    }
}
