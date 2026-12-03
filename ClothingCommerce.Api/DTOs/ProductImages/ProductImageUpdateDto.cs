using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ClothingCommerce.Api.DTOs.ProductImages;

public class ProductImageUpdateDto
{
    public IFormFile? Image { get; set; }

    public bool IsPrimary { get; set; }

    [Range(0, 1000)]
    public int DisplayOrder { get; set; }
}
