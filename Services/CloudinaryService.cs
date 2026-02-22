using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Articles.Configuration;
using Microsoft.Extensions.Options;

namespace Articles.Services;

public interface ICloudinaryService
{
    Task<(bool Success, string? ImageUrl, string? PublicId, string? ErrorMessage)> UploadImageAsync(IFormFile file);
    Task<bool> DeleteImageAsync(string publicId);
}

public class CloudinaryService : ICloudinaryService
{
    private readonly Cloudinary _cloudinary;
    private readonly ILogger<CloudinaryService> _logger;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private static readonly string[] AllowedContentTypes = { "image/jpeg", "image/jpg", "image/png", "image/webp" };
    private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

    public CloudinaryService(IOptions<CloudinarySettings> settings, ILogger<CloudinaryService> logger)
    {
        _logger = logger;
        
        var account = new Account(
            settings.Value.CloudName,
            settings.Value.ApiKey,
            settings.Value.ApiSecret);
        
        _cloudinary = new Cloudinary(account);
    }

    public async Task<(bool Success, string? ImageUrl, string? PublicId, string? ErrorMessage)> UploadImageAsync(IFormFile file)
    {
        try
        {
            // Validate file exists
            if (file == null || file.Length == 0)
            {
                return (false, null, null, "Image file is required");
            }

            // Validate file size
            if (file.Length > MaxFileSize)
            {
                return (false, null, null, $"Image file size cannot exceed {MaxFileSize / 1024 / 1024}MB");
            }

            // Validate file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                return (false, null, null, $"Invalid file extension. Allowed extensions: {string.Join(", ", AllowedExtensions)}");
            }

            // Validate content type
            if (string.IsNullOrEmpty(file.ContentType) || !file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                return (false, null, null, "File must be an image");
            }

            if (!AllowedContentTypes.Contains(file.ContentType.ToLowerInvariant()))
            {
                return (false, null, null, $"Invalid content type. Allowed types: {string.Join(", ", AllowedContentTypes)}");
            }

            // Upload to Cloudinary
            await using var stream = file.OpenReadStream();
            
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = "articles",
                UseFilename = false,
                UniqueFilename = true,
                Overwrite = false
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            if (uploadResult.Error != null)
            {
                _logger.LogError("Cloudinary upload error: {Error}", uploadResult.Error.Message);
                return (false, null, null, $"Failed to upload image: {uploadResult.Error.Message}");
            }

            _logger.LogInformation("Successfully uploaded image to Cloudinary. PublicId: {PublicId}", uploadResult.PublicId);
            
            return (true, uploadResult.SecureUrl.ToString(), uploadResult.PublicId, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading image to Cloudinary");
            return (false, null, null, "An error occurred while uploading the image");
        }
    }

    public async Task<bool> DeleteImageAsync(string publicId)
    {
        try
        {
            if (string.IsNullOrEmpty(publicId))
            {
                return false;
            }

            var deletionParams = new DeletionParams(publicId);
            var result = await _cloudinary.DestroyAsync(deletionParams);

            if (result.Result == "ok")
            {
                _logger.LogInformation("Successfully deleted image from Cloudinary. PublicId: {PublicId}", publicId);
                return true;
            }

            _logger.LogWarning("Failed to delete image from Cloudinary. PublicId: {PublicId}, Result: {Result}", publicId, result.Result);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting image from Cloudinary. PublicId: {PublicId}", publicId);
            return false;
        }
    }
}
