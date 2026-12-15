namespace Cookbook.Api.Models;

public class Recipe
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public int CookingMinutes { get; set; }
    public int Servings { get; set; }
    public required string[] Ingredients { get; set; }
    public required string[] Steps { get; set; }

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
}
