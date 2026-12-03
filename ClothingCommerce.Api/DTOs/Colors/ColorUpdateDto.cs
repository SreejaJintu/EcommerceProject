using System.ComponentModel.DataAnnotations;

namespace ClothingCommerce.Api.DTOs.Colors;

public class ColorUpdateDto
{
    [Required]
    [StringLength(50)]
    public string ColorName { get; set; } = string.Empty;

    [RegularExpression("^#([A-Fa-f0-9]{6})$",
        ErrorMessage = "Enter a valid hex color, e.g. #FFFFFF.")]
    public string? HexCode { get; set; }

    public bool IsActive { get; set; }
}
