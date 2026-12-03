using ClothingCommerce.Api.Models;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface IProductImageRepository
{
    Task<IEnumerable<ProductImage>> GetAllAsync();

    Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId);

    Task<ProductImage?> GetByIdAsync(int productImageId);

    Task<bool> ProductExistsAsync(int productId);

    Task<ProductImage?> GetPrimaryImageAsync(int productId);

    Task AddAsync(ProductImage image);

    void Update(ProductImage image);

    void Delete(ProductImage image);
}
