using ClothingCommerce.Api.Models;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface IProductVariantRepository
{
    Task<IEnumerable<ProductVariant>> GetAllAsync();

    Task<IEnumerable<ProductVariant>> GetByProductIdAsync(int productId);

    Task<ProductVariant?> GetByIdAsync(int productVariantId);

    Task<ProductVariant?> GetBySkuAsync(string sku);

    Task<bool> ProductExistsAsync(int productId);

    Task<bool> SizeExistsAsync(int sizeId);

    Task<bool> ColorExistsAsync(int colorId);

    Task AddAsync(ProductVariant variant);

    void Update(ProductVariant variant);

    void Delete(ProductVariant variant);
}
