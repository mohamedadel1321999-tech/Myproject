

using Microsoft.EntityFrameworkCore;
using MyStoreDaL.Entites.Cart;
using MyStoreDaL.Entites.Order;

namespace MyStoreDaL.DataBase
{
    

    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Product> Products  { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<ProductBrand> ProductBrands { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<DeliveryMethod> DeliveryMethods { get; set; }
        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {

            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);
            base.OnModelCreating(builder);
            builder.Entity<Order>().OwnsOne(o => o.ShipToAddress);
            builder.Entity<Order>().Property(s => s.Subtotal).HasPrecision(18,2);
           builder.Entity<OrderItem>().OwnsOne(oi => oi.ItemOrdered);
            builder.Entity<OrderItem>().Property(p => p.Price).HasPrecision(18,2);
            
        }
        

    }


}
