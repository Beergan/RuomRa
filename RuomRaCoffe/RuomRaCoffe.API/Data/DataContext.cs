using Microsoft.EntityFrameworkCore;
using RuomRaCoffe.API.Data.Entities;

namespace RuomRaCoffe.API.Data;

public class DataContext :DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {

    }
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Entities.User>().ToTable("Users");
        modelBuilder.Entity<Entities.UserRole>().ToTable("UserRoles");
        modelBuilder.Entity<Entities.Product>().ToTable("Products");
        modelBuilder.Entity<Entities.Order>().ToTable("Orders");
        modelBuilder.Entity<Entities.OrderItem>().ToTable("OrderItems");
    }

}
