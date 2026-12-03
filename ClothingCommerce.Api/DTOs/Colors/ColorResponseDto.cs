namespace ClothingCommerce.Api.DTOs.Colors;

public class ColorResponseDto
{
    public int ColorId { get; set; }
    public string ColorName { get; set; } = string.Empty;
    public string? HexCode { get; set; }
    public bool IsActive { get; set; }
}
