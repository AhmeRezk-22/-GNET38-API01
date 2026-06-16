using E_Commerce.Application.Services.Interfaces;
using E_Commerce.Domain.Contracts.Interfaces;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
            => _unitOfWork = unitOfWork;

        public async Task<IReadOnlyList<Product>> GetAllProductsAsync()
            => await _unitOfWork.Repository<Product>().GetAllAsync();

        public async Task<Product?> GetProductByIdAsync(int id)
            => await _unitOfWork.Repository<Product>().GetByIdAsync(id);

        public async Task<IReadOnlyList<ProductBrand>> GetAllBrandsAsync()
            => await _unitOfWork.Repository<ProductBrand>().GetAllAsync();

        public async Task<IReadOnlyList<ProductType>> GetAllTypesAsync()
            => await _unitOfWork.Repository<ProductType>().GetAllAsync();
    }
}
