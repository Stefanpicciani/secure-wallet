using Microsoft.AspNetCore.Mvc;
using SecureWallet.Api.Contracts;
using SecureWallet.Api.Cycles;
using SecureWallet.Api.Services;

namespace SecureWallet.Api.Controllers;

[ApiController]
[Route("api/cycles")]
public class CyclesController(ICycleCalculator cycles, ExpenseService expenses) : ControllerBase
{
    /// <summary>Ciclo vigente, ex: a 11/dez devolve 2026-12 (28/nov a 27/dez).</summary>
    [HttpGet("current")]
    public ActionResult<CycleResponse> GetCurrent()
    {
        var current = cycles.Current();
        return Ok(CycleResponse.From(current, current));
    }

    /// <summary>Ciclo a que uma data pertence, ex: 2026-06-28 devolve 2026-07.</summary>
    [HttpGet("for-date/{date}")]
    public ActionResult<CycleResponse> ForDate(DateOnly date)
        => Ok(CycleResponse.From(cycles.ForDate(date), cycles.Current()));

    /// <summary>Datas de início e fim de um ciclo, ex: 2026-07.</summary>
    [HttpGet("{key:regex(^\\d{{4}}-\\d{{2}}$)}")]
    public ActionResult<CycleResponse> Get(string key)
    {
        if (!cycles.TryParseKey(key, out var cycle))
        {
            return ValidationProblem(detail: "Formato esperado yyyy-MM, ex: 2026-07.");
        }

        return Ok(CycleResponse.From(cycle, cycles.Current()));
    }

    /// <summary>Totais do ciclo, geral e por categoria.</summary>
    [HttpGet("{key:regex(^\\d{{4}}-\\d{{2}}$)}/summary")]
    public async Task<ActionResult<CycleSummaryResponse>> Summary(string key, CancellationToken ct)
    {
        if (!cycles.TryParseKey(key, out var cycle))
        {
            return ValidationProblem(detail: "Formato esperado yyyy-MM, ex: 2026-07.");
        }

        return Ok(await expenses.SummarizeAsync(cycle, ct));
    }
}
