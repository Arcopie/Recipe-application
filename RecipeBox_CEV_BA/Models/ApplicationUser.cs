using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RecipeBox_CEV_BA.Models;

public class ApplicationUser : IdentityUser
{
    // Name about and pfp
    [Required(ErrorMessage= "First name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 50 characters.")]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 50 characters.")]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [StringLength(640, ErrorMessage = "About section cannot exceed 640 characters.")]
    [Display(Name = "About")]
    public string? About { get; set; }

    [StringLength(250)]
    [Display(Name = "Profile Image")]
    public string? ProfileImage { get; set; }




    public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    public virtual ICollection<RecipeVote> Votes { get; set; } = new List<RecipeVote>();

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<Collection> Collections { get; set; } = new List<Collection>();
}