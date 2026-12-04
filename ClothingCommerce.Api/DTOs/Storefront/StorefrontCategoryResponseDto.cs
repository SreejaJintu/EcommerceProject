namespace ClothingCommerce.Api.DTOs.Storefront;

public class StorefrontCategoryResponseDto
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int? ParentCategoryId { get; set; }

    public List<StorefrontCategoryResponseDto> SubCategories { get; set; } = new();
}
