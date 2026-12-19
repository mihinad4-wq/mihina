using Cookbook.Api.Contracts;
using Cookbook.Api.Models;
using Cookbook.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.Api.Controllers;

[ApiController]
[Route("api/authors")]
public class AuthorsController(IUnitOfWork unit) : ControllerBase
{
    [HttpGet]
    public Task<List<AuthorDto>> GetAll() =>
        unit.Authors.GetAllAsync(x => new AuthorDto(x.Id, x.Name, x.Recipes.Count));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetById(int id)
    {
        var item = (await unit.Authors.GetAllAsync(
            x => new AuthorDto(x.Id, x.Name, x.Recipes.Count), x => x.Id == id)).SingleOrDefault();
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AuthorDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<AuthorDto>> Create(AuthorRequest request)
    {
        var item = new Author { Name = request.Name.Trim() };
        unit.Authors.Add(item);
        await unit.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id },
            new AuthorDto(item.Id, item.Name, 0));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, AuthorRequest request)
    {
        var item = await unit.Authors.GetByIdAsync(id);
        if (item is null)
            return NotFound();

        item.Name = request.Name.Trim();
        unit.Authors.Update(item);
        await unit.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await unit.Authors.GetByIdAsync(id);
        if (item is null)
            return NotFound();
        if (await unit.Recipes.AnyAsync(r => r.AuthorId == id))
            return Problem(statusCode: 409, title: "У автора есть рецепты.",
                detail: "Сначала измените автора в связанных рецептах.");

        unit.Authors.Remove(item);
        await unit.SaveChangesAsync();
        return NoContent();
    }
}
