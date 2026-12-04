using ClothingCommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ClothingCommerce.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Database tables
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Size> Sizes => Set<Size>();
    public DbSet<Color> Colors => Set<Color>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
     
    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<CustomerAddress> CustomerAddresses => Set<CustomerAddress>();
    
    public DbSet<Cart> Carts => Set<Cart>();
public DbSet<CartItem> CartItems => Set<CartItem>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);
            entity.Property(c => c.CategoryName).IsRequired().HasMaxLength(100);

            entity.HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(b => b.BrandId);
            entity.Property(b => b.BrandName).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Size>(entity =>
        {
            entity.HasKey(s => s.SizeId);
            entity.Property(s => s.SizeName).IsRequired().HasMaxLength(20);
        });

        modelBuilder.Entity<Color>(entity =>
        {
            entity.HasKey(c => c.ColorId);
            entity.Property(c => c.ColorName).IsRequired().HasMaxLength(50);
            entity.Property(c => c.HexCode).HasMaxLength(7);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);
            entity.Property(p => p.ProductName).IsRequired().HasMaxLength(200);

            entity.HasOne(p => p.Category)
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductVariant>(entity =>
        {
            entity.HasKey(v => v.ProductVariantId);
            entity.Property(v => v.SKU).IsRequired().HasMaxLength(50);
            entity.HasIndex(v => v.SKU).IsUnique();
            entity.Property(v => v.Price).HasPrecision(18, 2);

            entity.HasOne(v => v.Product)
                .WithMany(p => p.ProductVariants)
                .HasForeignKey(v => v.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(v => v.Size)
                .WithMany(s => s.ProductVariants)
                .HasForeignKey(v => v.SizeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(v => v.Color)
                .WithMany(c => c.ProductVariants)
                .HasForeignKey(v => v.ColorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductImage>(entity =>
        {
            entity.HasKey(i => i.ProductImageId);
            entity.Property(i => i.ImageUrl).IsRequired().HasMaxLength(500);

            entity.HasOne(i => i.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });
      
        modelBuilder.Entity<Customer>(entity =>
{
    entity.HasKey(c => c.CustomerId);

    entity.Property(c => c.FullName)
        .IsRequired()
        .HasMaxLength(100);

    entity.Property(c => c.Email)
        .IsRequired()
        .HasMaxLength(254);

    entity.HasIndex(c => c.Email)
        .IsUnique();

    entity.Property(c => c.PhoneNumber)
        .IsRequired()
        .HasMaxLength(20);

    entity.Property(c => c.PasswordHash)
        .IsRequired()
        .HasMaxLength(500);
});
   
   modelBuilder.Entity<CustomerAddress>(entity =>
{
    entity.HasKey(a => a.AddressId);

    entity.Property(a => a.AddressType)
        .IsRequired()
        .HasMaxLength(20);

    entity.Property(a => a.FullName)
        .IsRequired()
        .HasMaxLength(100);

    entity.Property(a => a.PhoneNumber)
        .IsRequired()
        .HasMaxLength(20);

    entity.Property(a => a.AddressLine1)
        .IsRequired()
        .HasMaxLength(200);

    entity.Property(a => a.AddressLine2)
        .HasMaxLength(200);

    entity.Property(a => a.City)
        .IsRequired()
        .HasMaxLength(100);

    entity.Property(a => a.State)
        .IsRequired()
        .HasMaxLength(100);

    entity.Property(a => a.PostalCode)
        .IsRequired()
        .HasMaxLength(10);

    entity.Property(a => a.Country)
        .IsRequired()
        .HasMaxLength(100);

    entity.HasOne(a => a.Customer)
        .WithMany()
        .HasForeignKey(a => a.CustomerId)
        .OnDelete(DeleteBehavior.Cascade);

    entity.HasIndex(a => a.CustomerId);
});

modelBuilder.Entity<Cart>(entity =>
{
    entity.HasKey(c => c.CartId);

    // One customer can have only one cart
    entity.HasOne(c => c.Customer)
        .WithOne()
        .HasForeignKey<Cart>(c => c.CustomerId)
        .OnDelete(DeleteBehavior.Cascade);

    // Ensure one cart per customer
    entity.HasIndex(c => c.CustomerId)
        .IsUnique();
});

modelBuilder.Entity<CartItem>(entity =>
{
    entity.HasKey(ci => ci.CartItemId);

    entity.Property(ci => ci.Quantity)
        .IsRequired();

    // One cart can contain multiple cart items
    entity.HasOne(ci => ci.Cart)
        .WithMany(c => c.CartItems)
        .HasForeignKey(ci => ci.CartId)
        .OnDelete(DeleteBehavior.Cascade);

    // Each cart item references a product variant
    entity.HasOne(ci => ci.ProductVariant)
        .WithMany()
        .HasForeignKey(ci => ci.ProductVariantId)
        .OnDelete(DeleteBehavior.Restrict);

    // Prevent duplicate variants in the same cart
    entity.HasIndex(ci => new { ci.CartId, ci.ProductVariantId })
        .IsUnique();
});
    }
}
