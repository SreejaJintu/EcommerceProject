using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClothingCommerce.Api.Repositories.Implementations;

public class ProductVariantRepository : IProductVariantRepository
{
    private readonly ApplicationDbContext _context;

    public ProductVariantRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductVariant>> GetAllAsync()
    {
        return await _context.ProductVariants
            .Include(v => v.Product)
            .Include(v => v.Size)
            .Include(v => v.Color)
            .OrderBy(v => v.Product.ProductName)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProductVariant>> GetByProductIdAsync(int productId)
    {
        return await _context.ProductVariants
            .Include(v => v.Product)
            .Include(v => v.Size)
            .Include(v => v.Color)
            .Where(v => v.ProductId == productId)
            .ToListAsync();
    }

    public async Task<ProductVariant?> GetByIdAsync(int productVariantId)
    {
        return await _context.ProductVariants
            .Include(v => v.Product)
            .Include(v => v.Size)
            .Include(v => v.Color)
            .FirstOrDefaultAsync(v => v.ProductVariantId == productVariantId);
    }

    public async Task<ProductVariant?> GetBySkuAsync(string sku)
    {
        return await _context.ProductVariants
            .FirstOrDefaultAsync(v => v.SKU.ToLower() == sku.ToLower());
    }

    public async Task<bool> ProductExistsAsync(int productId)
    {
        return await _context.Products
            .AnyAsync(p => p.ProductId == productId && p.IsActive);
    }

    public async Task<bool> SizeExistsAsync(int sizeId)
    {
        return await _context.Sizes
            .AnyAsync(s => s.SizeId == sizeId && s.IsActive);
    }

    public async Task<bool> ColorExistsAsync(int colorId)
    {
        return await _context.Colors
            .AnyAsync(c => c.ColorId == colorId && c.IsActive);
    }

    public async Task AddAsync(ProductVariant variant)
    {
        await _context.ProductVariants.AddAsync(variant);
        await _context.SaveChangesAsync();
    }

    public void Update(ProductVariant variant)
    {
        _context.ProductVariants.Update(variant);
        _context.SaveChanges();
    }

    public void Delete(ProductVariant variant)
    {
        _context.ProductVariants.Remove(variant);
        _context.SaveChanges();
    }
}
