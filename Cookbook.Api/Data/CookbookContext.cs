using Cookbook.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Data;

public class CookbookContext(DbContextOptions<CookbookContext> options) : DbContext(options)
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Recipe> Recipes => Set<Recipe>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Category>().HasIndex(c => c.Name).IsUnique();

        var recipe = model.Entity<Recipe>();
        recipe.HasOne(r => r.Author)
            .WithMany(a => a.Recipes)
            .HasForeignKey(r => r.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        recipe.HasOne(r => r.Category)
            .WithMany(c => c.Recipes)
            .HasForeignKey(r => r.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        recipe.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Recipes_Servings", "Servings > 0");
            t.HasCheckConstraint("CK_Recipes_CookingMinutes", "CookingMinutes > 0");
        });

        SampleData.Configure(model);
    }
}
