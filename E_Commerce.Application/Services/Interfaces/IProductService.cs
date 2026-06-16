using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services.Interfaces
{
    public interface IProductService
    {
        Task<IReadOnlyList<Product>>      GetAllProductsAsync();
        Task<Product?>                    GetProductByIdAsync(int id);
        Task<IReadOnlyList<ProductBrand>> GetAllBrandsAsync();
        Task<IReadOnlyList<ProductType>>  GetAllTypesAsync();
    }
}
