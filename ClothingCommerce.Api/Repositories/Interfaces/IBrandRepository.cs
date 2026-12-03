using ClothingCommerce.Api.Models;

namespace ClothingCommerce.Api.Repositories.Interfaces;

public interface IBrandRepository
{
    Task<IEnumerable<Brand>> GetAllAsync();
    Task<Brand?> GetByIdAsync(int id);
    Task<Brand?> GetByNameAsync(string brandName);
    Task AddAsync(Brand brand);
    void Update(Brand brand);
    void Delete(Brand brand);
    Task<bool> HasProductsAsync(int brandId);
}
