using ClothingCommerce.Api.DTOs.Colors;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface IColorService
{
    Task<IEnumerable<ColorResponseDto>> GetAllAsync();
    Task<ColorResponseDto> GetByIdAsync(int colorId);
    Task<ColorResponseDto> CreateAsync(ColorCreateDto dto);
    Task UpdateAsync(int colorId, ColorUpdateDto dto);
    Task DeleteAsync(int colorId);
}
