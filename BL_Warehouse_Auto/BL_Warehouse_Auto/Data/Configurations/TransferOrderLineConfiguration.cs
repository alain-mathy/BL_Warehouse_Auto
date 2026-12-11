using BL_Warehouse_Auto.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Warehouse_Auto.Data.Configurations
{
    public class TransferOrderLineConfiguration : IEntityTypeConfiguration<TransferOrderLine>
    {
        public void Configure(EntityTypeBuilder<TransferOrderLine> builder)
        {
            builder.ToTable("TransferOrderLines");
            builder.HasKey(tol => tol.Id);

            // Un même produit ne peut apparaître qu'une seule fois par bon de transfert
            builder.HasIndex(tol => new { tol.TransferOrderId, tol.ProductId }).IsUnique();

            builder.HasOne(tol => tol.TransferOrder)
                   .WithMany(to => to.Lines)
                   .HasForeignKey(tol => tol.TransferOrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(tol => tol.Product)
                   .WithMany()
                   .HasForeignKey(tol => tol.ProductId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
