using Cookbook.Api.Contracts;
using Cookbook.Api.Mapping;
using Cookbook.Api.Models;
using Cookbook.Api.Repositories;

namespace Cookbook.Api.Services;

public class AuthorService(IUnitOfWork unit)
{
    public Task<List<AuthorDto>> GetAllAsync() =>
        unit.Authors.ToDtoListAsync();

    public async Task<AuthorDto> GetAsync(int id) =>
        (await unit.Authors.ToDtoListAsync(x => x.Id == id)).SingleOrDefault() ?? throw Missing(id);

    public async Task<AuthorDto> CreateAsync(AuthorRequest request)
    {
        var entity = request.ToModel();
        unit.Authors.Add(entity);
        await unit.SaveChangesAsync();
        return await GetAsync(entity.Id);
    }

    public async Task UpdateAsync(int id, AuthorRequest request)
    {
        var entity = await FindAsync(id);
        request.ApplyTo(entity);
        unit.Authors.Update(entity);
        await unit.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await FindAsync(id);
        if (await unit.Recipes.AnyAsync(r => r.AuthorId == id))
            throw new ConflictException("У автора есть рецепты. Сначала назначьте им другого автора.");

        unit.Authors.Remove(entity);
        await unit.SaveChangesAsync();
    }

    private async Task<Author> FindAsync(int id) =>
        await unit.Authors.GetByIdAsync(id) ?? throw Missing(id);

    private static EntityNotFoundException Missing(int id) =>
        new($"Автор с ID {id} не найден.");
}
