using Microsoft.AspNetCore.Mvc;
using SecureWallet.Api.Extensions;
using SecureWallet.Application.Expenses;

namespace SecureWallet.Api.Controllers;

[ApiController]
[Route("api/expenses")]
public class ExpensesController(IExpenseService expenses) : ControllerBase
{
    /// <summary>Despesas de um ciclo ("yyyy-MM"). Sem ciclo, usa o vigente.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ExpenseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> List([FromQuery] string? cycle, [FromQuery] Guid? categoryId, CancellationToken ct)
        => this.ToActionResult(await expenses.ListByCycleAsync(cycle, categoryId, ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ExpenseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Get(Guid id, CancellationToken ct)
        => this.ToActionResult(await expenses.GetAsync(id, ct));

    /// <summary>Cria uma despesa. SourceMessageId repetido devolve 200 com a já existente.</summary>
    [HttpPost]
    [ProducesResponseType<ExpenseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExpenseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Create([FromBody] CreateExpenseRequest request, CancellationToken ct)
        => this.ToUpsertResult(await expenses.CreateAsync(request, ct), nameof(Get), e => new { id = e.Id });
}
