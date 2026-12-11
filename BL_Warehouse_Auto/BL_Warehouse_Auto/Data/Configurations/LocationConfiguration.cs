using BL_Warehouse_Auto.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Warehouse_Auto.Data.Configurations
{
    public class LocationConfiguration : IEntityTypeConfiguration<Location>
    {
        public void Configure(EntityTypeBuilder<Location> builder)
        {
            builder.ToTable("Locations");
            builder.HasKey(l => l.Id);

            builder.HasIndex(l => l.Code).IsUnique();
            builder.Property(l => l.Code).HasMaxLength(20).IsRequired();
            builder.Property(l => l.Name).HasMaxLength(150).IsRequired();
            builder.Property(l => l.Address).HasMaxLength(200);
            builder.Property(l => l.City).HasMaxLength(100);

            // Stores the enum as a readable string in the database (Warehouse / Store)
            builder.Property(l => l.Type)
                   .HasConversion<string>()
                   .HasMaxLength(30)
                   .IsRequired();

            builder.HasMany(l => l.Stocks)
                   .WithOne(sm => sm.Location)
                   .HasForeignKey(sm => sm.LocationId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
