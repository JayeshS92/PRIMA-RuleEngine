using PRIMA_RuleEngine.Contracts;
using PRIMA_RuleEngine.DTO;

namespace PRIMA_RuleEngine.Services;

public class ConditionEvaluator : IConditionEvaluator
{
    public bool EvaluateRule(ConditionModel condition, Dictionary<string, string> inputs)
    {
        if (!inputs.TryGetValue(condition.FieldName ?? string.Empty, out var inputValue))
            return false;

        return Evaluate(inputValue, condition.Operator, condition.ExpectedValues);
    }

    public bool Evaluate(string input, string operatorType, List<string> expectedValues)
    {
        switch (operatorType.ToUpper())
        {
            case "CONTAINS":
                return expectedValues.Any(v =>
                    input.Contains(v, StringComparison.OrdinalIgnoreCase));

            case "=":
                return expectedValues.Any(v =>
                    string.Equals(input, v, StringComparison.OrdinalIgnoreCase));

            case ">=":
                return decimal.TryParse(input, out var greaterThanOrEqualInput) &&
                       expectedValues.Any(v =>
                           decimal.TryParse(v, out var greaterThanOrEqualValue) &&
                           greaterThanOrEqualInput >= greaterThanOrEqualValue);

            case "<=":
                return decimal.TryParse(input, out var lessThanOrEqualInput) &&
                       expectedValues.Any(v =>
                           decimal.TryParse(v, out var lessThanOrEqualValue) &&
                           lessThanOrEqualInput <= lessThanOrEqualValue);

            case ">":
                return decimal.TryParse(input, out var greaterThanInput) &&
                       expectedValues.Any(v =>
                           decimal.TryParse(v, out var greaterThanValue) &&
                           greaterThanInput > greaterThanValue);

            case "<":
                return decimal.TryParse(input, out var lessThanInput) &&
                       expectedValues.Any(v =>
                           decimal.TryParse(v, out var lessThanValue) &&
                           lessThanInput < lessThanValue);

            default:
                return false;
        }
    }
}
