using ClothingCommerce.Api.Models;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int productId);

    Task<bool> CategoryExistsAsync(int categoryId);
    Task<bool> BrandExistsAsync(int brandId);

    Task AddAsync(Product product);
    void Update(Product product);
    void Delete(Product product);
}
