using PRIMA_RuleEngine.DTO;
using PRIMA_RuleEngine.Models;

namespace PRIMA_RuleEngine.Contracts;

public interface IRuleRepository
{
    PRIMA_UseCase_Master? GetUseCaseByCode(string useCaseCode);
    List<PRIMA_Rule_Master> GetActiveRulesByUseCaseId(int useCaseId);
    List<PRIMA_RuleCondition> GetActiveConditions();
    Dictionary<int, PRIMA_Field_Master> GetFieldsById();
    Dictionary<string, string> GetRuleOutputsByRuleId(int ruleId);
    List<RuleOutputDto> GetAllRuleOutputs();
    List<PRIMA_UseCase_Input> GetUseCaseInputs(int useCaseId);
}
