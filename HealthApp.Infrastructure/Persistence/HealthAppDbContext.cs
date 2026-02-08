
namespace HealthApp.Infrastructure.Persistence;

public class HealthAppDbContext : DbContext
{
    public HealthAppDbContext(DbContextOptions<HealthAppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Glucometria> Glucometrias => Set<Glucometria>();
    public DbSet<CitaMedica> CitasMedicas => Set<CitaMedica>();
    public DbSet<ExamenSangre> ExamenesSangre => Set<ExamenSangre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(HealthAppDbContext).Assembly
        );
    }
}
