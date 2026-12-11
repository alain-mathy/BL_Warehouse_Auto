using BL_Warehouse_Auto.Entities;
using BL_Warehouse_Auto.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace BL_Warehouse_Auto.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.Email).HasMaxLength(150).IsRequired();
            builder.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
            builder.Property(u => u.LastName).HasMaxLength(100).IsRequired();
            builder.Property(u => u.PasswordHash).IsRequired();

            //builder.HasQueryFilter(u => !u.IsDeleted);

            builder.HasOne(u => u.Role)
                   .WithMany(r => r.Users)
                   .HasForeignKey(u => u.RoleId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(u => u.AssignedLocation)
                   .WithMany()
                   .HasForeignKey(u => u.AssignedLocationId)
                   .OnDelete(DeleteBehavior.SetNull);

            // Generate the seed administrator password hash statically during migration creation
            var hasher = new PasswordHasher();
            string adminPasswordHash = GetDeterministicSnapshotHash("Test1234?");

            builder.HasData(new User
            {
                Id = 1,
                RoleId = 1, // References Admin role
                FirstName = "Admin",
                LastName = "System",
                Email = "admin@admin.com",
                PasswordHash = adminPasswordHash,
                CreatedAt = new DateTime(2026, 11, 9, 0, 0, 0, DateTimeKind.Utc),
            });
        }

        /// <summary>
        /// Generates a static, deterministic PBKDF2 hash using a fixed salt for seeding stability.
        /// </summary>
        private static string GetDeterministicSnapshotHash(string password)
        {
            // 32-byte fixed static salt exclusively for the seed snapshot
            byte[] staticSalt = Encoding.UTF8.GetBytes("StaticSeedSaltForCollectAndGo123");

            int iterations = 350000;
            int keySize = 64;

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                staticSalt,
                iterations,
                HashAlgorithmName.SHA512,
                keySize);

            return $"{Convert.ToBase64String(staticSalt)}.{Convert.ToBase64String(hash)}";
        }
    }
}