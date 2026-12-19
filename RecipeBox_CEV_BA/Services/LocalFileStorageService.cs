using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace RecipeBox_CEV_BA.Services;

public class LocalFileStorageService : IFileStorageService
{
    private const string UploadsFolder = "uploads";
    private const int HeaderLength = 16;

    private static readonly Dictionary<MediaType, MediaRules> Rules = new()
    {
        [MediaType.Image] = new MediaRules(
            "images",
            new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" },
            new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp" },
            10 * 1024 * 1024),

        [MediaType.Video] = new MediaRules(
            "videos",
            new[] { ".mp4", ".webm" },
            new[] { "video/mp4", "video/webm" },
            50 * 1024 * 1024),

        [MediaType.ProfileImage] = new MediaRules(
            "profiles",
            new[] { ".jpg", ".jpeg", ".png", ".webp" },
            new[] { "image/jpeg", "image/jpg", "image/png", "image/webp" },
            2 * 1024 * 1024)
    };

    private readonly IWebHostEnvironment _env;

    public LocalFileStorageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public string? Validate(IFormFile file, MediaType type)
    {
        var rules = Rules[type];

        if (file == null || file.Length == 0)
        {
            return "Fisierul este gol.";
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!rules.AllowedExtensions.Contains(extension))
        {
            return "Sunt permise doar fisiere de tipul: " + string.Join(", ", rules.AllowedExtensions) + ".";
        }

        var contentType = (file.ContentType ?? string.Empty).Split(';')[0].Trim().ToLowerInvariant();

        if (!rules.AllowedContentTypes.Contains(contentType))
        {
            return "Tipul fisierului nu este permis.";
        }

        if (file.Length > rules.MaxSizeBytes)
        {
            return $"Fisierul nu poate depasi {rules.MaxSizeBytes / (1024 * 1024)} MB.";
        }

        if (!HasValidSignature(file, extension))
        {
            return "Continutul fisierului nu corespunde extensiei.";
        }

        return null;
    }

    public async Task<string> SaveAsync(IFormFile file, MediaType type)
    {
        var error = Validate(file, type);
        if (error != null)
        {
            throw new InvalidOperationException(error);
        }

        var rules = Rules[type];
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = Guid.NewGuid().ToString() + extension;

        var folderPath = Path.Combine(_env.WebRootPath, UploadsFolder, rules.Folder);
        Directory.CreateDirectory(folderPath);

        var storagePath = Path.Combine(folderPath, fileName);

        using (var fileStream = new FileStream(storagePath, FileMode.Create))
        {
            await file.CopyToAsync(fileStream);
        }

        return $"/{UploadsFolder}/{rules.Folder}/{fileName}";
    }

    public void Delete(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)
            || !path.StartsWith("/" + UploadsFolder + "/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var uploadsRoot = Path.GetFullPath(Path.Combine(_env.WebRootPath, UploadsFolder));
        var relativePath = path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine(_env.WebRootPath, relativePath));

        if (!fullPath.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private static bool HasValidSignature(IFormFile file, string extension)
    {
        var header = new byte[HeaderLength];
        int length;

        using (var stream = file.OpenReadStream())
        {
            length = ReadHeader(stream, header);
        }

        return extension switch
        {
            ".jpg" or ".jpeg" => Matches(header, length, 0, 0xFF, 0xD8, 0xFF),
            ".png" => Matches(header, length, 0, 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A),
            ".gif" => Matches(header, length, 0, 0x47, 0x49, 0x46, 0x38),
            ".webp" => Matches(header, length, 0, 0x52, 0x49, 0x46, 0x46)
                       && Matches(header, length, 8, 0x57, 0x45, 0x42, 0x50),
            ".mp4" => Matches(header, length, 4, 0x66, 0x74, 0x79, 0x70),
            ".webm" => Matches(header, length, 0, 0x1A, 0x45, 0xDF, 0xA3),
            _ => false
        };
    }

    private static int ReadHeader(Stream stream, byte[] buffer)
    {
        var total = 0;

        while (total < buffer.Length)
        {
            var read = stream.Read(buffer, total, buffer.Length - total);
            if (read == 0)
            {
                break;
            }

            total += read;
        }

        return total;
    }

    private static bool Matches(byte[] data, int length, int offset, params byte[] signature)
    {
        if (length < offset + signature.Length)
        {
            return false;
        }

        for (var i = 0; i < signature.Length; i++)
        {
            if (data[offset + i] != signature[i])
            {
                return false;
            }
        }

        return true;
    }

    private record MediaRules(
        string Folder,
        string[] AllowedExtensions,
        string[] AllowedContentTypes,
        long MaxSizeBytes);
}