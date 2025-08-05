using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CoffeeShopManagement.Models;

namespace CoffeeShopManagement.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Branch> Branches { get; set; }
        public DbSet<UserRole> CustomUserRoles { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<WorkShift> WorkShifts { get; set; }
        public DbSet<CheckInOut> CheckInOuts { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure ApplicationUser relationships
            builder.Entity<ApplicationUser>()
                .HasOne(u => u.Branch)
                .WithMany(b => b.Employees)
                .HasForeignKey(u => u.BranchId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure UserRole relationships
            builder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Order relationships
            builder.Entity<Order>()
                .HasOne(o => o.CreatedByUser)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasOne(o => o.Branch)
                .WithMany(b => b.Orders)
                .HasForeignKey(o => o.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Order>()
                .HasOne(o => o.WorkShift)
                .WithMany(ws => ws.Orders)
                .HasForeignKey(o => o.WorkShiftId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure OrderItem relationships
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure WorkShift relationships
            builder.Entity<WorkShift>()
                .HasOne(ws => ws.Branch)
                .WithMany(b => b.WorkShifts)
                .HasForeignKey(ws => ws.BranchId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure CheckInOut relationships
            builder.Entity<CheckInOut>()
                .HasOne(cio => cio.User)
                .WithMany(u => u.CheckInOuts)
                .HasForeignKey(cio => cio.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CheckInOut>()
                .HasOne(cio => cio.WorkShift)
                .WithMany(ws => ws.CheckInOuts)
                .HasForeignKey(cio => cio.WorkShiftId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure many-to-many relationship between WorkShift and ApplicationUser
            builder.Entity<WorkShift>()
                .HasMany(ws => ws.Employees)
                .WithMany(u => u.WorkShifts);

            // Configure decimal precision
            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(10, 2);

            builder.Entity<Order>()
                .Property(o => o.SubTotal)
                .HasPrecision(10, 2);

            builder.Entity<Order>()
                .Property(o => o.Tax)
                .HasPrecision(10, 2);

            builder.Entity<Order>()
                .Property(o => o.Total)
                .HasPrecision(10, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasPrecision(10, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.TotalPrice)
                .HasPrecision(10, 2);

            // Seed data
            SeedData(builder);
        }

        private void SeedData(ModelBuilder builder)
        {
            // Seed default branch
            builder.Entity<Branch>().HasData(
                new Branch
                {
                    Id = 1,
                    Name = "Main Branch",
                    Address = "123 Coffee Street",
                    Phone = "+84-123-456-789",
                    Email = "main@coffeeshop.com",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            );

            // Seed sample products
            builder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Espresso", Description = "Strong black coffee", Price = 25000, Category = ProductCategory.Coffee, IsAvailable = true, StockQuantity = 100, CreatedAt = DateTime.UtcNow },
                new Product { Id = 2, Name = "Cappuccino", Description = "Espresso with steamed milk foam", Price = 35000, Category = ProductCategory.Coffee, IsAvailable = true, StockQuantity = 100, CreatedAt = DateTime.UtcNow },
                new Product { Id = 3, Name = "Latte", Description = "Espresso with steamed milk", Price = 40000, Category = ProductCategory.Coffee, IsAvailable = true, StockQuantity = 100, CreatedAt = DateTime.UtcNow },
                new Product { Id = 4, Name = "Americano", Description = "Espresso diluted with hot water", Price = 30000, Category = ProductCategory.Coffee, IsAvailable = true, StockQuantity = 100, CreatedAt = DateTime.UtcNow },
                new Product { Id = 5, Name = "Croissant", Description = "Buttery, flaky pastry", Price = 20000, Category = ProductCategory.Pastry, IsAvailable = true, StockQuantity = 50, CreatedAt = DateTime.UtcNow }
            );
        }
    }
}