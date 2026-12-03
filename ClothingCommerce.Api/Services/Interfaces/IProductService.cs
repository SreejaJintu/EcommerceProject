using ClothingCommerce.Api.DTOs.Products;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductResponseDto>> GetAllAsync();
    Task<ProductResponseDto> GetByIdAsync(int productId);
    Task<ProductResponseDto> CreateAsync(ProductCreateDto dto);
    Task UpdateAsync(int productId, ProductUpdateDto dto);
    Task DeleteAsync(int productId);
}
