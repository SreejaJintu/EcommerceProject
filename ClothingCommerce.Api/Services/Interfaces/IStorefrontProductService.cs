using ClothingCommerce.Api.DTOs.Storefront;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface IStorefrontProductService
{
    Task<PagedResponseDto<StorefrontProductResponseDto>> GetAllAsync(
        PaginationRequestDto pagination);

    Task<StorefrontProductResponseDto?> GetByIdAsync(int productId);

    Task<List<StorefrontProductResponseDto>> GetByCategoryAsync(int categoryId);

    Task<PagedResponseDto<StorefrontProductResponseDto>> FilterAsync(
        StorefrontProductFilterDto filter);

    Task<PagedResponseDto<StorefrontProductResponseDto>> SearchAsync(
        string keyword,
        PaginationRequestDto pagination);
}
