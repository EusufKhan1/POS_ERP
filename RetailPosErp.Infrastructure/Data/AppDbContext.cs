using Microsoft.EntityFrameworkCore;
using RetailPosErp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Infrastructure.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<SyncLog> SyncLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sale>()
                .HasIndex(x => x.SaleNumber)
                .IsUnique(); // 🔐 Idempotency protection

            modelBuilder.Entity<Product>()
                .HasIndex(x => x.Barcode)
                .IsUnique();

            modelBuilder.Entity<Product>()
        .Property(x => x.Price)
        .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleItem>()
                .Property(x => x.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleItem>()
                .Property(x => x.LineTotal)
                .HasPrecision(18, 2);
        }
    }

}
