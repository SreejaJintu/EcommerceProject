using System.ComponentModel.DataAnnotations;

namespace ClothingCommerce.Api.DTOs.Colors;

public class ColorCreateDto
{
    [Required]
    [StringLength(50)]
    public string ColorName { get; set; } = string.Empty;

    [StringLength(7)]
    public string? HexCode { get; set; }
}
