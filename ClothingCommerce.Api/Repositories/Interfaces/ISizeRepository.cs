using ClothingCommerce.Api.Models;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface ISizeRepository
{
    Task<IEnumerable<Size>> GetAllAsync();
    Task<Size?> GetByIdAsync(int id);
    Task<Size?> GetByNameAsync(string sizeName);
    Task AddAsync(Size size);
    void Update(Size size);
    void Delete(Size size);
    Task<bool> HasProductVariantsAsync(int sizeId);
}
