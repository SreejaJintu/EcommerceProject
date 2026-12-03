using ClothingCommerce.Api.DTOs.ProductImages;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface IProductImageService
{
    Task<IEnumerable<ProductImageResponseDto>> GetAllAsync();

    Task<IEnumerable<ProductImageResponseDto>> GetByProductIdAsync(int productId);

    Task<ProductImageResponseDto> GetByIdAsync(int productImageId);

    Task<ProductImageResponseDto> CreateAsync(ProductImageCreateDto dto);

    Task UpdateAsync(int productImageId, ProductImageUpdateDto dto);

    Task DeleteAsync(int productImageId);
}
