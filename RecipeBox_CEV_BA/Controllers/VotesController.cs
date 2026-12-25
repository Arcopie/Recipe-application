using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipeBox_CEV_BA.Data;
using RecipeBox_CEV_BA.Models;

namespace RecipeBox_CEV_BA.Controllers;

public class VotesController : Controller
{
    private readonly ApplicationDbContext db;
    private readonly UserManager<ApplicationUser> _userManager;

    public VotesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        db = context;
        _userManager = userManager;
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var userId = _userManager.GetUserId(User)!;

        var recipe = await db.Recipes
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
        {
            return NotFound();
        }

        if (recipe.UserId == userId)
        {
            return Forbid();
        }

        var deleted = await db.RecipeVotes
            .Where(v => v.RecipeId == id && v.UserId == userId)
            .ExecuteDeleteAsync();

        if (deleted == 0)
        {
            await AddVote(id, userId);
        }

        if (Request.Headers.XRequestedWith != "XMLHttpRequest")
        {
            return RedirectToAction("Details", "Recipes", new { id });
        }

        return Json(new
        {
            voted = await db.RecipeVotes.AnyAsync(v => v.RecipeId == id && v.UserId == userId),
            count = await db.RecipeVotes.CountAsync(v => v.RecipeId == id)
        });
    }

    private async Task AddVote(int recipeId, string userId)
    {
        db.RecipeVotes.Add(new RecipeVote
        {
            RecipeId = recipeId,
            UserId = userId,
            VotedAt = DateTime.Now
        });

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            var alreadyVoted = await db.RecipeVotes
                .AnyAsync(v => v.RecipeId == recipeId && v.UserId == userId);

            if (!alreadyVoted)
            {
                throw;
            }
        }
    }
}