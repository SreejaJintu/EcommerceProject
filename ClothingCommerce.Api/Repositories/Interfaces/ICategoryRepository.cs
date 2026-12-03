using ClothingCommerce.Api.Models;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task<Category?> GetByNameAsync(string categoryName);

    Task AddAsync(Category category);

    void Update(Category category);

    void Delete(Category category);

    Task<bool> ExistsAsync(int id);
}
