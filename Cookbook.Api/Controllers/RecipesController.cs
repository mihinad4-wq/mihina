using Cookbook.Api.Contracts;
using Cookbook.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.Api.Controllers;

[ApiController]
[Route("api/recipes")]
[ProducesResponseType(typeof(ProblemDetails), 500)]
public class RecipesController(RecipeService service) : ControllerBase
{
    [HttpGet]
    public Task<List<RecipeSummaryDto>> GetAll([FromQuery] int? categoryId, [FromQuery] int? authorId) =>
        service.GetAllAsync(categoryId, authorId);

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public Task<RecipeDto> GetById(int id) => service.GetAsync(id);

    [HttpPost]
    [ProducesResponseType(typeof(RecipeDto), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<ActionResult<RecipeDto>> Create(RecipeRequest request)
    {
        var created = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> Update(int id, RecipeRequest request)
    {
        await service.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
