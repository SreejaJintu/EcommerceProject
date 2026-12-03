using System.ComponentModel.DataAnnotations;

namespace ClothingCommerce.Api.DTOs.Categories;

public class CategoryUpdateDto
{
    [Required(ErrorMessage = "Category name is required.")]
    [MaxLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int? ParentCategoryId { get; set; }

    public bool IsActive { get; set; }
}
