using BL_Warehouse_Auto.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Warehouse_Auto.Data.Configurations
{
    public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
    {
        public void Configure(EntityTypeBuilder<StockMovement> builder)
        {
            builder.ToTable("StockMovements");
            builder.HasKey(sm => sm.Id);

            builder.Property(sm => sm.Type)
                   .HasConversion<string>()
                   .HasMaxLength(40)
                   .IsRequired();

            builder.Property(sm => sm.ReferenceNumber).HasMaxLength(100).IsRequired();
            builder.Property(sm => sm.Reason).HasMaxLength(300);

            builder.HasIndex(sm => sm.CreatedAt);
            builder.HasIndex(sm => sm.ReferenceNumber);

            builder.HasOne(sm => sm.Product)
                   .WithMany()
                   .HasForeignKey(sm => sm.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sm => sm.SourceLocation)
                   .WithMany()
                   .HasForeignKey(sm => sm.SourceLocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sm => sm.DestinationLocation)
                   .WithMany()
                   .HasForeignKey(sm => sm.DestinationLocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(sm => sm.User)
                   .WithMany()
                   .HasForeignKey(sm => sm.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
