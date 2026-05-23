// Infrastructure/Persistence/Configurations/ProductConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiApp.Domain.Entities;
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever(); // Guid generado en Domain
        builder.Property(p => p.Name)
        .IsRequired()
        .HasMaxLength(200);
        builder.Property(p => p.Description)
        .HasMaxLength(2000);
        builder.Property(p => p.Price)
        .IsRequired()
        .HasColumnType("decimal(18,2)"); // precisión monetaria
        builder.Property(p => p.Stock)
        .IsRequired()
        .HasDefaultValue(0);
        builder.Property(p => p.CategoryId).IsRequired();
        builder.Property(p => p.CreatedAt).IsRequired();

        builder.HasOne<Category>()
        .WithMany(c => c.Products)
        .HasForeignKey(p => p.CategoryId)
        .OnDelete(DeleteBehavior.Restrict);

        // Índice para búsquedas rápidas por nombre
        builder.HasIndex(p => p.Name);
        builder.HasIndex(p => p.CategoryId);
    }
}
