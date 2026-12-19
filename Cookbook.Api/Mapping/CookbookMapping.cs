using System.Linq.Expressions;
using Cookbook.Api.Contracts;
using Cookbook.Api.Models;
using Cookbook.Api.Repositories;

namespace Cookbook.Api.Mapping;

public static class CookbookMapping
{
    // Проекции выполняются в SQL, без загрузки коллекций рецептов в память.
    public static Task<List<AuthorDto>> ToDtoListAsync(this IRepository<Author> source,
        Expression<Func<Author, bool>>? filter = null) =>
        source.GetAllAsync(a => new AuthorDto(a.Id, a.Name, a.Recipes.Count), filter);

    public static Task<List<CategoryDto>> ToDtoListAsync(this IRepository<Category> source,
        Expression<Func<Category, bool>>? filter = null) =>
        source.GetAllAsync(c => new CategoryDto(c.Id, c.Name, c.Recipes.Count), filter);

    public static Task<List<RecipeSummaryDto>> ToSummaryListAsync(this IRepository<Recipe> source,
        Expression<Func<Recipe, bool>> filter) =>
        source.GetAllAsync(r => new RecipeSummaryDto(r.Id, r.Title, r.CookingMinutes,
            r.Servings, r.AuthorId, r.Author.Name, r.CategoryId, r.Category.Name), filter);

    public static Task<List<RecipeDto>> ToDtoListAsync(this IRepository<Recipe> source,
        Expression<Func<Recipe, bool>> filter) =>
        source.GetAllAsync(r => new RecipeDto(r.Id, r.Title, r.CookingMinutes,
            r.Servings, r.AuthorId, r.Author.Name, r.CategoryId, r.Category.Name,
            r.Ingredients, r.Steps), filter);

    public static Author ToModel(this AuthorRequest request) => new() { Name = request.Name.Trim() };
    public static Category ToModel(this CategoryRequest request) => new() { Name = request.Name.Trim() };

    public static void ApplyTo(this AuthorRequest request, Author author) => author.Name = request.Name.Trim();
    public static void ApplyTo(this CategoryRequest request, Category category) => category.Name = request.Name.Trim();

    public static Recipe ToModel(this RecipeRequest request) => new()
    {
        Title = request.Title.Trim(),
        CookingMinutes = request.CookingMinutes,
        Servings = request.Servings,
        Ingredients = request.Ingredients,
        Steps = request.Steps,
        AuthorId = request.AuthorId,
        CategoryId = request.CategoryId
    };

    public static void ApplyTo(this RecipeRequest request, Recipe recipe)
    {
        recipe.Title = request.Title.Trim();
        recipe.CookingMinutes = request.CookingMinutes;
        recipe.Servings = request.Servings;
        recipe.Ingredients = request.Ingredients;
        recipe.Steps = request.Steps;
        recipe.AuthorId = request.AuthorId;
        recipe.CategoryId = request.CategoryId;
    }
}
