using PRIMA_RuleEngine.DTO;

namespace PRIMA_RuleEngine.Contracts;

public interface IConditionEvaluator
{
    bool Evaluate(string input, string operatorType, List<string> expectedValues);
    bool EvaluateRule(ConditionModel condition, Dictionary<string, string> inputs);
}
