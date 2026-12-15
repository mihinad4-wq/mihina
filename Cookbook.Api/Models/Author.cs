namespace Cookbook.Api.Models;

public class Author
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Recipe> Recipes { get; } = [];
}
