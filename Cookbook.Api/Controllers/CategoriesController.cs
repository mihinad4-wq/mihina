using Cookbook.Api.Contracts;
using Cookbook.Api.Models;
using Cookbook.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(IUnitOfWork unit) : ControllerBase
{
    [HttpGet]
    public Task<List<CategoryDto>> GetAll() =>
        unit.Categories.GetAllAsync(x => new CategoryDto(x.Id, x.Name, x.Recipes.Count));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        var item = (await unit.Categories.GetAllAsync(
            x => new CategoryDto(x.Id, x.Name, x.Recipes.Count), x => x.Id == id)).SingleOrDefault();
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryDto>> Create(CategoryRequest request)
    {
        var name = request.Name.Trim();
        if (await unit.Categories.AnyAsync(c => c.Name == name))
            return Problem(statusCode: 409, title: "Категория с таким названием уже существует.");
        var item = new Category { Name = name };
        unit.Categories.Add(item);
        await unit.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id },
            new CategoryDto(item.Id, item.Name, 0));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, CategoryRequest request)
    {
        var item = await unit.Categories.GetByIdAsync(id);
        if (item is null)
            return NotFound();

        var name = request.Name.Trim();
        if (await unit.Categories.AnyAsync(c => c.Id != id && c.Name == name))
            return Problem(statusCode: 409, title: "Категория с таким названием уже существует.");
        item.Name = name;
        unit.Categories.Update(item);
        await unit.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await unit.Categories.GetByIdAsync(id);
        if (item is null)
            return NotFound();
        if (await unit.Recipes.AnyAsync(r => r.CategoryId == id))
            return Problem(statusCode: 409, title: "В категории есть рецепты.",
                detail: "Сначала измените категорию в связанных рецептах.");

        unit.Categories.Remove(item);
        await unit.SaveChangesAsync();
        return NoContent();
    }
}
