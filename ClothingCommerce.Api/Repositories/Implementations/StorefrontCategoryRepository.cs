using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.DTOs.Storefront;
using ClothingCommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClothingCommerce.Api.Repositories.Implementations;

public class StorefrontCategoryRepository : IStorefrontCategoryRepository
{
    private readonly ApplicationDbContext _context;

    public StorefrontCategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<StorefrontCategoryResponseDto>> GetAllAsync()
    {
        var categories = await GetActiveCategoriesAsync();

        return BuildCategoryTree(categories, null);
    }

    public async Task<StorefrontCategoryResponseDto?> GetByIdAsync(int categoryId)
    {
        var categories = await GetActiveCategoriesAsync();

        var category = categories.FirstOrDefault(c => c.CategoryId == categoryId);

        if (category == null)
            return null;

        return BuildCategoryDto(category, categories, new HashSet<int>());
    }

    public async Task<List<StorefrontCategoryResponseDto>> GetSubcategoriesAsync(
        int categoryId)
    {
        var categories = await GetActiveCategoriesAsync();

        var parentExists = categories.Any(c => c.CategoryId == categoryId);

        if (!parentExists)
            return new List<StorefrontCategoryResponseDto>();

        return BuildCategoryTree(categories, categoryId);
    }

    private async Task<List<CategoryData>> GetActiveCategoriesAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Select(c => new CategoryData
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                Description = c.Description,
                ParentCategoryId = c.ParentCategoryId
            })
            .ToListAsync();
    }

    private static List<StorefrontCategoryResponseDto> BuildCategoryTree(
        List<CategoryData> categories,
        int? parentCategoryId)
    {
        return categories
            .Where(c => c.ParentCategoryId == parentCategoryId)
            .Select(c => BuildCategoryDto(c, categories, new HashSet<int>()))
            .ToList();
    }

    private static StorefrontCategoryResponseDto BuildCategoryDto(
        CategoryData category,
        List<CategoryData> categories,
        HashSet<int> visited)
    {
        visited.Add(category.CategoryId);

        var dto = new StorefrontCategoryResponseDto
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            ParentCategoryId = category.ParentCategoryId
        };

        dto.SubCategories = categories
            .Where(c =>
                c.ParentCategoryId == category.CategoryId &&
                !visited.Contains(c.CategoryId))
            .Select(c => BuildCategoryDto(
                c,
                categories,
                new HashSet<int>(visited)))
            .ToList();

        return dto;
    }

    private class CategoryData
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? ParentCategoryId { get; set; }
    }
}
