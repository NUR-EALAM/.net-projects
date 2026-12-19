using Microsoft.EntityFrameworkCore;
using Tier_X_App.DAL.Model;

namespace Tier_X_App.DAL.EF
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<CartItem> CartItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CartItem>().HasKey(i => new { i.customerId, i.productId });
            modelBuilder.Entity<CartItem>().HasOne(i => i.customer).WithMany()
                .HasForeignKey(i => i.customerId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<CartItem>().HasOne(i => i.product).WithMany()
                .HasForeignKey(i => i.productId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.user)
                .WithMany(u => u.products)
                .HasForeignKey(p => p.userId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.user)
                .WithMany(u => u.orders)
                .HasForeignKey(o => o.userId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.product)
                .WithMany(p => p.orders)
                .HasForeignKey(o => o.productId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
