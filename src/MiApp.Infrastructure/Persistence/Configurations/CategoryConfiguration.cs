// Infrastructure/Persistence/Configurations/CategoryConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiApp.Domain.Entities;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
	// GUIDs fijos para datos semilla estables entre migraciones
	private static readonly Guid ElectronicaId =
		new("a1b2c3d4-0000-0000-0000-000000000001");

	private static readonly Guid RopaId =
		new("a1b2c3d4-0000-0000-0000-000000000002");

	private static readonly Guid HogarId =
		new("a1b2c3d4-0000-0000-0000-000000000003");

	public void Configure(EntityTypeBuilder<Category> builder)
	{
		builder.ToTable("Categories");
		builder.HasKey(c => c.Id);
		builder.Property(c => c.Id).ValueGeneratedNever();
		builder.Property(c => c.Name).IsRequired().HasMaxLength(100);

		// HasData con tipo anónimo evita setters públicos en la entidad.
		builder.HasData(
			new { Id = ElectronicaId, Name = "Electrónica" },
			new { Id = RopaId, Name = "Ropa" },
			new { Id = HogarId, Name = "Hogar" }
		);
	}
}
