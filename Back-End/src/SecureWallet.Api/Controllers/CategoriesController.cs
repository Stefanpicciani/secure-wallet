using Microsoft.AspNetCore.Mvc;
using SecureWallet.Api.Extensions;
using SecureWallet.Application.Categories;

namespace SecureWallet.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategoryService categories) : ControllerBase
{
    /// <summary>Lista categorias. "search" ignora acentos e maiúsculas.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> List([FromQuery] string? search, CancellationToken ct)
        => Ok(await categories.ListAsync(search, ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Get(Guid id, CancellationToken ct)
        => this.ToActionResult(await categories.GetAsync(id, ct));

    /// <summary>Cria uma categoria, ou devolve 200 com a existente se o nome já existir.</summary>
    [HttpPost]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Create([FromBody] CreateCategoryRequest request, CancellationToken ct)
        => this.ToUpsertResult(await categories.GetOrCreateAsync(request, ct), nameof(Get), c => new { id = c.Id });
}
