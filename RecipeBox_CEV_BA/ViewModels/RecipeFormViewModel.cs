using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using RecipeBox_CEV_BA.Validation;

namespace RecipeBox_CEV_BA.ViewModels;

public class RecipeFormViewModel
{
    [Required(ErrorMessage = "Titlul este obligatoriu")]
    [StringLength(100, ErrorMessage = "Titlul nu poate avea mai mult de 100 de caractere")]
    [MinLength(3, ErrorMessage = "Titlul trebuie sa aiba cel putin 3 caractere")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Descrierea este obligatorie")]
    [StringLength(10000, ErrorMessage = "Descrierea este prea lunga")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lista de ingrediente este obligatorie")]
    [StringLength(5000, ErrorMessage = "Lista de ingrediente nu poate avea mai mult de 5000 de caractere")]
    [IngredientsList]
    public string Ingredients { get; set; } = string.Empty;

    [Required(ErrorMessage = "Timpul de preparare este obligatoriu")]
    [Range(1, 1440, ErrorMessage = "Timpul de preparare trebuie sa fie intre 1 si 1440 de minute")]
    public int? PrepTimeMinutes { get; set; }

    [Required(ErrorMessage = "Numarul de portii este obligatoriu")]
    [Range(1, 100, ErrorMessage = "Numarul de portii trebuie sa fie intre 1 si 100")]
    public int? Servings { get; set; }

    [Required(ErrorMessage = "Categoria este obligatorie")]
    public int? CategoryId { get; set; }

    public IFormFile? ImageFile { get; set; }

    public bool RemoveImage { get; set; }

    [BindNever]
    public string? CurrentImagePath { get; set; }

    public VideoSource VideoSource { get; set; }

    public IFormFile? VideoFile { get; set; }

    [StringLength(500, ErrorMessage = "Link-ul nu poate avea mai mult de 500 de caractere")]
    public string? VideoLink { get; set; }

    [BindNever]
    public string? CurrentVideoPath { get; set; }

    [ValidateNever]
    public IEnumerable<SelectListItem> Categories { get; set; } = Enumerable.Empty<SelectListItem>();
}