namespace ClothingCommerce.Api.Models;

public class Color
{
    public int ColorId { get; set; }

    public string ColorName { get; set; } = string.Empty;

    public string? HexCode { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation property
    public ICollection<ProductVariant> ProductVariants { get; set; }
        = new List<ProductVariant>();
}
