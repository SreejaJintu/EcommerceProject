using System.ComponentModel.DataAnnotations;

namespace ClothingCommerce.Api.DTOs.Sizes;

public class SizeUpdateDto
{
    [Required(ErrorMessage = "Size name is required.")]
    [MaxLength(20, ErrorMessage = "Size name cannot exceed 20 characters.")]
    public string SizeName { get; set; } = string.Empty;

    [Range(0, 1000)]
    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }
}
