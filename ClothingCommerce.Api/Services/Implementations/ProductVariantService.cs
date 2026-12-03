using ClothingCommerce.Api.DTOs.ProductVariants;
using ClothingCommerce.Api.Exceptions;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class ProductVariantService : IProductVariantService
{
    private readonly IProductVariantRepository _repository;

    public ProductVariantService(IProductVariantRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductVariantResponseDto>> GetAllAsync()
    {
        var variants = await _repository.GetAllAsync();

        return variants.Select(MapToResponse);
    }

    public async Task<IEnumerable<ProductVariantResponseDto>> GetByProductIdAsync(int productId)
    {
        bool productExists = await _repository.ProductExistsAsync(productId);

        if (!productExists)
            throw new NotFoundException("Product not found.");

        var variants = await _repository.GetByProductIdAsync(productId);

        return variants.Select(MapToResponse);
    }

    public async Task<ProductVariantResponseDto> GetByIdAsync(int productVariantId)
    {
        var variant = await _repository.GetByIdAsync(productVariantId);

        if (variant == null)
            throw new NotFoundException("Product variant not found.");

        return MapToResponse(variant);
    }

    public async Task<ProductVariantResponseDto> CreateAsync(ProductVariantCreateDto dto)
    {
        await ValidateReferencesAsync(dto.ProductId, dto.SizeId, dto.ColorId);

        string sku = dto.SKU.Trim();

        var existingVariant = await _repository.GetBySkuAsync(sku);

        if (existingVariant != null)
            throw new ConflictException("SKU already exists.");

        var variant = new ProductVariant
        {
            ProductId = dto.ProductId,
            SizeId = dto.SizeId,
            ColorId = dto.ColorId,
            SKU = sku,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            IsActive = true
        };

        await _repository.AddAsync(variant);

        var savedVariant = await _repository.GetByIdAsync(variant.ProductVariantId);

        if (savedVariant == null)
            throw new NotFoundException("Created product variant could not be retrieved.");

        return MapToResponse(savedVariant);
    }

    public async Task UpdateAsync(int productVariantId, ProductVariantUpdateDto dto)
    {
        var variant = await _repository.GetByIdAsync(productVariantId);

        if (variant == null)
            throw new NotFoundException("Product variant not found.");

        await ValidateReferencesAsync(dto.ProductId, dto.SizeId, dto.ColorId);

        string sku = dto.SKU.Trim();

        var existingVariant = await _repository.GetBySkuAsync(sku);

        if (existingVariant != null &&
            existingVariant.ProductVariantId != productVariantId)
        {
            throw new ConflictException("SKU already exists.");
        }

        variant.ProductId = dto.ProductId;
        variant.SizeId = dto.SizeId;
        variant.ColorId = dto.ColorId;
        variant.SKU = sku;
        variant.Price = dto.Price;
        variant.StockQuantity = dto.StockQuantity;
        variant.IsActive = dto.IsActive;

        _repository.Update(variant);
    }

    public async Task DeleteAsync(int productVariantId)
    {
        var variant = await _repository.GetByIdAsync(productVariantId);

        if (variant == null)
            throw new NotFoundException("Product variant not found.");

        _repository.Delete(variant);
    }

    private async Task ValidateReferencesAsync(
        int productId,
        int? sizeId,
        int? colorId)
    {
        bool productExists = await _repository.ProductExistsAsync(productId);

        if (!productExists)
            throw new BadRequestException("Invalid or inactive ProductId.");

        if (sizeId.HasValue)
        {
            bool sizeExists = await _repository.SizeExistsAsync(sizeId.Value);

            if (!sizeExists)
                throw new BadRequestException("Invalid or inactive SizeId.");
        }

        if (colorId.HasValue)
        {
            bool colorExists = await _repository.ColorExistsAsync(colorId.Value);

            if (!colorExists)
                throw new BadRequestException("Invalid or inactive ColorId.");
        }
    }

    private static ProductVariantResponseDto MapToResponse(ProductVariant variant)
    {
        return new ProductVariantResponseDto
        {
            ProductVariantId = variant.ProductVariantId,

            ProductId = variant.ProductId,
            ProductName = variant.Product.ProductName,

            SizeId = variant.SizeId,
            SizeName = variant.Size?.SizeName,

            ColorId = variant.ColorId,
            ColorName = variant.Color?.ColorName,
            HexCode = variant.Color?.HexCode,

            SKU = variant.SKU,
            Price = variant.Price,
            StockQuantity = variant.StockQuantity,
            IsActive = variant.IsActive
        };
    }
}
