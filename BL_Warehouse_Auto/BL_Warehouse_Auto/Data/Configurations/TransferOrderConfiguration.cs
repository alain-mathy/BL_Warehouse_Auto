using BL_Warehouse_Auto.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Warehouse_Auto.Data.Configurations
{
    public class TransferOrderConfiguration : IEntityTypeConfiguration<TransferOrder>
    {
        public void Configure(EntityTypeBuilder<TransferOrder> builder)
        {
            builder.ToTable("TransferOrders");
            builder.HasKey(to => to.Id);

            builder.HasIndex(to => to.OrderNumber).IsUnique();
            builder.Property(to => to.OrderNumber).HasMaxLength(50).IsRequired();

            builder.Property(to => to.Status)
                   .HasConversion<string>()
                   .HasMaxLength(30)
                   .IsRequired();

            builder.HasOne(to => to.SourceLocation)
                   .WithMany()
                   .HasForeignKey(to => to.SourceLocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(to => to.DestinationLocation)
                   .WithMany()
                   .HasForeignKey(to => to.DestinationLocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(to => to.RequestedByUser)
                   .WithMany()
                   .HasForeignKey(to => to.RequestedByUserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
