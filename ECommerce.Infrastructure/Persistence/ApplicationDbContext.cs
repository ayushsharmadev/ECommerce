using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace ECommerce.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductImage> ProductImages => Set<ProductImage>();

    public DbSet<Inventory> Inventories => Set<Inventory>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<Cart> Carts => Set<Cart>();

    public DbSet<CartItem> CartItems => Set<CartItem>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<Payment> Payments => Set<Payment>();

    public DbSet<UserAddress> UserAddresses { get; set; }

    public DbSet<WishlistItem> WishlistItems { get; set; }

    public DbSet<Language> Languages => Set<Language>();

    public DbSet<Translation> Translations => Set<Translation>();

    public DbSet<Currency> Currencies => Set<Currency>();

    public DbSet<LanguageKey> LanguageKeys => Set<LanguageKey>();

    public DbSet<InventoryReservation> InventoryReservations => Set<InventoryReservation>();

    public DbSet<RazorpayWebhookEvent> RazorpayWebhookEvents => Set<RazorpayWebhookEvent>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly());

        modelBuilder.Entity<Role>().HasData(

      new Role
      {
          Id = 1,
          Name = "Admin"
      },

      new Role
      {
          Id = 2,
          Name = "Customer"
      }
  );

        modelBuilder.Entity<Translation>()
  .HasIndex(x => new { x.LanguageId, x.LanguageKeyId })
  .IsUnique();



        base.OnModelCreating(modelBuilder);
    }

}


