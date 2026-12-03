namespace ClothingCommerce.Api.Models;

public class Size
{
    public int SizeId { get; set; }

    public string SizeName { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigation property
    public ICollection<ProductVariant> ProductVariants { get; set; }
        = new List<ProductVariant>();
}
