using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClothingCommerce.Api.Repositories.Implementations;

public class BrandRepository : IBrandRepository
{
    private readonly ApplicationDbContext _context;

    public BrandRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Brand>> GetAllAsync()
    {
        return await _context.Brands
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Brand?> GetByIdAsync(int id)
    {
        return await _context.Brands
            .FirstOrDefaultAsync(b => b.BrandId == id);
    }

    public async Task<Brand?> GetByNameAsync(string brandName)
    {
        return await _context.Brands
            .FirstOrDefaultAsync(b => b.BrandName == brandName);
    }

    public async Task AddAsync(Brand brand)
    {
        await _context.Brands.AddAsync(brand);
    }

    public void Update(Brand brand)
    {
        _context.Brands.Update(brand);
    }

    public void Delete(Brand brand)
    {
        _context.Brands.Remove(brand);
    }

    public async Task<bool> HasProductsAsync(int brandId)
    {
        return await _context.Products
            .AnyAsync(p => p.BrandId == brandId);
    }
}
