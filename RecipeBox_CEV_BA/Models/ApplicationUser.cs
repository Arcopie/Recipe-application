using Microsoft.AspNetCore.Identity;

namespace RecipeBox_CEV_BA.Models;

public class ApplicationUser : IdentityUser
{
    public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();

    public virtual ICollection<RecipeVote> Votes { get; set; } = new List<RecipeVote>();

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<Collection> Collections { get; set; } = new List<Collection>();
}