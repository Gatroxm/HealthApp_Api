

namespace HealthApp.Domain.Repositories
{
    public interface IExamenSangreRepository
    {
        Task<ExamenSangre?> GetByIdAsync(Guid id);
        Task<IEnumerable<ExamenSangre>> GetByUserIdAsync(Guid userId);
        Task AddAsync(ExamenSangre examen);
        Task UpdateAsync(ExamenSangre examen);
        Task DeleteAsync(Guid id);
    }
}
