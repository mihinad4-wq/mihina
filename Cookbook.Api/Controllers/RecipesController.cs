using Cookbook.Api.Contracts;
using Cookbook.Api.Models;
using Cookbook.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.Api.Controllers;

[ApiController]
[Route("api/recipes")]
public class RecipesController(IUnitOfWork unit, ILogger<RecipesController> logger) : ControllerBase
{
    [HttpGet]
    public Task<List<RecipeSummaryDto>> GetAll([FromQuery] int? categoryId, [FromQuery] int? authorId) =>
        unit.Recipes.GetAllAsync(r => new RecipeSummaryDto(r.Id, r.Title, r.CookingMinutes,
            r.Servings, r.AuthorId, r.Author.Name, r.CategoryId, r.Category.Name),
            r => (categoryId == null || r.CategoryId == categoryId) &&
                 (authorId == null || r.AuthorId == authorId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RecipeDto>> GetById(int id)
    {
        var recipe = await ReadRecipe(id);
        return recipe is null ? NotFound() : Ok(recipe);
    }

    private async Task<RecipeDto?> ReadRecipe(int id) =>
        (await unit.Recipes.GetAllAsync(r => new RecipeDto(r.Id, r.Title, r.CookingMinutes,
            r.Servings, r.AuthorId, r.Author.Name, r.CategoryId, r.Category.Name,
            r.Ingredients, r.Steps), r => r.Id == id)).SingleOrDefault();

    [HttpPost]
    [ProducesResponseType(typeof(RecipeDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<RecipeDto>> Create(RecipeRequest request)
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
        unit.Recipes.Add(recipe);
        await unit.SaveChangesAsync();
        logger.LogInformation("Создан рецепт {RecipeId}", recipe.Id);
        return CreatedAtAction(nameof(GetById), new { id = recipe.Id }, await ReadRecipe(recipe.Id));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, RecipeRequest request)
    {
        var recipe = await unit.Recipes.GetByIdAsync(id);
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

        unit.Recipes.Update(recipe);
        await unit.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var recipe = await unit.Recipes.GetByIdAsync(id);
        if (recipe is null)
            return NotFound();

        unit.Recipes.Remove(recipe);
        await unit.SaveChangesAsync();
        return NoContent();
    }

    private async Task<bool> ReferencesExist(RecipeRequest request)
    {
        if (!await unit.Authors.AnyAsync(a => a.Id == request.AuthorId))
            ModelState.AddModelError(nameof(request.AuthorId), "Автор не найден.");
        if (!await unit.Categories.AnyAsync(c => c.Id == request.CategoryId))
            ModelState.AddModelError(nameof(request.CategoryId), "Категория не найдена.");
        return ModelState.IsValid;
    }
}
