using Atmo.Api.Data.Entities;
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

    /// ✅ TABLES
    public DbSet<WishlistItem> WishlistItems
        => Set<WishlistItem>();

    public DbSet<CartItem> CartItems
        => Set<CartItem>();

    public DbSet<Product> Products
        => Set<Product>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder
    )
    {
        base.OnModelCreating(modelBuilder);

        /// ✅ USERS
        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(x => x.Email)
                .HasMaxLength(256);

            entity.Property(x => x.NormalizedEmail)
                .HasMaxLength(256);

            entity.Property(x => x.UserName)
                .HasMaxLength(256);

            entity.Property(x => x.NormalizedUserName)
                .HasMaxLength(256);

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

        /// ✅ ROLES
        modelBuilder.Entity<ApplicationRole>(entity =>
        {
            entity.Property(x => x.Name)
                .HasMaxLength(256);

            entity.Property(x => x.NormalizedName)
                .HasMaxLength(256);
        });

        /// ✅ CART
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.ToTable("CartItems");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.ProductName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(x => x.ProductImageUrl)
                .HasMaxLength(500);

            entity.Property(x => x.Price)
                .HasColumnType("numeric(10,2)");

            entity.Property(x => x.Volume)
                .HasMaxLength(100);

            entity.Property(x => x.Quantity)
                .IsRequired();

            entity.Property(x => x.CreatedAt)
                .IsRequired();

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.UserId);

            entity.HasIndex(x => new
            {
                x.UserId,
                x.ProductId,
                x.Volume
            });
        });

        /// ✅ WISHLIST
        modelBuilder.Entity<WishlistItem>(entity =>
        {
            entity.ToTable("WishlistItems");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.UserId)
                .IsRequired();

            entity.Property(x => x.ProductId)
                .IsRequired();

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(x => x.UserId);

            entity.HasIndex(x => new
            {
                x.UserId,
                x.ProductId
            }).IsUnique();
        });

        /// ✅ PRODUCTS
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
                .HasMaxLength(500);

            entity.Property(x => x.Description);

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

            entity.Property(x => x.CreatedAt)
                .IsRequired();

            entity.Property(x => x.Images)
                .HasColumnType("text[]");
        });
    }
}