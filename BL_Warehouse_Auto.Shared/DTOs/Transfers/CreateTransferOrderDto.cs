using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Transfers
{
    public class CreateTransferOrderDto
    {
        [Required(ErrorMessage = "Source warehouse is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a source warehouse.")]
        public int SourceLocationId { get; set; }

        [Required(ErrorMessage = "Destination store is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a destination store.")]
        public int DestinationLocationId { get; set; }

        [MinLength(1, ErrorMessage = "Add at least one product line.")]
        public List<CreateTransferLineDto> Lines { get; set; } = new();
    }
}
