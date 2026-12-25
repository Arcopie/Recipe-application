using System.Net;
using System.Text.RegularExpressions;
using Ganss.Xss;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecipeBox_CEV_BA.Data;
using RecipeBox_CEV_BA.Helpers;
using RecipeBox_CEV_BA.Models;
using RecipeBox_CEV_BA.Services;
using RecipeBox_CEV_BA.ViewModels;

namespace RecipeBox_CEV_BA.Controllers;

public class RecipesController : Controller
{
    private const long MaxRecipeRequestBytes = 64L * 1024 * 1024;

    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IHtmlSanitizer _sanitizer;
    private readonly IFileStorageService _storage;

    public RecipesController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IHtmlSanitizer sanitizer,
        IFileStorageService storage)
    {
        db = context;
        _userManager = userManager;
        _sanitizer = sanitizer;
        _storage = storage;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var currentUserId = _userManager.GetUserId(User);

        var model = await db.Recipes
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new RecipeDetailsViewModel
            {
                Id = r.Id,
                Title = r.Title,
                Description = r.Description,
                Ingredients = r.Ingredients,
                PrepTimeMinutes = r.PrepTimeMinutes ?? 0,
                Servings = r.Servings ?? 0,
                CreatedAt = r.CreatedAt,
                ImagePath = r.ImagePath,
                VideoUrl = r.VideoUrl,
                CategoryName = r.Category != null ? r.Category.Name : string.Empty,
                AuthorId = r.UserId,
                AuthorUserName = r.User != null ? r.User.UserName : null,
                AuthorFirstName = r.User != null ? r.User.FirstName : null,
                AuthorLastName = r.User != null ? r.User.LastName : null,
                Tags = r.RecipeTags
                    .Select(rt => rt.Tag!.Name)
                    .OrderBy(name => name)
                    .ToList(),
                VoteCount = r.Votes.Count(),
                IsOwner = currentUserId != null && r.UserId == currentUserId
            })
            .FirstOrDefaultAsync();

        if (model == null)
        {
            return NotFound();
        }

        model.Description = _sanitizer.Sanitize(model.Description);

        return View(model);
    }

    [Authorize]
    public async Task<IActionResult> New()
    {
        var model = new RecipeFormViewModel
        {
            Categories = await GetAllCategories()
        };

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxRecipeRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRecipeRequestBytes)]
    public async Task<IActionResult> New(RecipeFormViewModel model)
    {
        SanitizeDescription(model);

        await ValidateCategory(model);
        ValidateFile(model.ImageFile, MediaType.Image, nameof(RecipeFormViewModel.ImageFile));
        ValidateFile(model.VideoFile, MediaType.Video, nameof(RecipeFormViewModel.VideoFile));

        if (!ModelState.IsValid)
        {
            model.Categories = await GetAllCategories();
            return View(model);
        }

        var recipe = new Recipe
        {
            Title = model.Title.Trim(),
            Description = model.Description,
            Ingredients = IngredientsHelper.Normalize(model.Ingredients),
            PrepTimeMinutes = model.PrepTimeMinutes,
            Servings = model.Servings,
            CategoryId = model.CategoryId,
            UserId = _userManager.GetUserId(User),
            CreatedAt = DateTime.Now
        };

        db.Recipes.Add(recipe);
        await SaveRecipe(recipe, model);

        TempData["message"] = "Reteta a fost adaugata";
        TempData["messageType"] = "alert-success";

        return RedirectToAction("Details", new { id = recipe.Id });
    }

    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var recipe = await db.Recipes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return NotFound();
        }

        if (!IsOwner(recipe))
        {
            return Forbid();
        }

        var model = new RecipeFormViewModel
        {
            Title = recipe.Title,
            Description = _sanitizer.Sanitize(recipe.Description),
            Ingredients = recipe.Ingredients,
            PrepTimeMinutes = recipe.PrepTimeMinutes,
            Servings = recipe.Servings,
            CategoryId = recipe.CategoryId,
            CurrentImagePath = recipe.ImagePath,
            CurrentVideoPath = recipe.VideoUrl,
            Categories = await GetAllCategories()
        };

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaxRecipeRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = MaxRecipeRequestBytes)]
    public async Task<IActionResult> Edit(int id, RecipeFormViewModel model)
    {
        var recipe = await db.Recipes.FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return NotFound();
        }

        if (!IsOwner(recipe))
        {
            return Forbid();
        }

        SanitizeDescription(model);
        await ValidateCategory(model);
        ValidateFile(model.ImageFile, MediaType.Image, nameof(RecipeFormViewModel.ImageFile));
        ValidateFile(model.VideoFile, MediaType.Video, nameof(RecipeFormViewModel.VideoFile));

        if (!ModelState.IsValid)
        {
            model.Categories = await GetAllCategories();
            model.CurrentImagePath = recipe.ImagePath;
            model.CurrentVideoPath = recipe.VideoUrl;
            return View(model);
        }

        recipe.Title = model.Title.Trim();
        recipe.Description = model.Description;
        recipe.Ingredients = IngredientsHelper.Normalize(model.Ingredients);
        recipe.PrepTimeMinutes = model.PrepTimeMinutes;
        recipe.Servings = model.Servings;
        recipe.CategoryId = model.CategoryId;

        await SaveRecipe(recipe, model);

        TempData["message"] = "Reteta a fost modificata";
        TempData["messageType"] = "alert-success";

        return RedirectToAction("Details", new { id = recipe.Id });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var recipe = await db.Recipes.FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return NotFound();
        }

        if (!IsOwner(recipe))
        {
            return Forbid();
        }

        db.Recipes.Remove(recipe);
        await db.SaveChangesAsync();

        _storage.Delete(recipe.ImagePath);
        _storage.Delete(recipe.VideoUrl);

        TempData["message"] = "Reteta a fost stearsa";
        TempData["messageType"] = "alert-success";

        return RedirectToAction("Index", "Home");
    }

    private bool IsOwner(Recipe recipe)
    {
        var currentUserId = _userManager.GetUserId(User);
        return currentUserId != null && recipe.UserId == currentUserId;
    }

    private async Task ValidateCategory(RecipeFormViewModel model)
    {
        if (model.CategoryId.HasValue
            && !await db.Categories.AnyAsync(c => c.Id == model.CategoryId.Value))
        {
            ModelState.AddModelError(nameof(RecipeFormViewModel.CategoryId), "Categoria selectata nu exista");
        }
    }

    private void ValidateFile(IFormFile? file, MediaType type, string key)
    {
        if (file == null)
        {
            return;
        }

        var error = _storage.Validate(file, type);
        if (error != null)
        {
            ModelState.AddModelError(key, error);
        }
    }

    private async Task SaveRecipe(Recipe recipe, RecipeFormViewModel model)
    {
        var oldImagePath = recipe.ImagePath;
        var oldVideoPath = recipe.VideoUrl;
        string? newImagePath = null;
        string? newVideoPath = null;

        try
        {
            if (model.ImageFile != null)
            {
                newImagePath = await _storage.SaveAsync(model.ImageFile, MediaType.Image);
            }

            if (model.VideoFile != null)
            {
                newVideoPath = await _storage.SaveAsync(model.VideoFile, MediaType.Video);
            }

            if (newImagePath != null || model.RemoveImage)
            {
                recipe.ImagePath = newImagePath;
            }

            if (newVideoPath != null || model.RemoveVideo)
            {
                recipe.VideoUrl = newVideoPath;
            }

            await db.SaveChangesAsync();
        }
        catch
        {
            _storage.Delete(newImagePath);
            _storage.Delete(newVideoPath);
            throw;
        }

        if (recipe.ImagePath != oldImagePath)
        {
            _storage.Delete(oldImagePath);
        }

        if (recipe.VideoUrl != oldVideoPath)
        {
            _storage.Delete(oldVideoPath);
        }
    }

    private void SanitizeDescription(RecipeFormViewModel model)
    {
        var key = nameof(RecipeFormViewModel.Description);

        model.Description = _sanitizer.Sanitize(model.Description ?? string.Empty);
        ModelState.SetModelValue(key, model.Description, model.Description);

        if (ModelState.GetValidationState(key) != ModelValidationState.Invalid
            && !HasVisibleText(model.Description))
        {
            ModelState.AddModelError(key, "Descrierea este obligatorie");
        }
    }

    private static bool HasVisibleText(string html)
    {
        var text = Regex.Replace(html, "<[^>]*>", " ");
        text = WebUtility.HtmlDecode(text);
        return !string.IsNullOrWhiteSpace(text);
    }

    private async Task<IEnumerable<SelectListItem>> GetAllCategories()
    {
        return await db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToListAsync();
    }
}