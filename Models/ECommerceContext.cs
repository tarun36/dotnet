using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Group5ECommerceApp.Models;

namespace Group5ECommerceApp.Models
{
    public class ECommerceContext : IdentityDbContext<ApplicationUser>
    {
        public ECommerceContext(DbContextOptions<ECommerceContext> options) : base(options)
        {
        }

        // Existing Tables
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Menu> Menus { get; set; }

        // New Tables
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<ProductGallery> ProductGalleries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Banner
            modelBuilder.Entity<Banner>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.ImageName).HasMaxLength(50);
                entity.Property(e => e.Link).HasMaxLength(100);
                entity.Property(e => e.Position).HasMaxLength(50);
                entity.Property(e => e.SubTitle).HasMaxLength(1000);
                entity.Property(e => e.Title).HasMaxLength(200);
            });

            // Configure Menu
            modelBuilder.Entity<Menu>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Link).HasMaxLength(300);
                entity.Property(e => e.MenuTitle).HasMaxLength(50);
                entity.Property(e => e.Type).HasMaxLength(20);
            });

            // ✅ Configure Category
            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            // ✅ Configure Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(e => e.Title).HasMaxLength(255);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.ImageName).HasMaxLength(255);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Discount).HasColumnType("decimal(5,2)");
                entity.Property(e => e.IsFeatured).HasDefaultValue(false);
                entity.HasOne(e => e.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(e => e.CategoryId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ✅ Configure Cart
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasOne(c => c.User)
                      .WithMany(u => u.Carts)
                      .HasForeignKey(c => c.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ✅ Configure CartItem
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.HasOne(ci => ci.Cart)
                      .WithMany(c => c.CartItems)
                      .HasForeignKey(ci => ci.CartId);
                entity.HasOne(ci => ci.Product)
                      .WithMany()
                      .HasForeignKey(ci => ci.ProductId);
            });

            // ✅ Configure Order
            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.CompanyName).HasMaxLength(255);
                entity.Property(e => e.Country).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Address).HasMaxLength(255).IsRequired();
                entity.Property(e => e.City).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Phone).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.Shipping).HasColumnType("decimal(18,2)");
                entity.Property(e => e.SubTotal).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
                entity.HasOne(o => o.User)
                      .WithMany(u => u.Orders)
                      .HasForeignKey(o => o.UserId);
            });

            // ✅ Configure OrderDetail
            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TotalPrice)
                      .HasColumnType("decimal(18,2)")
                      .HasComputedColumnSql("[Quantity] * [UnitPrice]", stored: true);
                entity.HasOne(od => od.Order)
                      .WithMany(o => o.OrderDetails)
                      .HasForeignKey(od => od.OrderId);
                entity.HasOne(od => od.Product)
                      .WithMany(p => p.OrderDetails)
                      .HasForeignKey(od => od.ProductId);
            });

            // ✅ Configure ProductGallery
            modelBuilder.Entity<ProductGallery>(entity =>
            {
                entity.Property(e => e.ImageName).HasMaxLength(255);
                entity.HasOne(pg => pg.Product)
                      .WithMany(p => p.ProductGalleries)
                      .HasForeignKey(pg => pg.ProductId);
            });

            // Seed Menu data
            modelBuilder.Entity<Menu>().HasData(
                new Menu { Id = 1, MenuTitle = "Home", Link = "home", Type = "Top" },
                new Menu { Id = 2, MenuTitle = "Shop", Link = "products", Type = "Top" },
                new Menu { Id = 3, MenuTitle = "Shop", Link = "shop", Type = "Top" },
                new Menu { Id = 4, MenuTitle = "Home", Link = "home", Type = "Bottom" }
            );

            // Seed Banner data
            modelBuilder.Entity<Banner>().HasData(
                new Banner { Id = 1, Title = "Welcome to our store", SubTitle = "We are an e-commerce store that sells a variety of products.", Position = "Slider", Priority = 1, ImageName = "dd8da7aa-57a0-4da8-8872-0d51338091c3.png", Link = "#" }
            );
        }
    }
}
