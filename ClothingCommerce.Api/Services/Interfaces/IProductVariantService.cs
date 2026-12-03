using ClothingCommerce.Api.DTOs.ProductVariants;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface IProductVariantService
{
    Task<IEnumerable<ProductVariantResponseDto>> GetAllAsync();

    Task<IEnumerable<ProductVariantResponseDto>> GetByProductIdAsync(int productId);

    Task<ProductVariantResponseDto> GetByIdAsync(int productVariantId);

    Task<ProductVariantResponseDto> CreateAsync(ProductVariantCreateDto dto);

    Task UpdateAsync(int productVariantId, ProductVariantUpdateDto dto);

    Task DeleteAsync(int productVariantId);
}
