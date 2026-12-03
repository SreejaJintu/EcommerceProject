using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.DTOs.Sizes;
using ClothingCommerce.Api.Exceptions;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class SizeService : ISizeService
{
    private readonly ISizeRepository _sizeRepository;
    private readonly ApplicationDbContext _context;

    public SizeService(
        ISizeRepository sizeRepository,
        ApplicationDbContext context)
    {
        _sizeRepository = sizeRepository;
        _context = context;
    }

    public async Task<IEnumerable<SizeResponseDto>> GetAllAsync()
    {
        var sizes = await _sizeRepository.GetAllAsync();

        return sizes.Select(MapToResponse);
    }

    public async Task<SizeResponseDto?> GetByIdAsync(int id)
    {
        var size = await _sizeRepository.GetByIdAsync(id);

        return size == null ? null : MapToResponse(size);
    }

    public async Task<SizeResponseDto> CreateAsync(SizeCreateDto dto)
    {
        var sizeName = dto.SizeName.Trim();

        var existingSize = await _sizeRepository.GetByNameAsync(sizeName);

        if (existingSize != null)
            throw new ConflictException("A size with this name already exists.");

        var size = new Size
        {
            SizeName = sizeName,
            DisplayOrder = dto.DisplayOrder
        };

        await _sizeRepository.AddAsync(size);
        await _context.SaveChangesAsync();

        return MapToResponse(size);
    }

    public async Task<bool> UpdateAsync(int id, SizeUpdateDto dto)
    {
        var size = await _sizeRepository.GetByIdAsync(id);

        if (size == null)
            return false;

        var sizeName = dto.SizeName.Trim();

        var existingSize = await _sizeRepository.GetByNameAsync(sizeName);

        if (existingSize != null && existingSize.SizeId != id)
            throw new ConflictException("Another size with this name already exists.");

        size.SizeName = sizeName;
        size.DisplayOrder = dto.DisplayOrder;
        size.IsActive = dto.IsActive;

        _sizeRepository.Update(size);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var size = await _sizeRepository.GetByIdAsync(id);

        if (size == null)
            return false;

        bool hasVariants = await _sizeRepository.HasProductVariantsAsync(id);

        if (hasVariants)
            throw new ConflictException(
                "This size cannot be deleted because product variants are associated with it.");

        _sizeRepository.Delete(size);
        await _context.SaveChangesAsync();

        return true;
    }

    private static SizeResponseDto MapToResponse(Size size)
    {
        return new SizeResponseDto
        {
            SizeId = size.SizeId,
            SizeName = size.SizeName,
            DisplayOrder = size.DisplayOrder,
            IsActive = size.IsActive
        };
    }
}
