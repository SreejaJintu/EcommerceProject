using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClothingCommerce.Api.Repositories.Implementations;

public class ProductImageRepository : IProductImageRepository
{
    private readonly ApplicationDbContext _context;

    public ProductImageRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductImage>> GetAllAsync()
    {
        return await _context.ProductImages
            .Include(i => i.Product)
            .OrderBy(i => i.ProductId)
            .ThenBy(i => i.DisplayOrder)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId)
    {
        return await _context.ProductImages
            .Include(i => i.Product)
            .Where(i => i.ProductId == productId)
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.DisplayOrder)
            .ToListAsync();
    }

    public async Task<ProductImage?> GetByIdAsync(int productImageId)
    {
        return await _context.ProductImages
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.ProductImageId == productImageId);
    }

    public async Task<bool> ProductExistsAsync(int productId)
    {
        return await _context.Products
            .AnyAsync(p => p.ProductId == productId && p.IsActive);
    }

    public async Task<ProductImage?> GetPrimaryImageAsync(int productId)
    {
        return await _context.ProductImages
            .FirstOrDefaultAsync(i =>
                i.ProductId == productId && i.IsPrimary);
    }

    public async Task AddAsync(ProductImage image)
    {
        await _context.ProductImages.AddAsync(image);
        await _context.SaveChangesAsync();
    }

    public void Update(ProductImage image)
    {
        _context.ProductImages.Update(image);
        _context.SaveChanges();
    }

    public void Delete(ProductImage image)
    {
        _context.ProductImages.Remove(image);
        _context.SaveChanges();
    }
}
