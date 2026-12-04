using ClothingCommerce.Api.DTOs.Storefront;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class StorefrontCategoryService : IStorefrontCategoryService
{
    private readonly IStorefrontCategoryRepository _repository;

    public StorefrontCategoryService(
        IStorefrontCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<StorefrontCategoryResponseDto>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<StorefrontCategoryResponseDto?> GetByIdAsync(int categoryId)
    {
        if (categoryId <= 0)
            throw new ArgumentException("Invalid category ID.");

        return await _repository.GetByIdAsync(categoryId);
    }

    public async Task<List<StorefrontCategoryResponseDto>> GetSubcategoriesAsync(
        int categoryId)
    {
        if (categoryId <= 0)
            throw new ArgumentException("Invalid category ID.");

        return await _repository.GetSubcategoriesAsync(categoryId);
    }
}
