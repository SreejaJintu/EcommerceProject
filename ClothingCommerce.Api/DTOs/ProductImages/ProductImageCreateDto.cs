using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ClothingCommerce.Api.DTOs.ProductImages;

public class ProductImageCreateDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Required]
    public IFormFile Image { get; set; } = null!;

    public bool IsPrimary { get; set; } = false;

    [Range(0, 1000)]
    public int DisplayOrder { get; set; }
}
