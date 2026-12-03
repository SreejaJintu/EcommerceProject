using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClothingCommerce.Api.Repositories.Implementations;

public class SizeRepository : ISizeRepository
{
    private readonly ApplicationDbContext _context;

    public SizeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Size>> GetAllAsync()
    {
        return await _context.Sizes
            .AsNoTracking()
            .OrderBy(s => s.DisplayOrder)
            .ToListAsync();
    }

    public async Task<Size?> GetByIdAsync(int id)
    {
        return await _context.Sizes
            .FirstOrDefaultAsync(s => s.SizeId == id);
    }

    public async Task<Size?> GetByNameAsync(string sizeName)
    {
        return await _context.Sizes
            .FirstOrDefaultAsync(s => s.SizeName == sizeName);
    }

    public async Task AddAsync(Size size)
    {
        await _context.Sizes.AddAsync(size);
    }

    public void Update(Size size)
    {
        _context.Sizes.Update(size);
    }

    public void Delete(Size size)
    {
        _context.Sizes.Remove(size);
    }

    public async Task<bool> HasProductVariantsAsync(int sizeId)
    {
        return await _context.ProductVariants
            .AnyAsync(v => v.SizeId == sizeId);
    }
}
