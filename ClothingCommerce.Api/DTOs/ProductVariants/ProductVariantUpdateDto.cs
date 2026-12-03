using System.ComponentModel.DataAnnotations;

namespace ClothingCommerce.Api.DTOs.ProductVariants;

public class ProductVariantUpdateDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    public int? SizeId { get; set; }

    public int? ColorId { get; set; }

    [Required]
    [StringLength(50)]
    public string SKU { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "99999999")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;
}
