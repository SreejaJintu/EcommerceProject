namespace ClothingCommerce.Api.DTOs.Storefront;

public class StorefrontProductFilterDto : PaginationRequestDto
{
    public int? CategoryId { get; set; }

    public int? BrandId { get; set; }

    public int? SizeId { get; set; }

    public int? ColorId { get; set; }

    public decimal? MinPrice { get; set; }

    public decimal? MaxPrice { get; set; }

    public bool InStockOnly { get; set; } = false;

    public string? SortBy { get; set; }
}
