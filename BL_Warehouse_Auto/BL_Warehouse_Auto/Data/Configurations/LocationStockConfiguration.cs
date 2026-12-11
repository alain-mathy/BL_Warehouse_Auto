using BL_Warehouse_Auto.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Warehouse_Auto.Data.Configurations
{
    public class LocationStockConfiguration : IEntityTypeConfiguration<LocationStock>
    {
        public void Configure(EntityTypeBuilder<LocationStock> builder)
        {
            builder.ToTable("LocationStocks");

            // Primary key composite (Location + Product)
            builder.HasKey(ls => new { ls.LocationId, ls.ProductId });

            // Optimistic concurrency to avoid conflicts if two scans occur at the same time
            builder.Property(ls => ls.RowVersion).IsRowVersion();

            builder.HasOne(ls => ls.Location)
                   .WithMany(l => l.Stocks)
                   .HasForeignKey(ls => ls.LocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(ls => ls.Product)
                   .WithMany(p => p.Stocks)
                   .HasForeignKey(ls => ls.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
