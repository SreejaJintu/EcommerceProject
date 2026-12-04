using ClothingCommerce.Api.DTOs.Storefront;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface IStorefrontCategoryService
{
    Task<List<StorefrontCategoryResponseDto>> GetAllAsync();

    Task<StorefrontCategoryResponseDto?> GetByIdAsync(int categoryId);

    Task<List<StorefrontCategoryResponseDto>> GetSubcategoriesAsync(int categoryId);
}
