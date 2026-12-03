using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClothingCommerce.Api.Repositories.Implementations;

public class ColorRepository : IColorRepository
{
    private readonly ApplicationDbContext _context;

    public ColorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Color>> GetAllAsync()
    {
        return await _context.Colors
            .OrderBy(c => c.ColorName)
            .ToListAsync();
    }

    public async Task<Color?> GetByIdAsync(int colorId)
    {
        return await _context.Colors
            .FirstOrDefaultAsync(c => c.ColorId == colorId);
    }

    public async Task<Color?> GetByNameAsync(string colorName)
    {
        return await _context.Colors
            .FirstOrDefaultAsync(c =>
                c.ColorName.ToLower() == colorName.ToLower());
    }

    public async Task AddAsync(Color color)
    {
        await _context.Colors.AddAsync(color);
        await _context.SaveChangesAsync();
    }

    public void Update(Color color)
    {
        _context.Colors.Update(color);
        _context.SaveChanges();
    }

    public void Delete(Color color)
    {
        _context.Colors.Remove(color);
        _context.SaveChanges();
    }

    public async Task<bool> HasProductVariantsAsync(int colorId)
    {
        return await _context.ProductVariants
            .AnyAsync(v => v.ColorId == colorId);
    }
}
