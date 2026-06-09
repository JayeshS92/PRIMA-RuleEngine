using PRIMA_RuleEngine.Contracts;
using PRIMA_RuleEngine.DTO;

namespace PRIMA_RuleEngine.Services;

public class RuleEngineService : IRuleEngineService
{
    private readonly IRuleBuilder _ruleBuilder;
    private readonly IRuleRepository _repository;
    private readonly IConditionEvaluator _conditionEvaluator;

    public RuleEngineService(
        IRuleBuilder ruleBuilder,
        IRuleRepository repository,
        IConditionEvaluator conditionEvaluator)
    {
        _ruleBuilder = ruleBuilder;
        _repository = repository;
        _conditionEvaluator = conditionEvaluator;
    }

    public RuleEvaluationResult Evaluate(RuleInput input)
    {
        var rules = _ruleBuilder.BuildRules(input.UseCaseCode);
        return EvaluateRules(rules, input);
    }

    public List<RuleModel> BuildRules(string useCaseCode)
    {
        return _ruleBuilder.BuildRules(useCaseCode);
    }

    private RuleEvaluationResult EvaluateRules(List<RuleModel> rules, RuleInput input)
    {
        var normalizedInputs = new Dictionary<string, string>(
            input.Inputs,
            StringComparer.OrdinalIgnoreCase);

        var result = new RuleEvaluationResult
        {
            UseCaseCode = input.UseCaseCode,
            Input = input.Inputs,
            Output = new Dictionary<string, string>()
        };

        foreach (var rule in rules)
        {
            if (!EvaluateSingleRule(rule, normalizedInputs))
                continue;

            result.IsMatched = true;
            result.MatchedRuleId = rule.RuleId;
            result.Output = _repository.GetRuleOutputsByRuleId(rule.RuleId);
            return result;
        }

        result.IsMatched = false;
        return result;
    }

    private bool EvaluateSingleRule(RuleModel rule, Dictionary<string, string> inputs)
    {
        foreach (var condition in rule.Conditions)
        {
            if (!_conditionEvaluator.EvaluateRule(condition, inputs))
                return false;
        }

        return true;
    }
}
