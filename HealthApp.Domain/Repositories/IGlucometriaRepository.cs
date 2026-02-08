

namespace HealthApp.Domain.Repositories
{
    public interface IGlucometriaRepository
    {
        Task<Glucometria?> GetByIdAsync(Guid id);
        Task<IEnumerable<Glucometria>> GetByUserIdAsync(Guid userId);
        Task AddAsync(Glucometria glucometria);
        Task UpdateAsync(Glucometria glucometria);
        Task DeleteAsync(Guid id);
    }
}
