namespace ClothingCommerce.Api.DTOs.Cart;

public class CartItemResponseDto
{
    public int CartItemId { get; set; }

    public int ProductVariantId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string SKU { get; set; } = string.Empty;

    public string? SizeName { get; set; }

    public string? ColorName { get; set; }

    public string? ImageUrl { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }
}
