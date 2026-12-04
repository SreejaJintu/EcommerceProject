using ClothingCommerce.Api.DTOs.Storefront;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface IStorefrontCategoryRepository
{
    Task<List<StorefrontCategoryResponseDto>> GetAllAsync();

    Task<StorefrontCategoryResponseDto?> GetByIdAsync(int categoryId);

    Task<List<StorefrontCategoryResponseDto>> GetSubcategoriesAsync(int categoryId);
}
