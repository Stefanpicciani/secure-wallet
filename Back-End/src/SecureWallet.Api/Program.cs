using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SecureWallet.Api.Middleware;
using SecureWallet.Application;
using SecureWallet.Infrastructure;
using SecureWallet.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services
    .AddApplication(builder.Configuration)
    .AddInfrastructure(builder.Configuration);

builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:3000"])
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Em desenvolvimento aplica as migrations pendentes no arranque.
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<WalletDbContext>().Database.MigrateAsync();
}

app.UseExceptionHandler();
app.UseCors();
app.UseMiddleware<ApiKeyMiddleware>();
app.MapControllers();

await app.RunAsync();

public partial class Program;
