using Cookbook.Api.Contracts;
using Cookbook.Api.Mapping;
using Cookbook.Api.Models;
using Cookbook.Api.Repositories;

namespace Cookbook.Api.Services;

public class CategoryService(IUnitOfWork unit)
{
    public Task<List<CategoryDto>> GetAllAsync() =>
        unit.Categories.ToDtoListAsync();

    public async Task<CategoryDto> GetAsync(int id) =>
        (await unit.Categories.ToDtoListAsync(x => x.Id == id)).SingleOrDefault() ?? throw Missing(id);

    public async Task<CategoryDto> CreateAsync(CategoryRequest request)
    {
        await CheckNameAsync(request.Name.Trim(), null);
        var entity = request.ToModel();
        unit.Categories.Add(entity);
        await unit.SaveChangesAsync();
        return await GetAsync(entity.Id);
    }

    public async Task UpdateAsync(int id, CategoryRequest request)
    {
        var entity = await FindAsync(id);
        await CheckNameAsync(request.Name.Trim(), id);
        request.ApplyTo(entity);
        unit.Categories.Update(entity);
        await unit.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await FindAsync(id);
        if (await unit.Recipes.AnyAsync(r => r.CategoryId == id))
            throw new ConflictException("В категории есть рецепты. Сначала измените их категорию.");

        unit.Categories.Remove(entity);
        await unit.SaveChangesAsync();
    }

    private async Task<Category> FindAsync(int id) =>
        await unit.Categories.GetByIdAsync(id) ?? throw Missing(id);

    private static EntityNotFoundException Missing(int id) =>
        new($"Категория с ID {id} не найдена.");

    private async Task CheckNameAsync(string name, int? exceptId)
    {
        if (await unit.Categories.AnyAsync(c => c.Name == name && c.Id != exceptId))
            throw new ConflictException("Категория с таким названием уже существует.");
    }
}
