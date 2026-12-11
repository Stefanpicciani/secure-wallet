using Microsoft.AspNetCore.Mvc;
using SecureWallet.Api.Contracts;
using SecureWallet.Api.Services;

namespace SecureWallet.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(CategoryService categories) : ControllerBase
{
    /// <summary>Lista categorias. "search" ignora acentos e maiúsculas.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> List([FromQuery] string? search, CancellationToken ct)
        => Ok(await categories.ListAsync(search, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CategoryResponse>> Get(Guid id, CancellationToken ct)
    {
        var category = await categories.GetAsync(id, ct);
        return category is null ? NotFound() : Ok(category);
    }

    /// <summary>
    /// Cria uma categoria. Se já existir uma com o mesmo nome (sem acentos/maiúsculas),
    /// devolve 200 com a existente em vez de 201.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<CategoryResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<CategoryResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CategoryResponse>> Create([FromBody] CreateCategoryRequest request, CancellationToken ct)
    {
        var (category, created) = await categories.GetOrCreateAsync(request, ct);
        return created
            ? CreatedAtAction(nameof(Get), new { id = category.Id }, category)
            : Ok(category);
    }
}
