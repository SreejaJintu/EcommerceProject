using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.DTOs.Categories;
using ClothingCommerce.Api.Exceptions;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ApplicationDbContext _context;

    public CategoryService(
        ICategoryRepository categoryRepository,
        ApplicationDbContext context)
    {
        _categoryRepository = categoryRepository;
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _categoryRepository.GetByIdAsync(id);
    }

    public async Task<Category> CreateAsync(CategoryCreateDto dto)
    {
        var existingCategory = await _categoryRepository
            .GetByNameAsync(dto.CategoryName);

        if (existingCategory != null)
            throw new ConflictException(
                "A category with this name already exists.");

        if (dto.ParentCategoryId.HasValue)
        {
            var parent = await _categoryRepository
                .GetByIdAsync(dto.ParentCategoryId.Value);

            if (parent == null)
                throw new BadRequestException(
                    "Parent category does not exist.");
        }

        var category = new Category
        {
            CategoryName = dto.CategoryName,
            Description = dto.Description,
            ParentCategoryId = dto.ParentCategoryId
        };

        await _categoryRepository.AddAsync(category);
        await _context.SaveChangesAsync();

        return category;
    }

    public async Task<bool> UpdateAsync(int id, CategoryUpdateDto dto)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return false;

        var existingCategory = await _categoryRepository
            .GetByNameAsync(dto.CategoryName);

        if (existingCategory != null && existingCategory.CategoryId != id)
            throw new ConflictException(
                "Another category with this name already exists.");

        if (dto.ParentCategoryId.HasValue)
        {
            if (dto.ParentCategoryId.Value == id)
                throw new BadRequestException(
                    "A category cannot be its own parent.");

            var parent = await _categoryRepository
                .GetByIdAsync(dto.ParentCategoryId.Value);

            if (parent == null)
                throw new BadRequestException(
                    "Parent category does not exist.");
        }

        category.CategoryName = dto.CategoryName;
        category.Description = dto.Description;
        category.ParentCategoryId = dto.ParentCategoryId;
        category.IsActive = dto.IsActive;

        _categoryRepository.Update(category);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return false;

        _categoryRepository.Delete(category);
        await _context.SaveChangesAsync();

        return true;
    }
}
