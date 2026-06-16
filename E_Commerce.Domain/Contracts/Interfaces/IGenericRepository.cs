using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Contracts.Interfaces
{
    // Generic repository contract — defined in Domain, implemented in Infrastructure
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
    }
}
