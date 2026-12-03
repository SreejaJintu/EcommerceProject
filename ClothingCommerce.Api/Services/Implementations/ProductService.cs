using ClothingCommerce.Api.DTOs.Products;
using ClothingCommerce.Api.Exceptions;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();

        return products.Select(MapToResponse);
    }

    public async Task<ProductResponseDto> GetByIdAsync(int productId)
    {
        var product = await _repository.GetByIdAsync(productId);

        if (product == null)
            throw new NotFoundException("Product not found.");

        return MapToResponse(product);
    }

    public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
    {
        bool categoryExists =
            await _repository.CategoryExistsAsync(dto.CategoryId);

        if (!categoryExists)
            throw new BadRequestException("Invalid or inactive CategoryId.");

        bool brandExists =
            await _repository.BrandExistsAsync(dto.BrandId);

        if (!brandExists)
            throw new BadRequestException("Invalid or inactive BrandId.");

        var product = new Product
        {
            ProductName = dto.ProductName.Trim(),
            Description = dto.Description?.Trim(),
            CategoryId = dto.CategoryId,
            BrandId = dto.BrandId,
            IsActive = true
        };

        await _repository.AddAsync(product);

        return await GetByIdAsync(product.ProductId);
    }

    public async Task UpdateAsync(int productId, ProductUpdateDto dto)
    {
        var product = await _repository.GetByIdAsync(productId);

        if (product == null)
            throw new NotFoundException("Product not found.");

        bool categoryExists =
            await _repository.CategoryExistsAsync(dto.CategoryId);

        if (!categoryExists)
            throw new BadRequestException("Invalid or inactive CategoryId.");

        bool brandExists =
            await _repository.BrandExistsAsync(dto.BrandId);

        if (!brandExists)
            throw new BadRequestException("Invalid or inactive BrandId.");

        product.ProductName = dto.ProductName.Trim();
        product.Description = dto.Description?.Trim();
        product.CategoryId = dto.CategoryId;
        product.BrandId = dto.BrandId;
        product.IsActive = dto.IsActive;

        _repository.Update(product);
    }

    public async Task DeleteAsync(int productId)
    {
        var product = await _repository.GetByIdAsync(productId);

        if (product == null)
            throw new NotFoundException("Product not found.");

        _repository.Delete(product);
    }

    private static ProductResponseDto MapToResponse(Product product)
    {
        return new ProductResponseDto
        {
            ProductId = product.ProductId,
            ProductName = product.ProductName,
            Description = product.Description,
            CategoryId = product.CategoryId,
            CategoryName = product.Category.CategoryName,
            BrandId = product.BrandId,
            BrandName = product.Brand.BrandName,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt
        };
    }
}
