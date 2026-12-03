using ClothingCommerce.Api.DTOs.Storefront;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface IStorefrontProductRepository
{
    Task<List<StorefrontProductResponseDto>> GetAllAsync();

    Task<StorefrontProductResponseDto?> GetByIdAsync(int productId);

    Task<List<StorefrontProductResponseDto>> GetByCategoryAsync(int categoryId);

    Task<List<StorefrontProductResponseDto>> FilterAsync(StorefrontProductFilterDto filter);

    Task<List<StorefrontProductResponseDto>> SearchAsync(string keyword);
}
