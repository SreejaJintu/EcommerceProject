using ClothingCommerce.Api.DTOs.Brands;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface IBrandService
{
    Task<IEnumerable<BrandResponseDto>> GetAllAsync();
    Task<BrandResponseDto?> GetByIdAsync(int id);
    Task<BrandResponseDto> CreateAsync(BrandCreateDto dto);
    Task<bool> UpdateAsync(int id, BrandUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
