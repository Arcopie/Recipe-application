using System.ComponentModel.DataAnnotations;

namespace RecipeBox_CEV_BA.Models;


public class Comment
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Continutul comentariului este obligatoriu")]
    [StringLength(1000, ErrorMessage = "Comentariul nu poate avea mai mult de 1000 de caractere")]
    public string Content { get; set;  }  = string.Empty;

    public DateTime CreatedAt { get; set;  }

    public int RecipeId { get; set; }

    public virtual Recipe? Recipe { get; set; }

    public string? UserId { get; set; }

    public virtual ApplicationUser? User { get; set; }

}