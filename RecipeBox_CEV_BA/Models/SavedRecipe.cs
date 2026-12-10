namespace RecipeBox_CEV_BA.Models;

public class SavedRecipe
{
    public int CollectionId { get; set; }
    public int RecipeId {  get; set; }

    public DateTime AddedAt { get; set;  }

    public virtual Collection? Collection { get; set; }
    public virtual Recipe? Recipe { get; set;  }

}