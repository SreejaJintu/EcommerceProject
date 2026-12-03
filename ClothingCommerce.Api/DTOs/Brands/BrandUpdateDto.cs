using System.ComponentModel.DataAnnotations;

namespace ClothingCommerce.Api.DTOs.Brands;

public class BrandUpdateDto
{
    [Required(ErrorMessage = "Brand name is required.")]
    [MaxLength(100, ErrorMessage = "Brand name cannot exceed 100 characters.")]
    public string BrandName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; }
}
