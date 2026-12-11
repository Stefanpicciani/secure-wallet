using System.Security.Cryptography;
using System.Text;

namespace SecureWallet.Api.Common;

/// <summary>
/// Proteção mínima para o agente (n8n, MCP, etc.): se Security:ApiKey estiver configurada,
/// todas as rotas /api exigem o header X-Api-Key. Sem chave configurada, não bloqueia nada
/// (útil em desenvolvimento local). Substituir por JWT quando o front tiver login.
/// </summary>
public class ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
{
    public const string HeaderName = "X-Api-Key";

    private readonly byte[]? _expected = string.IsNullOrWhiteSpace(configuration["Security:ApiKey"])
        ? null
        : Encoding.UTF8.GetBytes(configuration["Security:ApiKey"]!);

    public async Task InvokeAsync(HttpContext context)
    {
        if (_expected is null || !context.Request.Path.StartsWithSegments("/api"))
        {
            await next(context);
            return;
        }

        var provided = context.Request.Headers[HeaderName].ToString();
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(provided), _expected))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return;
        }

        await next(context);
    }
}
