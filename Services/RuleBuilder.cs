using PRIMA_RuleEngine.Contracts;
using PRIMA_RuleEngine.DTO;
using PRIMA_RuleEngine.Models;

namespace PRIMA_RuleEngine.Services;

public class RuleBuilder : IRuleBuilder
{
    private readonly IRuleRepository _repository;

    public RuleBuilder(IRuleRepository repository)
    {
        _repository = repository;
    }

    public List<RuleModel> BuildRules(string useCaseCode)
    {
        var useCase = _repository.GetUseCaseByCode(useCaseCode);
        if (useCase == null)
            return new List<RuleModel>();

        return BuildRulesForUseCase(useCase.UCM_UseCaseId, includeOutput: false);
    }

    public List<RuleModel> BuildRulesForUseCase(int useCaseId, bool includeOutput)
    {
        var rules = _repository.GetActiveRulesByUseCaseId(useCaseId);
        var conditions = _repository.GetActiveConditions();
        var fields = _repository.GetFieldsById();
        var allOutputs = includeOutput ? _repository.GetAllRuleOutputs() : null;

        var ruleList = new List<RuleModel>();

        foreach (var rule in rules)
        {
            var ruleConditions = MapConditions(rule, conditions, fields);
            var output = includeOutput
                ? MapOutputs(rule.RM_RuleId, allOutputs!)
                : new Dictionary<string, string>();

            ruleList.Add(new RuleModel
            {
                RuleId = rule.RM_RuleId,
                Priority = rule.RM_Priority ?? 0,
                Conditions = ruleConditions,
                Output = output
            });
        }

        return ruleList;
    }

    private static List<ConditionModel> MapConditions(
        PRIMA_Rule_Master rule,
        List<PRIMA_RuleCondition> conditions,
        Dictionary<int, PRIMA_Field_Master> fields)
    {
        return conditions
            .Where(c => c.RM_RuleId == rule.RM_RuleId)
            .Select(c => new ConditionModel
            {
                FieldName = fields[c.FM_FieldId ?? 0].FM_FieldName ?? string.Empty,
                Operator = c.RC_Operator ?? string.Empty,
                ExpectedValues = new List<string> { c.RC_RuleConditionValue ?? string.Empty }
            })
            .ToList();
    }

    private static Dictionary<string, string> MapOutputs(int ruleId, List<RuleOutputDto> outputs)
    {
        return outputs
            .Where(r => r.RuleId == ruleId)
            .ToDictionary(x => x.ResultKey, x => x.ResultValue);
    }
}
