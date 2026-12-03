namespace ClothingCommerce.Api.Models;

public class ProductImage
{
    public int ProductImageId { get; set; }

    public int ProductId { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public bool IsPrimary { get; set; } = false;

    public int DisplayOrder { get; set; }

    public string PublicId { get; set; } = string.Empty;
    public Product Product { get; set; } = null!;
}
