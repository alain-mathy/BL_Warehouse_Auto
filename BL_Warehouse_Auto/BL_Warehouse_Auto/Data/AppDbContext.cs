using BL_Warehouse_Auto.Entities;
using Microsoft.EntityFrameworkCore;

namespace BL_Warehouse_Auto.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Location> Locations => Set<Location>();
        public DbSet<LocationStock> LocationStocks => Set<LocationStock>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<StockMovement> StockMovements => Set<StockMovement>();
        public DbSet<TransferOrder> TransferOrders => Set<TransferOrder>();
        public DbSet<TransferOrderLine> TransferOrderLines => Set<TransferOrderLine>();
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
