namespace ClothingCommerce.Api.DTOs.ProductImages;

public class ProductImageResponseDto
{
    public int ProductImageId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }

    public int DisplayOrder { get; set; }
}
