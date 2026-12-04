using ClothingCommerce.Api.Data;
using ClothingCommerce.Api.DTOs.Storefront;
using ClothingCommerce.Api.Models;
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

    public Task<PagedResponseDto<StorefrontProductResponseDto>> GetAllAsync(
        PaginationRequestDto pagination)
    {
        return PaginateAsync(BuildProductEntityQuery(), pagination);
    }

    public async Task<StorefrontProductResponseDto?> GetByIdAsync(int productId)
    {
        return await ProjectProducts(BuildProductEntityQuery())
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public async Task<List<StorefrontProductResponseDto>> GetByCategoryAsync(
        int categoryId)
    {
        return await ProjectProducts(BuildProductEntityQuery()
                .Where(p => p.CategoryId == categoryId))
            .ToListAsync();
    }

    public async Task<PagedResponseDto<StorefrontProductResponseDto>> SearchAsync(
        string keyword,
        PaginationRequestDto pagination)
    {
        var searchTerm = keyword.Trim();
        var query = BuildProductEntityQuery()
            .Where(p =>
                p.ProductName.Contains(searchTerm) ||
                (p.Description != null && p.Description.Contains(searchTerm)) ||
                p.Brand.BrandName.Contains(searchTerm) ||
                p.Category.CategoryName.Contains(searchTerm));

        return await PaginateAsync(query, pagination);
    }

    public async Task<PagedResponseDto<StorefrontProductResponseDto>> FilterAsync(
        StorefrontProductFilterDto filter)
    {
        var query = BuildProductEntityQuery();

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
            query = query.Where(p => p.BrandId == filter.BrandId.Value);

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

        return await PaginateAsync(query, filter, filter.SortBy, filter);
    }

    private IQueryable<Product> BuildProductEntityQuery()
    {
        return _context.Products
            .AsNoTracking()
            .Where(p =>
                p.IsActive &&
                p.Category.IsActive &&
                p.Brand.IsActive &&
                p.ProductVariants.Any(v => v.IsActive));
    }

    private async Task<PagedResponseDto<StorefrontProductResponseDto>> PaginateAsync(
        IQueryable<Product> query,
        PaginationRequestDto pagination,
        string? sortBy = null,
        StorefrontProductFilterDto? filter = null)
    {
        var totalCount = await query.CountAsync();
        var orderedQuery = ApplySorting(query, sortBy);
        var skip = (int)Math.Min(
            (long)(pagination.PageNumber - 1) * pagination.PageSize,
            int.MaxValue);
        var items = await ProjectProducts(
                orderedQuery.Skip(skip).Take(pagination.PageSize),
                filter)
            .ToListAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize);

        return new PagedResponseDto<StorefrontProductResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize,
            TotalPages = totalPages,
            HasPreviousPage = pagination.PageNumber > 1,
            HasNextPage = pagination.PageNumber < totalPages
        };
    }

    private static IOrderedQueryable<Product> ApplySorting(
        IQueryable<Product> query,
        string? sortBy)
    {
        return sortBy?.Trim().ToLowerInvariant() switch
        {
            "price-low" => query
                .OrderBy(p => p.ProductVariants.Where(v => v.IsActive)
                    .Min(v => (decimal?)v.Price))
                .ThenBy(p => p.ProductId),
            "price-high" => query
                .OrderByDescending(p => p.ProductVariants.Where(v => v.IsActive)
                    .Max(v => (decimal?)v.Price))
                .ThenBy(p => p.ProductId),
            "name-az" => query
                .OrderBy(p => p.ProductName)
                .ThenBy(p => p.ProductId),
            _ => query
                .OrderByDescending(p => p.CreatedAt)
                .ThenBy(p => p.ProductId)
        };
    }

    private static IQueryable<StorefrontProductResponseDto> ProjectProducts(
        IQueryable<Product> query,
        StorefrontProductFilterDto? filter = null)
    {
        var sizeId = filter?.SizeId;
        var colorId = filter?.ColorId;
        var minPrice = filter?.MinPrice;
        var maxPrice = filter?.MaxPrice;
        var inStockOnly = filter?.InStockOnly ?? false;
        var hasVariantFilters =
            sizeId.HasValue ||
            colorId.HasValue ||
            minPrice.HasValue ||
            maxPrice.HasValue ||
            inStockOnly;

        return query.Select(p => new StorefrontProductResponseDto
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
                     ((!sizeId.HasValue || v.SizeId == sizeId.Value) &&
                      (!colorId.HasValue || v.ColorId == colorId.Value) &&
                      (!minPrice.HasValue || v.Price >= minPrice.Value) &&
                      (!maxPrice.HasValue || v.Price <= maxPrice.Value) &&
                      (!inStockOnly || v.StockQuantity > 0))))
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
