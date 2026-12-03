using ClothingCommerce.Api.DTOs.Colors;
using ClothingCommerce.Api.Exceptions;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class ColorService : IColorService
{
    private readonly IColorRepository _repository;

    public ColorService(IColorRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ColorResponseDto>> GetAllAsync()
    {
        var colors = await _repository.GetAllAsync();

        return colors.Select(MapToResponse);
    }

    public async Task<ColorResponseDto> GetByIdAsync(int colorId)
    {
        var color = await _repository.GetByIdAsync(colorId);

        if (color == null)
            throw new NotFoundException("Color not found.");

        return MapToResponse(color);
    }

    public async Task<ColorResponseDto> CreateAsync(ColorCreateDto dto)
    {
        string name = dto.ColorName.Trim();

        var existingColor = await _repository.GetByNameAsync(name);

        if (existingColor != null)
            throw new ConflictException("Color already exists.");

        var color = new Color
        {
            ColorName = name,
            HexCode = dto.HexCode?.Trim()
        };

        await _repository.AddAsync(color);

        return MapToResponse(color);
    }

    public async Task UpdateAsync(int colorId, ColorUpdateDto dto)
    {
        var color = await _repository.GetByIdAsync(colorId);

        if (color == null)
            throw new NotFoundException("Color not found.");

        string name = dto.ColorName.Trim();

        var existingColor = await _repository.GetByNameAsync(name);

        if (existingColor != null && existingColor.ColorId != colorId)
            throw new ConflictException("Color already exists.");

        color.ColorName = name;
        color.HexCode = dto.HexCode?.Trim();
        color.IsActive = dto.IsActive;

        _repository.Update(color);
    }

    public async Task DeleteAsync(int colorId)
    {
        var color = await _repository.GetByIdAsync(colorId);

        if (color == null)
            throw new NotFoundException("Color not found.");

        bool isUsed = await _repository.HasProductVariantsAsync(colorId);

        if (isUsed)
            throw new ConflictException(
                "Cannot delete this color because it is used by product variants.");

        _repository.Delete(color);
    }

    private static ColorResponseDto MapToResponse(Color color)
    {
        return new ColorResponseDto
        {
            ColorId = color.ColorId,
            ColorName = color.ColorName,
            HexCode = color.HexCode,
            IsActive = color.IsActive
        };
    }
}
