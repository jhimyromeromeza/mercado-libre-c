using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Humanizer;
using Microsoft.EntityFrameworkCore;
namespace Mercado_libre.API.Shared.Infrastructure.Persistence.EFC.Configuration;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddCreatedUpdatedInterceptor();
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PremiumOrder.Domain.Model.Aggregate.PremiumOrder>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Id).IsRequired().ValueGeneratedOnAdd();
            entity.Property(n => n.OrderId).IsRequired();
            entity.OwnsOne(n => n.Email, email =>
            {
                email.Property(e => e.CustomerEmail)
                    .HasColumnName("email")
                    .IsRequired();
            });
            entity.Property(n => n.ProductId).IsRequired();
            entity.Property(n => n.EShippingType)
                .HasConversion<string>()
                .HasColumnName("shipping_type")
                .IsRequired();
            entity.Property(n => n.WareHouse).IsRequired();

        });

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (entityType.IsOwned())
                continue;
            // Columns to snake_case
            foreach (var property in entityType.GetProperties())
            {
                property.SetColumnName(property.Name.Underscore().ToLowerInvariant());
            }

            // Tables to snake_case plural
            var desiredTableName = entityType.ClrType.Name
                .Pluralize()
                .Underscore()
                .ToLowerInvariant();

            entityType.SetTableName(desiredTableName);
        }
    }
}