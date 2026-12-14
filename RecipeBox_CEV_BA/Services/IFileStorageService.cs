using Microsoft.AspNetCore.Http;

namespace RecipeBox_CEV_BA.Services;

public interface IFileStorageService
{
    string? Validate(IFormFile file, MediaType type);

    Task<string> SaveAsync(IFormFile file, MediaType type);

    void Delete(string? path);
}
