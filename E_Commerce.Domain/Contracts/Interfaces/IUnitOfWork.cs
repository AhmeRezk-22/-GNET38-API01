using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Contracts.Interfaces
{
    // Unit of Work contract — single entry point into all repositories
    public interface IUnitOfWork
    {
        IGenericRepository<T> Repository<T>() where T : BaseEntity;
    }
}
