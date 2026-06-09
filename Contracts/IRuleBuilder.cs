using PRIMA_RuleEngine.DTO;

namespace PRIMA_RuleEngine.Contracts;

public interface IRuleBuilder
{
    List<RuleModel> BuildRules(string useCaseCode);
    List<RuleModel> BuildRulesForUseCase(int useCaseId, bool includeOutput);
}
