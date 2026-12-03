namespace ClothingCommerce.Api.Models;

public class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int CategoryId { get; set; }

    public int BrandId { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Category Category { get; set; } = null!;

    public Brand Brand { get; set; } = null!;

    public ICollection<ProductVariant> ProductVariants { get; set; }
        = new List<ProductVariant>();

    public ICollection<ProductImage> ProductImages { get; set; }
        = new List<ProductImage>();
}
