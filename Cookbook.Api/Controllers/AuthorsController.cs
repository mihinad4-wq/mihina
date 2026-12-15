using Cookbook.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController(CookbookContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var items = await db.Authors.OrderBy(x => x.Id)
            .Select(x => new { x.Id, x.Name, RecipeCount = x.Recipes.Count })
            .ToListAsync();

        return Ok(items);
    }
}
