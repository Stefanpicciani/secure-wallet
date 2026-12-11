using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SecureWallet.Api.Common;
using SecureWallet.Api.Cycles;
using SecureWallet.Api.Infrastructure;
using SecureWallet.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<WalletDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Wallet")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.Configure<CycleOptions>(builder.Configuration.GetSection(CycleOptions.SectionName));
builder.Services.AddSingleton<ICycleCalculator, CycleCalculator>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ExpenseService>();

builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:3000"])
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Primeira versão: cria o schema direto. Trocar por migrations quando o provider final
    // (SQL Server ou PostgreSQL) estiver decidido, ver README.
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<WalletDbContext>().Database.EnsureCreated();
}

app.UseExceptionHandler();
app.UseCors();
app.UseMiddleware<ApiKeyMiddleware>();
app.MapControllers();

app.Run();

public partial class Program;
