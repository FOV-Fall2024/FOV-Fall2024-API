using Firebase.Storage;
using FOV.Infrastructure.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace FOV.Infrastructure.Helpers.FirebaseHandler;

public record StorageFile
{
    public string FileName { get; set; } = default!;
    public string FileUrl { get; set; } = default!;
}

public class StorageHandler
{
    private readonly FirebaseStorage _firebaseStorage;
    private readonly ILogger<StorageHandler> _logger;

    public StorageHandler(IOptions<FirebaseOptions> options, ILogger<StorageHandler> logger)
    {
        _logger = logger;
        var firebaseOptions = options.Value;
        var apiKey = firebaseOptions.ApiKey;
        var bucket = firebaseOptions.Bucket;

        if (string.IsNullOrWhiteSpace(bucket))
        {
            throw new InvalidOperationException("Firebase:Bucket is not configured.");
        }

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Firebase:ApiKey is not configured.");
        }

        _firebaseStorage = new FirebaseStorage(bucket, new FirebaseStorageOptions
        {
            AuthTokenAsyncFactory = () => Task.FromResult(apiKey)
        });
    }

    public async Task<StorageFile> UploadQrImageForTableAsync(Stream qrImageStream, string fileName)
    {
        var fileUrl = await _firebaseStorage
            .Child("qrcodes")
            .Child(fileName)
            .PutAsync(qrImageStream);

        return new StorageFile
        {
            FileName = fileName,
            FileUrl = fileUrl
        };
    }
    public async Task<StorageFile> UploadQrImageForAttendanceAsync(Stream qrImageStream, string fileName)
    {
        var fileUrl = await _firebaseStorage
            .Child("attendance")
            .Child(fileName)
            .PutAsync(qrImageStream);

        return new StorageFile
        {
            FileName = fileName,
            FileUrl = fileUrl
        };
    }

    public async Task<StorageFile> UploadImageAsync(IFormFile file, string fileName)
    {
        if (file == null || file.Length == 0)
        {
            throw new ArgumentException("File does not exist or is empty.", nameof(file));
        }

        using var stream = file.OpenReadStream();
        var cancellation = _firebaseStorage
            .Child(fileName) // Specify the folder where you want to upload
            .Child(file.FileName)
            .PutAsync(stream, CancellationToken.None);

        try
        {
            var result = await cancellation;

            return new StorageFile
            {
                FileName = fileName,
                FileUrl = result
            };
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Image upload was canceled.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to upload image {FileName}.", file.FileName);
            throw new InvalidOperationException("Failed to upload image.", ex);
        }
    }


}
