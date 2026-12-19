using Cookbook.Api.Contracts;
using Cookbook.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.Api.Controllers;

[ApiController]
[Route("api/categories")]
[ProducesResponseType(typeof(ProblemDetails), 500)]
public class CategoriesController(CategoryService service) : ControllerBase
{
    [HttpGet]
    public Task<List<CategoryDto>> GetAll() =>
        service.GetAllAsync();

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public Task<CategoryDto> GetById(int id) => service.GetAsync(id);

    [HttpPost]
    [ProducesResponseType(typeof(CategoryDto), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<ActionResult<CategoryDto>> Create(CategoryRequest request)
    {
        var created = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IActionResult> Update(int id, CategoryRequest request)
    {
        await service.UpdateAsync(id, request);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
