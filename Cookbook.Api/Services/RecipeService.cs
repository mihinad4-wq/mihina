using Cookbook.Api.Contracts;
using Cookbook.Api.Mapping;
using Cookbook.Api.Models;
using Cookbook.Api.Repositories;

namespace Cookbook.Api.Services;

public class RecipeService(IUnitOfWork unit)
{
    public Task<List<RecipeSummaryDto>> GetAllAsync(int? categoryId, int? authorId) =>
        unit.Recipes.ToSummaryListAsync(r =>
            (categoryId == null || r.CategoryId == categoryId) &&
            (authorId == null || r.AuthorId == authorId));

    public async Task<RecipeDto> GetAsync(int id) =>
        (await unit.Recipes.ToDtoListAsync(x => x.Id == id)).SingleOrDefault() ?? throw Missing(id);

    public async Task<RecipeDto> CreateAsync(RecipeRequest request)
    {
        await CheckReferencesAsync(request);
        var entity = request.ToModel();
        unit.Recipes.Add(entity);
        await unit.SaveChangesAsync();
        return await GetAsync(entity.Id);
    }

    public async Task UpdateAsync(int id, RecipeRequest request)
    {
        var entity = await FindAsync(id);
        await CheckReferencesAsync(request);
        request.ApplyTo(entity);
        unit.Recipes.Update(entity);
        await unit.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await FindAsync(id);
        unit.Recipes.Remove(entity);
        await unit.SaveChangesAsync();
    }

    private async Task<Recipe> FindAsync(int id) =>
        await unit.Recipes.GetByIdAsync(id) ?? throw Missing(id);

    private static EntityNotFoundException Missing(int id) =>
        new($"Рецепт с ID {id} не найден.");

    private async Task CheckReferencesAsync(RecipeRequest request)
    {
        var errors = new Dictionary<string, string[]>();
        if (!await unit.Authors.AnyAsync(a => a.Id == request.AuthorId))
            errors[nameof(request.AuthorId)] = ["Автор не найден."];
        if (!await unit.Categories.AnyAsync(c => c.Id == request.CategoryId))
            errors[nameof(request.CategoryId)] = ["Категория не найдена."];
        if (errors.Count > 0)
            throw new InvalidRecipeException(errors);
    }
}
