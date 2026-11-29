using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Infrastructure.Persistence.Configurations;

public class PosProductConfiguration : IEntityTypeConfiguration<PosProduct>
{
    public void Configure(EntityTypeBuilder<PosProduct> builder)
    {
        // Configure the PosProduct entity to map to the "pos_products" table in the database
        builder.ToTable("pos_products");

        // Configure the primary key for the PosProduct entity
        builder.HasKey(product => product.Id);

        // Configure the properties of the PosProduct entity with their respective constraints
        builder.Property(product => product.Id)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(product => product.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(product => product.Price)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(product => product.IsActive)
            .IsRequired();
    }
}