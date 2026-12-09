using System.ComponentModel;
using System.ComponentModel.DataAnnotations;


namespace RecipeBox_CEV_BA.Models;

public class Recipe
{
    [Key]
    public int ID { get; set; }

    [Required(ErrorMessage = "Titlul este obligatoriu")]
    [StringLength(100, ErrorMessage = "Titlul nu poate avea mai mult de 100 de caractere")]
    [MinLength(3, ErrorMessage = "Titlul trebuie sa aiba cel putin 3 caractere")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrierea este obligatorie")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lista de ingrediente este obligatorie")]
    public string Ingredients { get; set; } = string.Empty;

    [Required(ErrorMessage = "Timpul de preparare este obligatoriu")]
    [Range(1, 360, ErrorMessage = "Timpul de preparare trebuie sa fie intre 1 si 360 de minute")]
    public int? PrepTimeMinutes { get; set; }

    [Required(ErrorMessage = "Numarul de portii este obligatoriu")]
    [Range(1, 100, ErrorMessage = "Numarul de portii trebuie sa fie intre 1 si 100")]
    public int? Servings { get; set; }

    [StringLength(260)]
    public string? ImagePath { get; set; }

    [StringLength(500)]
    public string? VideoUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    [Required(ErrorMessage = "Categoria este obligatorie")]
    public int? CategoryId { get; set; }

    public virtual Category? Category { get; set; }

    public string? UserId { get; set; }

    public virtual ApplicationUser? User { get; set; }

    public virtual ICollection<RecipeTag> RecipeTags { get; set; } = new List<RecipeTag>();

    public virtual ICollection<RecipeVote> Votes { get; set; } = new List<RecipeVote>();

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual ICollection<SavedRecipe> SavedRecipes { get; set; } = new List<SavedRecipe>();
}
