using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SecureWallet.Application.Categories;
using SecureWallet.Application.Cycles;
using SecureWallet.Application.Expenses;

namespace SecureWallet.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<CycleOptions>(configuration.GetSection(CycleOptions.SectionName));
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<ICycleService, CycleService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        return services;
    }
}
