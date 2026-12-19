using Cookbook.Api.Data;
using Cookbook.Api.Models;

namespace Cookbook.Api.Repositories;

public class UnitOfWork(CookbookContext context, IRepository<Author> authors,
    IRepository<Category> categories, IRepository<Recipe> recipes) : IUnitOfWork
{
    public IRepository<Author> Authors { get; } = authors;
    public IRepository<Category> Categories { get; } = categories;
    public IRepository<Recipe> Recipes { get; } = recipes;

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}
