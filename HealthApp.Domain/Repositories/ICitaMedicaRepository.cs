namespace HealthApp.Domain.Repositories
{
    public interface ICitaMedicaRepository
    {
        Task<CitaMedica?> GetByIdAsync(Guid id);
        Task<IEnumerable<CitaMedica>> GetByUserIdAsync(Guid userId);
        Task AddAsync(CitaMedica cita);
        Task UpdateAsync(CitaMedica cita);
        Task DeleteAsync(Guid id);
    }
}
