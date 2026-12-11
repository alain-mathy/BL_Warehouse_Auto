using BL_Warehouse_Auto.Shared.Enums;

namespace BL_Warehouse_Auto.Entities
{
    public class Location
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty; // e.g.: WH-HIN, ST-NAM
        public LocationType Type { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<LocationStock> Stocks { get; set; } = new List<LocationStock>();
    }
}
