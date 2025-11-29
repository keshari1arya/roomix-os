using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RoomixOS.Application.Assets.Interfaces;
using RoomixOS.Application.Common;

namespace RoomixOS.Infrastructure.Assets.Services;

/// <summary>
/// AWS S3 storage service implementation with tenant isolation
/// </summary>
public class S3StorageService : IS3StorageService
{
    private readonly IAmazonS3 _s3Client;
    private readonly IConfiguration _configuration;
    private readonly ILogger<S3StorageService> _logger;
    private readonly string _bucketName;

    public S3StorageService(
        IAmazonS3 s3Client,
        IConfiguration configuration,
        ILogger<S3StorageService> logger)
    {
        _s3Client = s3Client;
        _configuration = configuration;
        _logger = logger;
        _bucketName = _configuration["AWS:S3:BucketName"] ?? throw new InvalidOperationException("AWS S3 bucket name not configured");
    }

    public async Task<Result<string>> UploadAsync(string storageKey, Stream content, string contentType, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Uploading file to S3: {StorageKey}", storageKey);

        var request = new PutObjectRequest
        {
            BucketName = _bucketName,
            Key = storageKey,
            InputStream = content,
            ContentType = contentType,
            ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256
        };

        var response = await _s3Client.PutObjectAsync(request, cancellationToken);

        if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
        {
            var s3Url = $"https://{_bucketName}.s3.amazonaws.com/{storageKey}";
            _logger.LogInformation("File uploaded successfully to S3: {StorageKey}", storageKey);
            return Result<string>.Success(s3Url);
        }

        _logger.LogError("Failed to upload file to S3: {StorageKey}, Status: {StatusCode}", storageKey, response.HttpStatusCode);
        return Result<string>.Failure($"Failed to upload file. Status: {response.HttpStatusCode}");
    }

    public async Task<Result<(Stream Content, string ContentType, long ContentLength)>> DownloadAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Downloading file from S3: {StorageKey}", storageKey);

        var request = new GetObjectRequest
        {
            BucketName = _bucketName,
            Key = storageKey
        };

        var response = await _s3Client.GetObjectAsync(request, cancellationToken);

        if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
        {
            _logger.LogInformation("File downloaded successfully from S3: {StorageKey}", storageKey);
            return Result<(Stream, string, long)>.Success((response.ResponseStream, response.Headers.ContentType, response.ContentLength));
        }

