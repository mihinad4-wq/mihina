using Cookbook.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(CookbookContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await db.Categories.OrderBy(x => x.Id)
            .Select(x => new { x.Id, x.Name, RecipeCount = x.Recipes.Count })
            .ToListAsync();

        return Ok(items);
    }
}
