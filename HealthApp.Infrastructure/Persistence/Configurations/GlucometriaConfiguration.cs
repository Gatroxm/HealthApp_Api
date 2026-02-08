namespace HealthApp.Infrastructure.Persistence.Configurations;

public class GlucometriaConfiguration : IEntityTypeConfiguration<Glucometria>
{
    public void Configure(EntityTypeBuilder<Glucometria> builder)
    {
        builder.ToTable("Glucometrias");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Valor)
            .IsRequired();

        builder.Property(x => x.FechaHora)
            .IsRequired();

        builder.Property(x => x.Nota)
            .HasMaxLength(500);

        builder.Property(x => x.UserId)
            .IsRequired();
    }
}
