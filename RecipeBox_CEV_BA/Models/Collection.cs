using RecipeBox_CEV_BA.Models;
using System.ComponentModel.DataAnnotations;

namespace RecipeBox_CEV_BA.Models;

public class Collection
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Numele colectiei este obligatoriu")]
    [StringLength(100, ErrorMessage = "Numele colectiei nu poate avea mai mult de 100 de caractere")]
    public string Name { get; set; } = string.Empty;

    public bool IsPublic { get; set; }
    
    public string? UserId { get; set; }

    public virtual ApplicationUser? User { get; set; }

    public virtual ICollection<SavedRecipe> SavedRecipes { get; set; } = new List<SavedRecipe>();

}
