using Microsoft.AspNetCore.Http;

namespace ClothingCommerce.Api.Services.Interfaces;

public interface ICloudinaryService
{
    Task<(string ImageUrl, string PublicId)> UploadImageAsync(
        IFormFile file,
        string folderName);

    Task DeleteImageAsync(string publicId);
}
