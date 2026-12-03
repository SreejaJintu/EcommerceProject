using ClothingCommerce.Api.DTOs.Categories;
using ClothingCommerce.Api.Models;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task<Category> CreateAsync(CategoryCreateDto dto);

    Task<bool> UpdateAsync(int id, CategoryUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}
