using E_Commerce.Domain.Contracts.Interfaces;
using E_Commerce.Domain.Entities;
using E_Commerce.Infrastructure.Data;

namespace E_Commerce.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext                    _context;
        private readonly Dictionary<string, object>     _repositories = new();

        public UnitOfWork(AppDbContext context)
            => _context = context;

        public IGenericRepository<T> Repository<T>() where T : BaseEntity
        {
            var typeName = typeof(T).Name;

            if (!_repositories.ContainsKey(typeName))
                _repositories[typeName] = new GenericRepository<T>(_context);

            return (IGenericRepository<T>)_repositories[typeName];
        }
    }
}
