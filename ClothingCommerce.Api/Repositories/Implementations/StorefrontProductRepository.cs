using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.DTOs.Storefront;
using ClothingCommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClothingCommerce.Api.Repositories.Implementations;

public class StorefrontProductRepository : IStorefrontProductRepository
{
    private readonly ApplicationDbContext _context;

    public StorefrontProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<StorefrontProductResponseDto>> GetAllAsync()
    {
        return await BuildProductQuery().ToListAsync();
    }

    public async Task<StorefrontProductResponseDto?> GetByIdAsync(int productId)
    {
        return await BuildProductQuery()
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public async Task<List<StorefrontProductResponseDto>> GetByCategoryAsync(int categoryId)
    {
        return await BuildProductQuery()
            .Where(p => p.CategoryId == categoryId)
            .ToListAsync();
    }

   
   
   public async Task<List<StorefrontProductResponseDto>> SearchAsync(string keyword)
{
    var searchTerm = keyword.Trim();

    return await BuildProductQuery()
        .Where(p =>
            p.ProductName.Contains(searchTerm) ||
            (p.Description != null && p.Description.Contains(searchTerm)) ||
            p.BrandName.Contains(searchTerm) ||
            p.CategoryName.Contains(searchTerm))
        .ToListAsync();
}
    public async Task<List<StorefrontProductResponseDto>> FilterAsync(
        StorefrontProductFilterDto filter)
    {
        var query = _context.Products
            .AsNoTracking()
            .Where(p =>
                p.IsActive &&
                p.Category.IsActive &&
                p.Brand.IsActive &&
                p.ProductVariants.Any(v => v.IsActive));

        // Include the selected category and all its active descendants.
        if (filter.CategoryId.HasValue)
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .Where(c => c.IsActive)
                .Select(c => new
                {
                    c.CategoryId,
                    c.ParentCategoryId
                })
                .ToListAsync();

            var categoryIds = new HashSet<int> { filter.CategoryId.Value };
            var addedCategory = true;

            while (addedCategory)
            {
                addedCategory = false;

                foreach (var category in categories)
                {
                    if (category.ParentCategoryId.HasValue &&
                        categoryIds.Contains(category.ParentCategoryId.Value) &&
                        categoryIds.Add(category.CategoryId))
                    {
                        addedCategory = true;
                    }
                }
            }

            query = query.Where(p => categoryIds.Contains(p.CategoryId));
        }

        if (filter.BrandId.HasValue)
        {
            query = query.Where(p => p.BrandId == filter.BrandId.Value);
        }

        // All variant filters must match the same active variant.
        var hasVariantFilters =
            filter.SizeId.HasValue ||
            filter.ColorId.HasValue ||
            filter.MinPrice.HasValue ||
            filter.MaxPrice.HasValue ||
            filter.InStockOnly;

        if (hasVariantFilters)
        {
            query = query.Where(p => p.ProductVariants.Any(v =>
                v.IsActive &&
                (!filter.SizeId.HasValue || v.SizeId == filter.SizeId.Value) &&
                (!filter.ColorId.HasValue || v.ColorId == filter.ColorId.Value) &&
                (!filter.MinPrice.HasValue || v.Price >= filter.MinPrice.Value) &&
                (!filter.MaxPrice.HasValue || v.Price <= filter.MaxPrice.Value) &&
                (!filter.InStockOnly || v.StockQuantity > 0)));
        }

        // Sorting
        query = filter.SortBy?.Trim().ToLowerInvariant() switch
        {
            "price-low" => query.OrderBy(p =>
                p.ProductVariants.Where(v => v.IsActive)
                    .Min(v => (decimal?)v.Price)),

            "price-high" => query.OrderByDescending(p =>
    p.ProductVariants.Where(v => v.IsActive)
        .Max(v => (decimal?)v.Price)),

            "name-az" => query.OrderBy(p => p.ProductName),

            "newest" => query.OrderByDescending(p => p.CreatedAt),

            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        return await query.Select(p => new StorefrontProductResponseDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Description = p.Description,

            CategoryId = p.CategoryId,
            CategoryName = p.Category.CategoryName,

            BrandId = p.BrandId,
            BrandName = p.Brand.BrandName,

            Variants = p.ProductVariants
                .Where(v =>
                    v.IsActive &&
                    (!hasVariantFilters ||
                        ((!filter.SizeId.HasValue || v.SizeId == filter.SizeId.Value) &&
                         (!filter.ColorId.HasValue || v.ColorId == filter.ColorId.Value) &&
                         (!filter.MinPrice.HasValue || v.Price >= filter.MinPrice.Value) &&
                         (!filter.MaxPrice.HasValue || v.Price <= filter.MaxPrice.Value) &&
                         (!filter.InStockOnly || v.StockQuantity > 0))))
                .Select(v => new ProductVariantResponseDto
                {
                    ProductVariantId = v.ProductVariantId,
                    SKU = v.SKU,
                    Price = v.Price,
                    StockQuantity = v.StockQuantity,
                    SizeId = v.SizeId,
                    SizeName = v.Size != null ? v.Size.SizeName : null,
                    ColorId = v.ColorId,
                    ColorName = v.Color != null ? v.Color.ColorName : null
                })
                .ToList(),

            Images = p.ProductImages
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.DisplayOrder)
                .Select(i => new ProductImageResponseDto
                {
                    ImageUrl = i.ImageUrl,
                    IsPrimary = i.IsPrimary,
                    DisplayOrder = i.DisplayOrder
                })
                .ToList()
        }).ToListAsync();
    }

    private IQueryable<StorefrontProductResponseDto> BuildProductQuery()
    {
        return _context.Products
            .AsNoTracking()
            .Where(p =>
                p.IsActive &&
                p.Category.IsActive &&
                p.Brand.IsActive &&
                p.ProductVariants.Any(v => v.IsActive))
            .Select(p => new StorefrontProductResponseDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Description = p.Description,

                CategoryId = p.CategoryId,
                CategoryName = p.Category.CategoryName,

                BrandId = p.BrandId,
                BrandName = p.Brand.BrandName,

                Variants = p.ProductVariants
                    .Where(v => v.IsActive)
                    .Select(v => new ProductVariantResponseDto
                    {
                        ProductVariantId = v.ProductVariantId,
                        SKU = v.SKU,
                        Price = v.Price,
                        StockQuantity = v.StockQuantity,
                        SizeId = v.SizeId,
                        SizeName = v.Size != null ? v.Size.SizeName : null,
                        ColorId = v.ColorId,
                        ColorName = v.Color != null ? v.Color.ColorName : null
                    })
                    .ToList(),

                Images = p.ProductImages
                    .OrderByDescending(i => i.IsPrimary)
                    .ThenBy(i => i.DisplayOrder)
                    .Select(i => new ProductImageResponseDto
                    {
                        ImageUrl = i.ImageUrl,
                        IsPrimary = i.IsPrimary,
                        DisplayOrder = i.DisplayOrder
                    })
                    .ToList()
            });
    }
}
