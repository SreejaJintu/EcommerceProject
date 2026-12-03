namespace ClothingCommerce.Api.Models;

public class ProductVariant
{
    public int ProductVariantId { get; set; }

    public int ProductId { get; set; }

    public int? SizeId { get; set; }

    public int? ColorId { get; set; }

    public string SKU { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Product Product { get; set; } = null!;

    public Size? Size { get; set; }

    public Color? Color { get; set; }
}
