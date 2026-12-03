using System.Text.Json.Serialization;

namespace ClothingCommerce.Api.Models;

public class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int? ParentCategoryId { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    [JsonIgnore]
public Category? ParentCategory { get; set; }

[JsonIgnore]
public ICollection<Category> SubCategories { get; set; }
    = new List<Category>();
}
