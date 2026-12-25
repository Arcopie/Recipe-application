namespace RecipeBox_CEV_BA.ViewModels;

public class RecipeDetailsViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Ingredients { get; set; } = string.Empty;
    public int PrepTimeMinutes { get; set; }
    public int Servings { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ImagePath { get; set; }
    public string? VideoUrl { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? AuthorId { get; set; }
    public string? AuthorUserName { get; set; }
    public string? AuthorFirstName { get; set; }
    public string? AuthorLastName { get; set; }
    public string AuthorFullName => $"{AuthorFirstName} {AuthorLastName}".Trim();
    public List<string> Tags { get; set; } = new();
    public int VoteCount { get; set; }
    public bool HasVoted { get; set; }
    public bool IsOwner { get; set; }
}