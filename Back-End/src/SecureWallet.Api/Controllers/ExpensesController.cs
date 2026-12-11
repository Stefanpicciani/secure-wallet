using Microsoft.AspNetCore.Mvc;
using SecureWallet.Api.Contracts;
using SecureWallet.Api.Cycles;
using SecureWallet.Api.Services;

namespace SecureWallet.Api.Controllers;

[ApiController]
[Route("api/expenses")]
public class ExpensesController(ExpenseService expenses, ICycleCalculator cycles) : ControllerBase
{
    /// <summary>Lista despesas de um ciclo ("yyyy-MM"). Sem ciclo, usa o vigente.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ExpenseResponse>>> List(
        [FromQuery] string? cycle, [FromQuery] Guid? categoryId, CancellationToken ct)
    {
        BudgetCycle target;
        if (string.IsNullOrWhiteSpace(cycle))
        {
            target = cycles.Current();
        }
        else if (!cycles.TryParseKey(cycle, out target))
        {
            return ValidationProblem(detail: "O parâmetro cycle tem de estar no formato yyyy-MM, ex: 2026-07.");
        }

        return Ok(await expenses.ListByCycleAsync(target, categoryId, ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExpenseResponse>> Get(Guid id, CancellationToken ct)
    {
        var expense = await expenses.GetAsync(id, ct);
        return expense is null ? NotFound() : Ok(expense);
    }

    /// <summary>
    /// Cria uma despesa. O ciclo é calculado a partir de SpentAt.
    /// Com SourceMessageId repetido devolve 200 com a despesa já existente (idempotente).
    /// </summary>
    [HttpPost]
    [ProducesResponseType<ExpenseResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ExpenseResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ExpenseResponse>> Create([FromBody] CreateExpenseRequest request, CancellationToken ct)
    {
        var result = await expenses.CreateAsync(request, ct);

        return result.Status switch
        {
            CreateExpenseStatus.Created => CreatedAtAction(nameof(Get), new { id = result.Expense!.Id }, result.Expense),
            CreateExpenseStatus.AlreadyExists => Ok(result.Expense),
            CreateExpenseStatus.CategoryNotFound => Problem(
                statusCode: StatusCodes.Status422UnprocessableEntity,
                title: "Categoria não encontrada",
                detail: $"Não existe categoria com id {request.CategoryId}. Use GET /api/categories ou crie uma com POST /api/categories."),
            _ => throw new InvalidOperationException($"Estado inesperado: {result.Status}")
        };
    }
}
