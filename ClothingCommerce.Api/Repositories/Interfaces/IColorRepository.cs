using ClothingCommerce.Api.Models;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface IColorRepository
{
    Task<IEnumerable<Color>> GetAllAsync();
    Task<Color?> GetByIdAsync(int colorId);
    Task<Color?> GetByNameAsync(string colorName);
    Task AddAsync(Color color);
    void Update(Color color);
    void Delete(Color color);
    Task<bool> HasProductVariantsAsync(int colorId);
}
