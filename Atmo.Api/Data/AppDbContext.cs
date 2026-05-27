using Atmo.Api.Data.Entities;
using Atmo.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Atmo.Api.Data;

public class AppDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options
    ) : base(options)
    {
    }

    public DbSet<ProductReview> ProductReviews => Set<ProductReview>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<WishlistItem> Wishlist => Set<WishlistItem>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<Address> Addresses => Set<Address>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.FirstName)
                .HasMaxLength(100);

            entity.Property(x => x.LastName)
                .HasMaxLength(100);

            entity.Property(x => x.MiddleName)
                .HasMaxLength(100);

            entity.Property(x => x.Gender)
                .HasMaxLength(20);

            entity.Property(x => x.PhoneNumber)
                .HasMaxLength(30);

            entity.Property(x => x.BirthDate)
                .HasColumnType("date");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(x => x.Price)
                .HasColumnType("numeric(10,2)");

            entity.Property(x => x.OldPrice)
                .HasColumnType("numeric(10,2)");

            entity.Property(x => x.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(x => x.Brand)
                .HasMaxLength(255);

            entity.Property(x => x.Barcode)
                .HasMaxLength(100);

            entity.Property(x => x.Category)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(x => x.Volume)
                .HasMaxLength(100);

            entity.Property(x => x.Rating)
                .HasColumnType("numeric(3,2)");

            entity.Property(x => x.Images)
                .HasColumnType("text[]");

            entity.Property(x => x.ProductType)
    .HasMaxLength(100);

            entity.Property(x => x.Gender)
                .HasMaxLength(100);

            entity.Property(x => x.HairType)
                .HasMaxLength(100);

            entity.Property(x => x.CompositionFeature)
                .HasMaxLength(200);

            entity.Property(x => x.Country)
                .HasMaxLength(100);

            entity.Property(x => x.IsSale)
                .HasDefaultValue(false);

            entity.Property(x => x.InStock)
                .HasDefaultValue(true);
        });

        modelBuilder.Entity<ProductReview>(entity =>
        {
            entity.ToTable("ProductReviews");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired();

            entity.Property(x => x.Email)
                .IsRequired();

            entity.Property(x => x.Text)
                .IsRequired();

            entity.Property(x => x.Images)
                .HasColumnType("text[]");

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.ProductId);
        });

        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.ToTable("CartItems");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.ProductName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(x => x.ProductImageUrl)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(x => x.Price)
                .HasColumnType("numeric(10,2)");

            entity.Property(x => x.Volume)
                .HasMaxLength(100);

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => new
            {
                x.UserId,
                x.ProductId,
                x.Volume
            });
        });

        modelBuilder.Entity<WishlistItem>(entity =>
        {
            entity.ToTable("Wishlist");

            entity.HasKey(x => x.Id);

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.ProductId);

            entity.HasIndex(x => new
            {
                x.UserId,
                x.ProductId
            }).IsUnique();
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.OrderNumber)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.Total)
                .HasColumnType("numeric(10,2)");

            entity.Property(x => x.Status)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.UserId);

            entity.HasIndex(x => x.OrderNumber);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.ProductName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(x => x.ProductImage)
                .HasMaxLength(500);

            entity.Property(x => x.Volume)
                .HasMaxLength(100);

            entity.Property(x => x.Price)
                .HasColumnType("numeric(10,2)");

            entity.HasIndex(x => x.OrderId);
        });

        modelBuilder.Entity<Address>(entity =>
        {
            entity.ToTable("Addresses");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.City)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(x => x.AddressLine)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(x => x.Type)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.UserId);
        });
    }
}