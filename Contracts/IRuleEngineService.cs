using PRIMA_RuleEngine.DTO;

namespace PRIMA_RuleEngine.Contracts;

public interface IRuleEngineService
{
    RuleEvaluationResult Evaluate(RuleInput input);
    List<RuleModel> BuildRules(string useCaseCode);
}
