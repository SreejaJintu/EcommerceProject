using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using ClothingCommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ClothingCommerce.Api.Services.Implementations;

public class CloudinaryService : ICloudinaryService
{
    private readonly Cloudinary _cloudinary;

    public CloudinaryService(Cloudinary cloudinary)
    {
        _cloudinary = cloudinary;
    }

    public async Task<(string ImageUrl, string PublicId)> UploadImageAsync(
        IFormFile file,
        string folderName)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Please select an image.");

        // Maximum file size: 5 MB
        if (file.Length > 5 * 1024 * 1024)
            throw new ArgumentException("Image size cannot exceed 5 MB.");

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

        string extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
            throw new ArgumentException("Only JPG, JPEG, PNG and WEBP images are allowed.");

        var allowedContentTypes = new[]
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!allowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
            throw new ArgumentException("Invalid image content type.");

        using var stream = file.OpenReadStream();

        var uploadParams = new ImageUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Folder = folderName
        };

        var uploadResult = await _cloudinary.UploadAsync(uploadParams);

        if (uploadResult.Error != null)
            throw new InvalidOperationException(uploadResult.Error.Message);

        if (string.IsNullOrWhiteSpace(uploadResult.PublicId) ||
            uploadResult.SecureUrl == null)
        {
            throw new InvalidOperationException("Cloudinary image upload failed.");
        }

        return (
            uploadResult.SecureUrl.ToString(),
            uploadResult.PublicId
        );
    }

    public async Task DeleteImageAsync(string publicId)
    {
        if (string.IsNullOrWhiteSpace(publicId))
            throw new ArgumentException("Cloudinary Public ID is required.");

        var deleteParams = new DeletionParams(publicId);

        var result = await _cloudinary.DestroyAsync(deleteParams);

        if (result.Error != null)
            throw new InvalidOperationException(result.Error.Message);
    }
}
