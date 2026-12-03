namespace ClothingCommerce.Api.DTOs.ProductVariants;

public class ProductVariantResponseDto
{
    public int ProductVariantId { get; set; }

    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;

    public int? SizeId { get; set; }
    public string? SizeName { get; set; }

    public int? ColorId { get; set; }
    public string? ColorName { get; set; }
    public string? HexCode { get; set; }

    public string SKU { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }

    public bool IsActive { get; set; }
}
