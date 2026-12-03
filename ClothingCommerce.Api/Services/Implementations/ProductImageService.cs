using ClothingCommerce.Api.DTOs.ProductImages;
using ClothingCommerce.Api.Exceptions;
using ClothingCommerce.Api.Models;
using ClothingCommerce.Api.Repositories.Interfaces;
using ClothingCommerce.Api.Services.Interfaces;

namespace ClothingCommerce.Api.Services.Implementations;

public class ProductImageService : IProductImageService
{
    private readonly IProductImageRepository _repository;
    private readonly ICloudinaryService _cloudinaryService;

    public ProductImageService(
        IProductImageRepository repository,
        ICloudinaryService cloudinaryService)
    {
        _repository = repository;
        _cloudinaryService = cloudinaryService;
    }

    public async Task<IEnumerable<ProductImageResponseDto>> GetAllAsync()
    {
        var images = await _repository.GetAllAsync();

        return images.Select(MapToResponse);
    }

    public async Task<IEnumerable<ProductImageResponseDto>> GetByProductIdAsync(
        int productId)
    {
        bool productExists = await _repository.ProductExistsAsync(productId);

        if (!productExists)
            throw new NotFoundException("Product not found.");

        var images = await _repository.GetByProductIdAsync(productId);

        return images.Select(MapToResponse);
    }

    public async Task<ProductImageResponseDto> GetByIdAsync(int productImageId)
    {
        var image = await _repository.GetByIdAsync(productImageId);

        if (image == null)
            throw new NotFoundException("Product image not found.");

        return MapToResponse(image);
    }

    public async Task<ProductImageResponseDto> CreateAsync(
        ProductImageCreateDto dto)
    {
        bool productExists = await _repository.ProductExistsAsync(dto.ProductId);

        if (!productExists)
            throw new BadRequestException("Invalid or inactive ProductId.");

        // Upload image to Cloudinary first.
        var uploaded = await _cloudinaryService.UploadImageAsync(
            dto.Image,
            "thread-form/products");

        var image = new ProductImage
        {
            ProductId = dto.ProductId,
            ImageUrl = uploaded.ImageUrl,
            PublicId = uploaded.PublicId,
            IsPrimary = dto.IsPrimary,
            DisplayOrder = dto.DisplayOrder
        };

        ProductImage? previousPrimary = null;

        try
        {
            // If this is the new primary image, unset the previous one.
            if (dto.IsPrimary)
            {
                previousPrimary =
                    await _repository.GetPrimaryImageAsync(dto.ProductId);

                if (previousPrimary != null)
                {
                    previousPrimary.IsPrimary = false;
                    _repository.Update(previousPrimary);
                }
            }

            await _repository.AddAsync(image);

            var savedImage =
                await _repository.GetByIdAsync(image.ProductImageId);

            if (savedImage == null)
                throw new InvalidOperationException(
                    "Uploaded image record could not be retrieved.");

            return MapToResponse(savedImage);
        }
        catch
        {
            // Restore previous primary image if database operation fails.
            if (previousPrimary != null)
            {
                previousPrimary.IsPrimary = true;
                _repository.Update(previousPrimary);
            }

            // Remove newly uploaded Cloudinary image.
            await _cloudinaryService.DeleteImageAsync(uploaded.PublicId);

            throw;
        }
    }

    public async Task UpdateAsync(
        int productImageId,
        ProductImageUpdateDto dto)
    {
        var image = await _repository.GetByIdAsync(productImageId);

        if (image == null)
            throw new NotFoundException("Product image not found.");

        string oldPublicId = image.PublicId;

        string? newPublicId = null;
        ProductImage? previousPrimary = null;
        bool primaryChanged = false;

        try
        {
            // Upload replacement image only if a new file is supplied.
            if (dto.Image != null)
            {
                var uploaded = await _cloudinaryService.UploadImageAsync(
                    dto.Image,
                    "thread-form/products");

                image.ImageUrl = uploaded.ImageUrl;
                image.PublicId = uploaded.PublicId;
                newPublicId = uploaded.PublicId;
            }

            // If selecting this image as primary, unset the previous one.
            if (dto.IsPrimary)
            {
                previousPrimary =
                    await _repository.GetPrimaryImageAsync(image.ProductId);

                if (previousPrimary != null &&
                    previousPrimary.ProductImageId != productImageId)
                {
                    previousPrimary.IsPrimary = false;
                    _repository.Update(previousPrimary);
                    primaryChanged = true;
                }
            }

            image.IsPrimary = dto.IsPrimary;
            image.DisplayOrder = dto.DisplayOrder;

            _repository.Update(image);
        }
        catch
        {
            // Restore the previous primary image if necessary.
            if (primaryChanged && previousPrimary != null)
            {
                previousPrimary.IsPrimary = true;
                _repository.Update(previousPrimary);
            }

            // Clean up the newly uploaded image if DB update failed.
            if (!string.IsNullOrWhiteSpace(newPublicId))
                await _cloudinaryService.DeleteImageAsync(newPublicId);

            throw;
        }

        // Delete old Cloudinary image only after DB update succeeds.
        if (!string.IsNullOrWhiteSpace(newPublicId) &&
            !string.IsNullOrWhiteSpace(oldPublicId))
        {
            await _cloudinaryService.DeleteImageAsync(oldPublicId);
        }
    }

    public async Task DeleteAsync(int productImageId)
    {
        var image = await _repository.GetByIdAsync(productImageId);

        if (image == null)
            throw new NotFoundException("Product image not found.");

        // Delete the database record first.
        _repository.Delete(image);

        // Then delete the image from Cloudinary.
        if (!string.IsNullOrWhiteSpace(image.PublicId))
        {
            await _cloudinaryService.DeleteImageAsync(image.PublicId);
        }
    }

    private static ProductImageResponseDto MapToResponse(
        ProductImage image)
    {
        return new ProductImageResponseDto
        {
            ProductImageId = image.ProductImageId,
            ProductId = image.ProductId,
            ProductName = image.Product.ProductName,
            ImageUrl = image.ImageUrl,
            IsPrimary = image.IsPrimary,
            DisplayOrder = image.DisplayOrder
        };
    }
}
