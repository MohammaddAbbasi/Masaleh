using CoreApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace Database.Context;

public class MasalehDbContext : DbContext
{
    public MasalehDbContext(DbContextOptions<MasalehDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSpecification> ProductSpecifications => Set<ProductSpecification>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<EstimationFormula> EstimationFormulas => Set<EstimationFormula>();
    public DbSet<EstimationRecord> EstimationRecords => Set<EstimationRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MasalehDbContext).Assembly);
    }
}
