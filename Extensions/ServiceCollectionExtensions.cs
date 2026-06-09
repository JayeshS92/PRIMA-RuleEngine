using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PRIMA_RuleEngine.Contracts;
using PRIMA_RuleEngine.DTO;
using PRIMA_RuleEngine.Models;
using PRIMA_RuleEngine.Repositories;
using PRIMA_RuleEngine.Services;
using PRIMA_RuleEngine.Validation;

namespace PRIMA_RuleEngine.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRuleEngine(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<ConnectionStrings>(configuration.GetSection("ConnectionStrings"));

        services.AddDbContext<PRIMARuleEngineDBContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("RuleEngineDb")));

        services.AddTransient<IRuleRepository, RuleRepository>();
        services.AddTransient<IRuleBuilder, RuleBuilder>();
        services.AddTransient<IConditionEvaluator, ConditionEvaluator>();
        services.AddTransient<IUseCaseContextBuilder, UseCaseContextBuilder>();
        services.AddTransient<IInputValidator, InputValidator>();
        services.AddTransient<IRuleEngineService, RuleEngineService>();

        return services;
    }
}
