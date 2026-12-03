using System.ComponentModel.DataAnnotations;

namespace ClothingCommerce.Api.DTOs.Addresses;

public class AddressCreateDto
{
    [Required]
    [StringLength(20)]
    public string AddressType { get; set; } = "Home";

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(200)]
    public string? AddressLine2 { get; set; }

    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string State { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[0-9]{6}$", ErrorMessage = "Enter a valid 6-digit Indian PIN code.")]
    public string PostalCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Country { get; set; } = "India";

    public bool IsDefault { get; set; } = false;
}
