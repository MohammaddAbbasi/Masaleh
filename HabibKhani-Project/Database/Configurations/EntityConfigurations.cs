using CoreApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Database.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.FullName).HasMaxLength(150).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(150).IsRequired();
        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.PhoneNumber).HasMaxLength(20).IsRequired();
        builder.Property(u => u.PasswordHash).HasMaxLength(256).IsRequired();
        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(u => u.DefaultAddress).HasMaxLength(500);
        builder.Property(u => u.IsActive).HasDefaultValue(true);
        builder.Property(u => u.CreatedAt).IsRequired();
    }
}

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(c => c.Name).IsUnique();

        builder.Property(c => c.Slug).HasMaxLength(120).IsRequired();
        builder.HasIndex(c => c.Slug).IsUnique();

        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.IconName).HasMaxLength(50).HasDefaultValue("box");
        builder.Property(c => c.DisplayOrder).HasDefaultValue(0);
        builder.Property(c => c.IsActive).HasDefaultValue(true);
    }
}

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Sku).HasMaxLength(50).IsRequired();
        builder.HasIndex(p => p.Sku).IsUnique();

        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Brand).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Unit).HasMaxLength(60).IsRequired();
        builder.Property(p => p.Price).HasPrecision(18, 2).IsRequired();
        builder.Property(p => p.StockQuantity).IsRequired();
        builder.Property(p => p.MinStockAlert).HasDefaultValue(10);
        builder.Property(p => p.WeightKg).HasPrecision(10, 2);
        builder.Property(p => p.ShortDescription).HasMaxLength(400).IsRequired();
        builder.Property(p => p.ImageUrl).HasMaxLength(300);
        builder.Property(p => p.IsFeatured).HasDefaultValue(false);
        builder.Property(p => p.IsActive).HasDefaultValue(true);
        builder.Property(p => p.CreatedAt).IsRequired();
        builder.Property(p => p.UpdatedAt).IsRequired();

        builder.HasIndex(p => new { p.CategoryId, p.IsActive });

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProductSpecificationConfiguration : IEntityTypeConfiguration<ProductSpecification>
{
    public void Configure(EntityTypeBuilder<ProductSpecification> builder)
    {
        builder.ToTable("ProductSpecifications");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name).HasMaxLength(100).IsRequired();
        builder.Property(s => s.Value).HasMaxLength(200).IsRequired();
        builder.Property(s => s.Unit).HasMaxLength(40);
        builder.Property(s => s.DisplayOrder).HasDefaultValue(0);

        builder.HasOne(s => s.Product)
            .WithMany(p => p.Specifications)
            .HasForeignKey(s => s.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.OrderNumber).HasMaxLength(30).IsRequired();
        builder.HasIndex(o => o.OrderNumber).IsUnique();

        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(o => o.PaymentMethod).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(o => o.SubTotal).HasPrecision(18, 2).IsRequired();
        builder.Property(o => o.ShippingCost).HasPrecision(18, 2).IsRequired();
        builder.Property(o => o.TotalAmount).HasPrecision(18, 2).IsRequired();

        builder.Property(o => o.ReceiverName).HasMaxLength(150).IsRequired();
        builder.Property(o => o.ReceiverPhone).HasMaxLength(20).IsRequired();
        builder.Property(o => o.Province).HasMaxLength(80).IsRequired();
        builder.Property(o => o.City).HasMaxLength(80).IsRequired();
        builder.Property(o => o.ShippingAddress).HasMaxLength(500).IsRequired();
        builder.Property(o => o.PostalCode).HasMaxLength(20);
        builder.Property(o => o.CustomerNote).HasMaxLength(500);
        builder.Property(o => o.AdminNote).HasMaxLength(500);
        builder.Property(o => o.CreatedAt).IsRequired();
        builder.Property(o => o.UpdatedAt).IsRequired();

        builder.HasIndex(o => new { o.UserId, o.CreatedAt });

        builder.HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.ProductName).HasMaxLength(200).IsRequired();
        builder.Property(i => i.ProductSku).HasMaxLength(50).IsRequired();
        builder.Property(i => i.Unit).HasMaxLength(60).IsRequired();
        builder.Property(i => i.UnitPrice).HasPrecision(18, 2).IsRequired();
        builder.Property(i => i.Quantity).IsRequired();
        builder.Property(i => i.LineTotal).HasPrecision(18, 2).IsRequired();

        builder.HasOne(i => i.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class EstimationFormulaConfiguration : IEntityTypeConfiguration<EstimationFormula>
{
    public void Configure(EntityTypeBuilder<EstimationFormula> builder)
    {
        builder.ToTable("EstimationFormulas");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.OperationCode).HasMaxLength(50).IsRequired();
        builder.Property(f => f.OperationTitle).HasMaxLength(150).IsRequired();
        builder.Property(f => f.VariantKey).HasMaxLength(50).IsRequired();
        builder.Property(f => f.VariantLabel).HasMaxLength(100).IsRequired();
        builder.Property(f => f.MaterialName).HasMaxLength(150).IsRequired();
        builder.Property(f => f.Unit).HasMaxLength(60).IsRequired();
        builder.Property(f => f.QuantityPerUnit).HasPrecision(14, 4).IsRequired();
        builder.Property(f => f.BaseInputUnit).HasMaxLength(40).IsRequired();
        builder.Property(f => f.DefaultWastePercent).HasPrecision(5, 2).IsRequired();
        builder.Property(f => f.Notes).HasMaxLength(300);
        builder.Property(f => f.IsActive).HasDefaultValue(true);

        builder.HasIndex(f => new { f.OperationCode, f.VariantKey });

        builder.HasOne(f => f.Product)
            .WithMany(p => p.EstimationFormulas)
            .HasForeignKey(f => f.ProductId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

public class EstimationRecordConfiguration : IEntityTypeConfiguration<EstimationRecord>
{
    public void Configure(EntityTypeBuilder<EstimationRecord> builder)
    {
        builder.ToTable("EstimationRecords");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.ProjectTitle).HasMaxLength(200).IsRequired();
        builder.Property(r => r.OperationCode).HasMaxLength(50).IsRequired();
        builder.Property(r => r.OperationTitle).HasMaxLength(150).IsRequired();
        builder.Property(r => r.VariantLabel).HasMaxLength(100).IsRequired();
        builder.Property(r => r.AreaOrVolume).HasPrecision(12, 2).IsRequired();
        builder.Property(r => r.InputUnit).HasMaxLength(40).IsRequired();
        builder.Property(r => r.ThicknessCm).HasPrecision(8, 2);
        builder.Property(r => r.WastePercent).HasPrecision(5, 2).IsRequired();
        builder.Property(r => r.EstimatedTotalCost).HasPrecision(18, 2).IsRequired();
        builder.Property(r => r.ResultJson).IsRequired();
        builder.Property(r => r.CreatedAt).IsRequired();

        builder.HasIndex(r => new { r.UserId, r.CreatedAt });

        builder.HasOne(r => r.User)
            .WithMany(u => u.EstimationRecords)
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
