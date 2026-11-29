using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Infrastructure.Persistence.Configurations;

public class ProductMappingConfiguration
    : IEntityTypeConfiguration<ProductMapping>
{
    public void Configure(EntityTypeBuilder<ProductMapping> builder)
    {
        // Configure the ProductMapping entity to map to the "product_mappings" table in the database
        builder.ToTable("product_mappings");

        // Configure the primary key for the ProductMapping entity
        builder.HasKey(mapping => mapping.Id);

        // Configure the properties of the ProductMapping entity with their respective constraints
        builder.Property(mapping => mapping.Id)
            .ValueGeneratedOnAdd();

        builder.Property(mapping => mapping.StoreId)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(mapping => mapping.Provider)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(mapping => mapping.ExternalItemId)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(mapping => mapping.PosProductId)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(mapping => mapping.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<PosProduct>()
            .WithMany()
            .HasForeignKey(mapping => mapping.PosProductId)
            .OnDelete(DeleteBehavior.Restrict);

        // Intentionally no unique index:
        // duplicate prevention will be handled transactionally.
    }
}