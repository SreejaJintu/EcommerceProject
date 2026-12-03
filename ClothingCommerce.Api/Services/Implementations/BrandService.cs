using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.DTOs.Brands;
using ClothingCommerce.Api.Exceptions;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class BrandService : IBrandService
{
    private readonly IBrandRepository _brandRepository;
    private readonly ApplicationDbContext _context;

    public BrandService(
        IBrandRepository brandRepository,
        ApplicationDbContext context)
    {
        _brandRepository = brandRepository;
        _context = context;
    }

    public async Task<IEnumerable<BrandResponseDto>> GetAllAsync()
    {
        var brands = await _brandRepository.GetAllAsync();

        return brands.Select(MapToResponse);
    }

    public async Task<BrandResponseDto?> GetByIdAsync(int id)
    {
        var brand = await _brandRepository.GetByIdAsync(id);

        return brand == null ? null : MapToResponse(brand);
    }

    public async Task<BrandResponseDto> CreateAsync(BrandCreateDto dto)
    {
        var brandName = dto.BrandName.Trim();

        var existingBrand = await _brandRepository.GetByNameAsync(brandName);

        if (existingBrand != null)
            throw new ConflictException("A brand with this name already exists.");

        var brand = new Brand
        {
            BrandName = brandName,
            Description = dto.Description
        };

        await _brandRepository.AddAsync(brand);
        await _context.SaveChangesAsync();

        return MapToResponse(brand);
    }

    public async Task<bool> UpdateAsync(int id, BrandUpdateDto dto)
    {
        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand == null)
            return false;

        var brandName = dto.BrandName.Trim();

        var existingBrand = await _brandRepository.GetByNameAsync(brandName);

        if (existingBrand != null && existingBrand.BrandId != id)
            throw new ConflictException("Another brand with this name already exists.");

        brand.BrandName = brandName;
        brand.Description = dto.Description;
        brand.IsActive = dto.IsActive;

        _brandRepository.Update(brand);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var brand = await _brandRepository.GetByIdAsync(id);

        if (brand == null)
            return false;

        bool hasProducts = await _brandRepository.HasProductsAsync(id);

        if (hasProducts)
        {
            throw new ConflictException(
                "This brand cannot be deleted because products are associated with it.");
        }

        _brandRepository.Delete(brand);
        await _context.SaveChangesAsync();

        return true;
    }

    private static BrandResponseDto MapToResponse(Brand brand)
    {
        return new BrandResponseDto
        {
            BrandId = brand.BrandId,
            BrandName = brand.BrandName,
            Description = brand.Description,
            IsActive = brand.IsActive
        };
    }
}
