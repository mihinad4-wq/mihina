using Cookbook.Api.Models;

namespace Cookbook.Api.Repositories;

public interface IUnitOfWork
{
    IRepository<Author> Authors { get; }
    IRepository<Category> Categories { get; }
    IRepository<Recipe> Recipes { get; }
    Task SaveChangesAsync();
}
