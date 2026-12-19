using Cookbook.Api.Contracts;
using Cookbook.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Cookbook.Api.Controllers;

[ApiController]
[Route("api/authors")]
[ProducesResponseType(typeof(ProblemDetails), 500)]
public class AuthorsController(AuthorService service) : ControllerBase
{
    [HttpGet]
    public Task<List<AuthorDto>> GetAll() =>
        service.GetAllAsync();

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public Task<AuthorDto> GetById(int id) => service.GetAsync(id);

    [HttpPost]
    [ProducesResponseType(typeof(AuthorDto), 201)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public async Task<ActionResult<AuthorDto>> Create(AuthorRequest request)
    {
        var created = await service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IActionResult> Update(int id, AuthorRequest request)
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
