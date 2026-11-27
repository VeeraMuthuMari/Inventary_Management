namespace Inventory.Core.Helpers;

public sealed record FileValidationOptions(
    IReadOnlyCollection<string> AllowedExtensions,
    IReadOnlyCollection<string> AllowedContentTypes,
    long MaxFileSizeBytes);

public static class FileHelper
{
    public static bool IsValid(string fileName, string contentType, long size, FileValidationOptions options)
    {
        if (size <= 0 || size > options.MaxFileSizeBytes)
            return false;

        var extension = Path.GetExtension(fileName);
        return !string.IsNullOrWhiteSpace(extension)
            && options.AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase)
            && options.AllowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase);
    }

    public static string CreateSafeFileName(string originalFileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(originalFileName);
        var extension = Path.GetExtension(originalFileName);
        return $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
    }
}
