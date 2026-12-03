namespace ClothingCommerce.Api.DTOs.Storefront;

public class ProductImageResponseDto
{
    public string ImageUrl { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
}
