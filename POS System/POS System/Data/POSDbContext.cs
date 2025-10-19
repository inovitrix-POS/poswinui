using System;
using Microsoft.EntityFrameworkCore;
using POS_System.Data.Entities;

namespace POS_System.Data;

public class POSDbContext : DbContext
{
    public POSDbContext(DbContextOptions<POSDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<SaleItem> SaleItems { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public DbSet<PurchaseOrderItem> PurchaseOrderItems { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Shift> Shifts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            
            entity.HasOne(e => e.Role)
                  .WithMany(r => r.Users)
                  .HasForeignKey(e => e.RoleId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Role configuration
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // AuditLog configuration
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => new { e.EntityType, e.EntityId });
            
            entity.HasOne(e => e.User)
                  .WithMany(u => u.AuditLogs)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SKU).IsUnique();
            entity.HasIndex(e => e.Barcode).IsUnique();
            entity.HasIndex(e => e.Name);
            
            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Products)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Customer configuration
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Phone);
            entity.HasIndex(e => e.Email);
            entity.HasIndex(e => e.Name);
        });

        // Sale configuration
        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SaleNumber).IsUnique();
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.SaleDate);
            
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
                  
            entity.HasOne(e => e.Customer)
                  .WithMany(c => c.Sales)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.SetNull);
                  
            entity.HasOne(e => e.Employee)
                  .WithMany(emp => emp.Sales)
                  .HasForeignKey(e => e.EmployeeId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // SaleItem configuration
        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.HasOne(e => e.Sale)
                  .WithMany(s => s.SaleItems)
                  .HasForeignKey(e => e.SaleId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.HasOne(e => e.Product)
                  .WithMany()
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Supplier configuration
        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Email);
        });

        // PurchaseOrder configuration
        modelBuilder.Entity<PurchaseOrder>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.OrderNumber).IsUnique();
            entity.HasIndex(e => e.OrderDate);
            
            entity.HasOne(e => e.Supplier)
                  .WithMany(s => s.PurchaseOrders)
                  .HasForeignKey(e => e.SupplierId)
                  .OnDelete(DeleteBehavior.Restrict);
                  
            entity.HasOne(e => e.User)
                  .WithMany()
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // PurchaseOrderItem configuration
        modelBuilder.Entity<PurchaseOrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.HasOne(e => e.PurchaseOrder)
                  .WithMany(po => po.PurchaseOrderItems)
                  .HasForeignKey(e => e.PurchaseOrderId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.HasOne(e => e.Product)
                  .WithMany()
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Employee configuration
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.EmployeeCode).IsUnique();
            entity.HasIndex(e => e.UserId).IsUnique();
            
            entity.HasOne(e => e.User)
                  .WithOne()
                  .HasForeignKey<Employee>(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Shift configuration
        modelBuilder.Entity<Shift>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ShiftDate);
            entity.HasIndex(e => new { e.EmployeeId, e.ShiftDate });
            
            entity.HasOne(e => e.Employee)
                  .WithMany(emp => emp.Shifts)
                  .HasForeignKey(e => e.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Seed default data
        SeedDefaultRoles(modelBuilder);
        SeedDefaultCategories(modelBuilder);
        SeedSampleProducts(modelBuilder);
        SeedSampleSuppliers(modelBuilder);
    }

    private static void SeedDefaultRoles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = 1,
                Name = "Admin",
                Description = "Full system access",
                Permissions = "{\"CanManageUsers\":true,\"CanManageProducts\":true,\"CanProcessSales\":true,\"CanViewReports\":true,\"CanManageSystem\":true}",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = 2,
                Name = "Manager",
                Description = "Management functions and reports",
                Permissions = "{\"CanManageUsers\":false,\"CanManageProducts\":true,\"CanProcessSales\":true,\"CanViewReports\":true,\"CanManageSystem\":false}",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new Role
            {
                Id = 3,
                Name = "Cashier",
                Description = "Sales operations only",
                Permissions = "{\"CanManageUsers\":false,\"CanManageProducts\":false,\"CanProcessSales\":true,\"CanViewReports\":false,\"CanManageSystem\":false}",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        );
    }

    private static void SeedDefaultCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "General", Description = "General products", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Category { Id = 2, Name = "Electronics", Description = "Electronic items", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Category { Id = 3, Name = "Clothing", Description = "Apparel and accessories", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Category { Id = 4, Name = "Food & Beverages", Description = "Food and drink items", IsActive = true, CreatedAt = DateTime.UtcNow }
        );
    }

    private static void SeedSampleProducts(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop", Description = "Gaming Laptop", Price = 999.99m, CategoryId = 2, StockQuantity = 10, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = 2, Name = "T-Shirt", Description = "Cotton T-Shirt", Price = 19.99m, CategoryId = 3, StockQuantity = 50, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = 3, Name = "Coffee", Description = "Premium Coffee", Price = 12.99m, CategoryId = 4, StockQuantity = 25, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = 4, Name = "Mouse", Description = "Wireless Mouse", Price = 29.99m, CategoryId = 2, StockQuantity = 30, IsActive = true, CreatedAt = DateTime.UtcNow },
            new Product { Id = 5, Name = "Jeans", Description = "Blue Jeans", Price = 49.99m, CategoryId = 3, StockQuantity = 20, IsActive = true, CreatedAt = DateTime.UtcNow }
        );
    }

    private static void SeedSampleSuppliers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supplier>().HasData(
            new Supplier { Id = 1, Name = "Tech Supplies Ltd", ContactPerson = "John Smith", Phone = "+91-9876543210", Email = "john@techsupplies.com", Address = "123 Tech Street", City = "Mumbai", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Supplier { Id = 2, Name = "Fashion Wholesale", ContactPerson = "Sarah Johnson", Phone = "+91-9876543211", Email = "sarah@fashionwholesale.com", Address = "456 Fashion Ave", City = "Delhi", IsActive = true, CreatedAt = DateTime.UtcNow },
            new Supplier { Id = 3, Name = "Food Distributors", ContactPerson = "Mike Wilson", Phone = "+91-9876543212", Email = "mike@fooddist.com", Address = "789 Food Plaza", City = "Bangalore", IsActive = true, CreatedAt = DateTime.UtcNow }
        );
    }
}