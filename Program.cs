using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PRIMA_RuleEngine.Contracts;
using PRIMA_RuleEngine.DTO;
using PRIMA_RuleEngine.Extensions;

namespace PRIMA_RuleEngine;

public class Program
{
    static void Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();
        services.AddRuleEngine(configuration);

        var serviceProvider = services.BuildServiceProvider();
        var ruleEngine = serviceProvider.GetRequiredService<IRuleEngineService>();

        var input = new RuleInput
        {
            UseCaseCode = "UC1",
            Inputs = new Dictionary<string, string>
            {
                { "Experience", "6" },
                { "Skill", ".NET" }
            }
        };

        var result = ruleEngine.Evaluate(input);
        PrintResult(result);

        if (Environment.UserInteractive && !Console.IsInputRedirected)
        {
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }

    private static void PrintResult(RuleEvaluationResult result)
    {
        Console.WriteLine($"Use case : {result.UseCaseCode}");
        Console.WriteLine($"Matched  : {result.IsMatched}");

        if (!result.IsMatched)
        {
            Console.WriteLine("No rule matched the given input.");
            return;
        }

        Console.WriteLine($"Rule ID  : {result.MatchedRuleId}");

        if (result.Output.Count == 0)
        {
            Console.WriteLine("Rule matched but no output rows found in PRIMA_RuleResult.");
            return;
        }

        foreach (var item in result.Output)
            Console.WriteLine($"{item.Key} : {item.Value}");
    }
}
