namespace ClothingCommerce.Api.DTOs.Sizes;

public class SizeResponseDto
{
    public int SizeId { get; set; }
    public string SizeName { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}
