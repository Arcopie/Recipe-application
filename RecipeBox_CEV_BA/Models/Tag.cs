using System.ComponentModel.DataAnnotations;

namespace RecipeBox_CEV_BA.Models;

public class Tag
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Numele tag-ului este obligatoriu")]
    [StringLength(30, ErrorMessage = "Tag-ul nu poate avea mai mult de 30 de caractere")]
    public string Name {  get; set; } = string.Empty;

    public virtual ICollection<RecipeTag> RecipeTags { get; set; } = new List<RecipeTag>();
}