using System.ComponentModel.DataAnnotations;

namespace Cookbook.Api.Contracts;

public record AuthorRequest([Required, MaxLength(120)] string Name);
public record CategoryRequest([Required, MaxLength(80)] string Name);

public record AuthorDto(int Id, string Name, int RecipeCount);
public record CategoryDto(int Id, string Name, int RecipeCount);
public record RecipeSummaryDto(int Id, string Title, int CookingMinutes, int Servings,
    int AuthorId, string Author, int CategoryId, string Category);
public record RecipeDto(int Id, string Title, int CookingMinutes, int Servings,
    int AuthorId, string Author, int CategoryId, string Category,
    string[] Ingredients, string[] Steps);
