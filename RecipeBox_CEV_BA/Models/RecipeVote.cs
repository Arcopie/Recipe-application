using RecipeBox_CEV_BA.Models;

namespace RecipeBox_CEV_BA.Models;

public class RecipeVote
{
    public string UserId { get; set; } = string.Empty;
    public int RecipeId { get; set; }

    public DateTime VotedAt { get; set;  }

    public virtual ApplicationUser? User { get; set; }
    public virtual Recipe? Recipe { get; set;  }
}