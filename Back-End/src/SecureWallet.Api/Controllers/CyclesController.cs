using Microsoft.AspNetCore.Mvc;
using SecureWallet.Api.Extensions;
using SecureWallet.Application.Cycles;
using SecureWallet.Application.Expenses;

namespace SecureWallet.Api.Controllers;

[ApiController]
[Route("api/cycles")]
public class CyclesController(ICycleService cycles, IExpenseService expenses) : ControllerBase
{
    /// <summary>Ciclo vigente, ex: a 11/dez devolve 2026-12 (28/nov a 27/dez).</summary>
    [HttpGet("current")]
    public ActionResult<CycleDto> GetCurrent() => Ok(cycles.GetCurrent());

    /// <summary>Ciclo a que uma data pertence, ex: 2026-06-28 devolve 2026-07.</summary>
    [HttpGet("for-date/{date}")]
    public ActionResult<CycleDto> ForDate(DateOnly date) => Ok(cycles.GetForDate(date));

    /// <summary>Início e fim de um ciclo, ex: 2026-07.</summary>
    [HttpGet("{key}")]
    [ProducesResponseType<CycleDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult Get(string key) => this.ToActionResult(cycles.GetByKey(key));

    /// <summary>Totais do ciclo, geral e por categoria.</summary>
    [HttpGet("{key}/summary")]
    [ProducesResponseType<CycleSummaryDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Summary(string key, CancellationToken ct)
        => this.ToActionResult(await expenses.SummarizeAsync(key, ct));
}
