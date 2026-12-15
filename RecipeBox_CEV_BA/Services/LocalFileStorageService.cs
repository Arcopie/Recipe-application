using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace RecipeBox_CEV_BA.Services;

public class LocalFileStorageService : IFileStorageService
{
    private const string UploadsFolder = "uploads";

    private static readonly Dictionary<MediaType, MediaRules> Rules = new()
    {
        [MediaType.Image] = new MediaRules("images", new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }, 10 * 1024 * 1024),
        [MediaType.Video] = new MediaRules("videos", new[] { ".mp4", ".webm" }, 50 * 1024 * 1024)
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
            return "The file is empty";
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!rules.AllowedExtensions.Contains(extension))
        {
            return "Only the files of the following type are allowed: " + string.Join(", ", rules.AllowedExtensions) + ".";
        }

        if(file.Length > rules.MaxSizeBytes)
        {
            return $"File can't surpass {rules.MaxSizeBytes / (1024 * 1024)} MB.";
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
        if(string.IsNullOrWhiteSpace(path) || !path.StartsWith("/" + UploadsFolder + "/", StringComparison.OrdinalIgnoreCase))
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

    private record MediaRules(string Folder, string[] AllowedExtensions, long MaxSizeBytes);

    


}