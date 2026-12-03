using System.ComponentModel.DataAnnotations;

namespace ClothingCommerce.Api.DTOs.Products;

public class ProductUpdateDto
{
    [Required]
    [StringLength(200)]
    public string ProductName { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue)]
    public int BrandId { get; set; }

    public bool IsActive { get; set; } = true;
}
