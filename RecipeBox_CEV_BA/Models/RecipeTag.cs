namespace RecipeBox_CEV_BA.Models;

public class RecipeTag
{
    public int RecipeId {  get; set; }
    public int TagId { get; set;  }

    public virtual Recipe? Recipe { get; set; }
    public virtual Tag? Tag { get; set; }

}