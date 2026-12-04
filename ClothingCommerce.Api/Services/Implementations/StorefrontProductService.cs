using ClothingCommerce.Api.DTOs.Storefront;
using ClothingCommerce.Api.Exceptions;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class StorefrontProductService : IStorefrontProductService
{
    private readonly IStorefrontProductRepository _repository;

    public StorefrontProductService(IStorefrontProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResponseDto<StorefrontProductResponseDto>> GetAllAsync(
        PaginationRequestDto pagination)
    {
        ValidatePagination(pagination);
        return await _repository.GetAllAsync(pagination);
    }

    public async Task<StorefrontProductResponseDto?> GetByIdAsync(int productId)
    {
        if (productId <= 0)
            throw new ArgumentException("Invalid product ID.");

        return await _repository.GetByIdAsync(productId);
    }

    public async Task<List<StorefrontProductResponseDto>> GetByCategoryAsync(int categoryId)
    {
        if (categoryId <= 0)
            throw new ArgumentException("Invalid category ID.");

        return await _repository.GetByCategoryAsync(categoryId);
    }
    public async Task<PagedResponseDto<StorefrontProductResponseDto>> SearchAsync(
        string keyword,
        PaginationRequestDto pagination)
    {
        ValidatePagination(pagination);

        if (string.IsNullOrWhiteSpace(keyword))
            throw new ArgumentException("Search keyword is required.");

        if (keyword.Trim().Length < 2)
            throw new ArgumentException("Please enter at least 2 characters.");

        return await _repository.SearchAsync(keyword.Trim(), pagination);
    }

    public async Task<PagedResponseDto<StorefrontProductResponseDto>> FilterAsync(
        StorefrontProductFilterDto filter)
    {
        ValidatePagination(filter);

        if (filter.MinPrice.HasValue && filter.MinPrice.Value < 0)
            throw new ArgumentException("Minimum price cannot be negative.");

        if (filter.MaxPrice.HasValue && filter.MaxPrice.Value < 0)
            throw new ArgumentException("Maximum price cannot be negative.");

        if (filter.MinPrice.HasValue &&
            filter.MaxPrice.HasValue &&
            filter.MinPrice.Value > filter.MaxPrice.Value)
        {
            throw new ArgumentException(
                "Minimum price cannot be greater than maximum price.");
        }

        var allowedSortOptions = new[]
        {
            "price-low",
            "price-high",
            "newest",
            "name-az"
        };

        if (!string.IsNullOrWhiteSpace(filter.SortBy) &&
            !allowedSortOptions.Contains(
                filter.SortBy.Trim(),
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Invalid sorting option.");
        }

        return await _repository.FilterAsync(filter);
    }

    private static void ValidatePagination(PaginationRequestDto pagination)
    {
        if (pagination.PageNumber < 1)
            throw new BadRequestException("Page number must be at least 1.");

        if (pagination.PageSize < 1 || pagination.PageSize > 100)
            throw new BadRequestException("Page size must be between 1 and 100.");
    }
}
