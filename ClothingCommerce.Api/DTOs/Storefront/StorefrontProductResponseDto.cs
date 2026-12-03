namespace ClothingCommerce.Api.DTOs.Storefront;

public class StorefrontProductResponseDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }

    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;

    public int BrandId { get; set; }
    public string BrandName { get; set; } = string.Empty;

    public List<ProductVariantResponseDto> Variants { get; set; } = new();
    public List<ProductImageResponseDto> Images { get; set; } = new();
}
