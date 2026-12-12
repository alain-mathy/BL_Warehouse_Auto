using BL_Warehouse_Auto.Shared.DTOs.Transfers;
using BL_Warehouse_Auto.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.Interfaces
{
    public interface ITransferService
    {
        Task<List<TransferOrderListDto>> GetAllTransfersAsync(TransferStatus? statusFilter = null);
        Task<TransferOrderListDto?> GetTransferByIdAsync(int id);
        Task<(bool Succeeded, string? ErrorMessage)> CreateTransferAsync(CreateTransferOrderDto dto, int userId);
        Task<(bool Succeeded, string? ErrorMessage)> ShipTransferAsync(int transferId, int userId);
        Task<(bool Succeeded, string? ErrorMessage)> ReceiveTransferAsync(int transferId, int userId);
        Task<(bool Succeeded, string? ErrorMessage)> CancelTransferAsync(int transferId);
    }
}
