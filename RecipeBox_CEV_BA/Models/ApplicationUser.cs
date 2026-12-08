using Microsoft.AspNetCore.Identity;

namespace RecipeBox_CEV_BA.Models;

public class ApplicationUser : IdentityUser
{
    public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
}