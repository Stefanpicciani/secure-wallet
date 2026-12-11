using Microsoft.AspNetCore.Mvc;
using SecureWallet.Application.Common;

namespace SecureWallet.Api.Extensions;

/// <summary>Tradução de Result para HTTP. É a única coisa que os controllers fazem.</summary>
public static class ResultExtensions
{
    public static ActionResult ToActionResult<T>(this ControllerBase controller, Result<T> result) =>
        result.IsSuccess ? controller.Ok(result.Value) : controller.ToProblem(result.Error!);

    /// <summary>201 com Location quando criou, 200 quando o registo já existia.</summary>
    public static ActionResult ToUpsertResult<T>(
        this ControllerBase controller, Result<Upserted<T>> result, string getActionName, Func<T, object> routeValues)
    {
        if (!result.IsSuccess)
        {
            return controller.ToProblem(result.Error!);
        }

        var upserted = result.Value!;
        return upserted.Created
            ? controller.CreatedAtAction(getActionName, routeValues(upserted.Value), upserted.Value)
            : controller.Ok(upserted.Value);
    }

    public static ActionResult ToProblem(this ControllerBase controller, Error error)
    {
        var status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        var problem = new ProblemDetails { Status = status, Title = error.Code, Detail = error.Message };
        return new ObjectResult(problem) { StatusCode = status };
    }
}
