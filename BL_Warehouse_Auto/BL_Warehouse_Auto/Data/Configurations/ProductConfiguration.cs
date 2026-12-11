using BL_Warehouse_Auto.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BL_Warehouse_Auto.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(p => p.Id);

            builder.HasIndex(p => p.Sku).IsUnique();
            builder.HasIndex(p => p.Ean).IsUnique();

            builder.Property(p => p.Sku).HasMaxLength(50).IsRequired();
            builder.Property(p => p.Ean).HasMaxLength(50).IsRequired();
            builder.Property(p => p.Name).HasMaxLength(200).IsRequired();

            builder.Property(p => p.PurchasePrice).HasPrecision(18, 2);
            builder.Property(p => p.SellingPrice).HasPrecision(18, 2);

            //builder.HasQueryFilter(p => !p.IsDeleted);

            builder.HasMany(p => p.Stocks)
                   .WithOne(ls => ls.Product)
                   .HasForeignKey(ls => ls.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