        _logger.LogWarning("Failed to download file from S3: {StorageKey}, Status: {StatusCode}", storageKey, response.HttpStatusCode);
        return Result<(Stream, string, long)>.NotFound($"File not found: {storageKey}");
    }

    public async Task<Result> DeleteAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting file from S3: {StorageKey}", storageKey);

        var request = new DeleteObjectRequest
        {
            BucketName = _bucketName,
            Key = storageKey
        };

        var response = await _s3Client.DeleteObjectAsync(request, cancellationToken);

        if (response.HttpStatusCode == System.Net.HttpStatusCode.NoContent || response.HttpStatusCode == System.Net.HttpStatusCode.OK)
        {
            _logger.LogInformation("File deleted successfully from S3: {StorageKey}", storageKey);
            return Result.Success();
        }

        _logger.LogError("Failed to delete file from S3: {StorageKey}, Status: {StatusCode}", storageKey, response.HttpStatusCode);
        return Result.Failure($"Failed to delete file. Status: {response.HttpStatusCode}");
    }

    public async Task<Result<bool>> ExistsAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Checking if file exists in S3: {StorageKey}", storageKey);

        var request = new GetObjectMetadataRequest
        {
            BucketName = _bucketName,
            Key = storageKey
        };

        try
        {
            var response = await _s3Client.GetObjectMetadataAsync(request, cancellationToken);
            var exists = response.HttpStatusCode == System.Net.HttpStatusCode.OK;
            _logger.LogDebug("File existence check for S3: {StorageKey} = {Exists}", storageKey, exists);
            return Result<bool>.Success(exists);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            _logger.LogDebug("File does not exist in S3: {StorageKey}", storageKey);
            return Result<bool>.Success(false);
        }
        catch (AmazonS3Exception ex)
        {
            _logger.LogError(ex, "AWS S3 error during existence check: {StorageKey}", storageKey);
            return Result<bool>.Failure($"S3 existence check failed: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during existence check: {StorageKey}", storageKey);
            return Result<bool>.Failure($"Existence check failed: {ex.Message}");
        }
    }

    public async Task<Result<string>> GeneratePresignedUrlAsync(string storageKey, int expirationMinutes = 60, bool isPublic = false, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Generating presigned URL for S3: {StorageKey}, Expires: {ExpirationMinutes}min, Public: {IsPublic}",
            storageKey, expirationMinutes, isPublic);

        // For public assets, we might want to return direct S3 URLs or CloudFront URLs in the future
        if (isPublic)
        {
            var publicUrl = $"https://{_bucketName}.s3.amazonaws.com/{storageKey}";
            return Result<string>.Success(publicUrl);
        }

        var request = new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = storageKey,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddMinutes(expirationMinutes)
        };

        var presignedUrl = await _s3Client.GetPreSignedURLAsync(request);

        _logger.LogDebug("Presigned URL generated for S3: {StorageKey}", storageKey);
        return Result<string>.Success(presignedUrl);
    }

    public async Task<Result<(string ContentType, long ContentLength, DateTime LastModified)>> GetMetadataAsync(string storageKey, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Getting metadata for S3 file: {StorageKey}", storageKey);

        var request = new GetObjectMetadataRequest
        {
            BucketName = _bucketName,
            Key = storageKey
        };

        var response = await _s3Client.GetObjectMetadataAsync(request, cancellationToken);

        if (response.HttpStatusCode == System.Net.HttpStatusCode.OK)
        {
            _logger.LogDebug("Metadata retrieved for S3 file: {StorageKey}", storageKey);
            return Result<(string, long, DateTime)>.Success((
                response.Headers.ContentType,
                response.ContentLength,
                response.LastModified
            ));
        }

        _logger.LogWarning("Failed to get metadata for S3 file: {StorageKey}, Status: {StatusCode}", storageKey, response.HttpStatusCode);
        return Result<(string, long, DateTime)>.NotFound($"File not found: {storageKey}");
    }

    public async Task<Result> MoveAsync(string sourceKey, string destinationKey, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Moving S3 file from {SourceKey} to {DestinationKey}", sourceKey, destinationKey);

        try
        {
            // Step 1: Server-side copy from source to destination
            var copyRequest = new CopyObjectRequest
            {
                SourceBucket = _bucketName,
                SourceKey = sourceKey,
                DestinationBucket = _bucketName,
                DestinationKey = destinationKey,
                // Preserve metadata from source
                MetadataDirective = S3MetadataDirective.COPY,
                // Maintain server-side encryption
                ServerSideEncryptionMethod = ServerSideEncryptionMethod.AES256
            };

            var copyResponse = await _s3Client.CopyObjectAsync(copyRequest, cancellationToken);

            if (copyResponse.HttpStatusCode != System.Net.HttpStatusCode.OK)
            {
                _logger.LogError("Failed to copy S3 file from {SourceKey} to {DestinationKey}, Status: {StatusCode}",
                    sourceKey, destinationKey, copyResponse.HttpStatusCode);
                return Result.Failure($"Failed to copy file. Status: {copyResponse.HttpStatusCode}");
            }

            _logger.LogDebug("Successfully copied S3 file to: {DestinationKey}", destinationKey);

            // Step 2: Delete the source file
            var deleteRequest = new DeleteObjectRequest
            {
                BucketName = _bucketName,
                Key = sourceKey
            };

            var deleteResponse = await _s3Client.DeleteObjectAsync(deleteRequest, cancellationToken);

            if (deleteResponse.HttpStatusCode != System.Net.HttpStatusCode.NoContent &&
                deleteResponse.HttpStatusCode != System.Net.HttpStatusCode.OK)
            {
                _logger.LogWarning("Failed to delete source S3 file after copy: {SourceKey}, Status: {StatusCode}",
                    sourceKey, deleteResponse.HttpStatusCode);
                // Don't fail the operation if delete fails - the copy succeeded
                // In production, you might want to add this to a cleanup queue
            }
            else
            {
                _logger.LogDebug("Successfully deleted source S3 file: {SourceKey}", sourceKey);
            }

            _logger.LogInformation("Successfully moved S3 file from {SourceKey} to {DestinationKey}", sourceKey, destinationKey);
            return Result.Success();
        }
        catch (AmazonS3Exception ex)
        {
            _logger.LogError(ex, "AWS S3 error during move operation from {SourceKey} to {DestinationKey}: {Message}",
                sourceKey, destinationKey, ex.Message);
            return Result.Failure($"S3 move operation failed: {ex.Message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during S3 move from {SourceKey} to {DestinationKey}", sourceKey, destinationKey);
            return Result.Failure($"Failed to move file: {ex.Message}");
        }
    }
}
