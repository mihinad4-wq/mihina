using Cookbook.Api.Contracts;
using Cookbook.Api.Data;
using Cookbook.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Controllers;

[ApiController]
[Route("api/recipes")]
public class RecipesController(CookbookContext db, ILogger<RecipesController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? categoryId, [FromQuery] int? authorId)
    {
        var recipes = db.Recipes.AsQueryable();
        if (categoryId.HasValue)
            recipes = recipes.Where(r => r.CategoryId == categoryId.Value);
        if (authorId.HasValue)
            recipes = recipes.Where(r => r.AuthorId == authorId.Value);

        return Ok(await recipes.OrderBy(r => r.Id).Select(r => new
        {
            r.Id, r.Title, r.CookingMinutes, r.Servings,
            r.AuthorId, Author = r.Author.Name,
            r.CategoryId, Category = r.Category.Name
        }).ToListAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var recipe = await db.Recipes.Where(r => r.Id == id).Select(r => new
        {
            r.Id, r.Title, r.CookingMinutes, r.Servings,
            r.AuthorId, Author = r.Author.Name,
            r.CategoryId, Category = r.Category.Name,
            r.Ingredients, r.Steps
        }).SingleOrDefaultAsync();

        return recipe is null ? NotFound() : Ok(recipe);
    }

    [HttpPost]
    public async Task<IActionResult> Create(RecipeRequest request)
    {
        if (!await ReferencesExist(request))
            return ValidationProblem(ModelState);

        var recipe = new Recipe
        {
            Title = request.Title.Trim(),
            Ingredients = request.Ingredients,
            Steps = request.Steps,
            CookingMinutes = request.CookingMinutes,
            Servings = request.Servings,
            AuthorId = request.AuthorId,
            CategoryId = request.CategoryId
        };
        db.Recipes.Add(recipe);
        await db.SaveChangesAsync();
        logger.LogInformation("Создан рецепт {RecipeId}", recipe.Id);
        return CreatedAtAction(nameof(GetById), new { id = recipe.Id }, new { recipe.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RecipeRequest request)
    {
        var recipe = await db.Recipes.FindAsync(id);
        if (recipe is null)
            return NotFound();
        if (!await ReferencesExist(request))
            return ValidationProblem(ModelState);

        recipe.Title = request.Title.Trim();
        recipe.Ingredients = request.Ingredients;
        recipe.Steps = request.Steps;
        recipe.CookingMinutes = request.CookingMinutes;
        recipe.Servings = request.Servings;
        recipe.AuthorId = request.AuthorId;
        recipe.CategoryId = request.CategoryId;

        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var recipe = await db.Recipes.FindAsync(id);
        if (recipe is null)
            return NotFound();

        db.Recipes.Remove(recipe);
        await db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<bool> ReferencesExist(RecipeRequest request)
    {
        if (!await db.Authors.AnyAsync(a => a.Id == request.AuthorId))
            ModelState.AddModelError(nameof(request.AuthorId), "Автор не найден.");
        if (!await db.Categories.AnyAsync(c => c.Id == request.CategoryId))
            ModelState.AddModelError(nameof(request.CategoryId), "Категория не найдена.");
        return ModelState.IsValid;
    }
}
