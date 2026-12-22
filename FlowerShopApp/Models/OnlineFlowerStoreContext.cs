using System;
using System.Collections.Generic;
using FlowerShopApp.Configuration;
using Microsoft.EntityFrameworkCore;

namespace FlowerShopApp.Models;

public partial class OnlineFlowerStoreContext : DbContext
{
    public OnlineFlowerStoreContext()
    {
    }

    public OnlineFlowerStoreContext(DbContextOptions<OnlineFlowerStoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Composition> Compositions { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplierProduct> SupplierProducts { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VActiveOrdersDetail> VActiveOrdersDetails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Если контекст создан через конструктор с DbContextOptions,
        // строку подключения повторно не задаём.
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(AppConfig.ConnectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Composition>(entity =>
        {
            entity.HasKey(e => e.IdComposition);

            entity.ToTable("Composition");

            entity.Property(e => e.IdComposition).HasColumnName("ID_Composition");
            entity.Property(e => e.ComponentId).HasColumnName("Component_ID");
            entity.Property(e => e.ProductId).HasColumnName("Product_ID");

            entity.HasOne(d => d.Component).WithMany(p => p.CompositionComponents)
                .HasForeignKey(d => d.ComponentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Composition_Product_Component");

            entity.HasOne(d => d.Product).WithMany(p => p.CompositionProducts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Composition_Product_Main");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(e => e.IdDelivery);

            entity.ToTable("Delivery");

            entity.Property(e => e.IdDelivery).HasColumnName("ID_Delivery");
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.HouseNumber)
                .HasMaxLength(10)
                .HasColumnName("House_Number");
            entity.Property(e => e.RecipientName)
                .HasMaxLength(100)
                .HasColumnName("Recipient_Name");
            entity.Property(e => e.RecipientPhone)
                .HasMaxLength(20)
                .HasColumnName("Recipient_Phone");
            entity.Property(e => e.Street).HasMaxLength(100);
            entity.Property(e => e.UserId).HasColumnName("User_ID");

            entity.HasOne(d => d.User).WithMany(p => p.Deliveries)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Delivery_Users");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.IdOrder);

            entity.ToTable("Orders", tb => tb.HasTrigger("tr_Orders_SoftDelete"));

            entity.Property(e => e.IdOrder).HasColumnName("ID_Order");
            entity.Property(e => e.DeliveryId).HasColumnName("Delivery_ID");
            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Order_Date");
            entity.Property(e => e.OrderStatus)
                .HasMaxLength(20)
                .HasDefaultValue("New")
                .HasColumnName("Order_Status");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(20)
                .HasColumnName("Payment_Method");
            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Pending")
                .HasColumnName("Payment_Status");

            entity.HasOne(d => d.Delivery).WithMany(p => p.Orders)
                .HasForeignKey(d => d.DeliveryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Orders_Delivery");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.IdOrderItem);

            entity.ToTable("Order_Items", tb => tb.HasTrigger("tr_OrderItems_UpdateStock"));

            entity.Property(e => e.IdOrderItem).HasColumnName("ID_Order_Item");
            entity.Property(e => e.OrderId).HasColumnName("Order_ID");
            entity.Property(e => e.ProductId).HasColumnName("Product_ID");
            entity.Property(e => e.UnitPrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Unit_Price");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Order_Items_Orders");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Order_Items_Products");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.IdProduct);

            entity.ToTable("Products");

            entity.Property(e => e.IdProduct).HasColumnName("ID_Product");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_At");
            entity.Property(e => e.IsAvailable)
                .HasDefaultValue(true)
                .HasColumnName("Is_Available");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StockQuantity).HasColumnName("Stock_Quantity");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.IdSupplier);

            entity.ToTable("Suppliers");

            entity.Property(e => e.IdSupplier).HasColumnName("ID_Supplier");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.ContactPerson)
                .HasMaxLength(100)
                .HasColumnName("Contact_Person");
            entity.Property(e => e.DeliveryTerms)
                .HasMaxLength(255)
                .HasColumnName("Delivery_Terms");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<SupplierProduct>(entity =>
        {
            entity.HasKey(e => e.IdSupplierProduct);

            entity.ToTable("Supplier_Products");

            entity.Property(e => e.IdSupplierProduct).HasColumnName("ID_Supplier_Product");
            entity.Property(e => e.ProductId).HasColumnName("Product_ID");
            entity.Property(e => e.PurchasePrice)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Purchase_Price");
            entity.Property(e => e.SupplierId).HasColumnName("Supplier_ID");

            entity.HasOne(d => d.Product).WithMany(p => p.SupplierProducts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Supplier_Products_Products");

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierProducts)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Supplier_Products_Suppliers");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser);

            entity.ToTable("Users");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534B8A638BE").IsUnique();

            entity.Property(e => e.IdUser).HasColumnName("ID_User");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasColumnName("First_Name");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("Last_Name");
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasDefaultValue("Client");
        });

        modelBuilder.Entity<VActiveOrdersDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Active_Orders_Details");

            entity.Property(e => e.ClientName)
                .HasMaxLength(101)
                .HasColumnName("Client_Name");
            entity.Property(e => e.FullAddress)
                .HasMaxLength(164)
                .HasColumnName("Full_Address");
            entity.Property(e => e.IdOrder).HasColumnName("ID_Order");
            entity.Property(e => e.OrderDate)
                .HasColumnType("datetime")
                .HasColumnName("Order_Date");
            entity.Property(e => e.OrderStatus)
                .HasMaxLength(20)
                .HasColumnName("Order_Status");
            entity.Property(e => e.RecipientPhone)
                .HasMaxLength(20)
                .HasColumnName("Recipient_Phone");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
