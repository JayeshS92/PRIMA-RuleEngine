using PRIMA_RuleEngine.Contracts;
using PRIMA_RuleEngine.DTO;
using PRIMA_RuleEngine.Models;

namespace PRIMA_RuleEngine.Repositories;

public class RuleRepository : IRuleRepository
{
    private readonly PRIMARuleEngineDBContext _context;

    public RuleRepository(PRIMARuleEngineDBContext context)
    {
        _context = context;
    }

    public PRIMA_UseCase_Master? GetUseCaseByCode(string useCaseCode)
    {
        return _context.PRIMA_UseCase_Masters
            .FirstOrDefault(x => x.UCM_UseCaseCode == useCaseCode);
    }

    public List<PRIMA_Rule_Master> GetActiveRulesByUseCaseId(int useCaseId)
    {
        return _context.PRIMA_Rule_Masters
            .Where(r => r.UCM_UseCaseId == useCaseId && r.RM_IsActive == true)
            .OrderBy(r => r.RM_Priority)
            .ToList();
    }

    public List<PRIMA_RuleCondition> GetActiveConditions()
    {
        return _context.PRIMA_RuleConditions
            .Where(c => c.RC_IsActive == true)
            .ToList();
    }

    public Dictionary<int, PRIMA_Field_Master> GetFieldsById()
    {
        return _context.PRIMA_Field_Masters
            .ToDictionary(f => f.FM_FieldId);
    }

    public Dictionary<string, string> GetRuleOutputsByRuleId(int ruleId)
    {
        return (from result in _context.PRIMA_RuleResults
                join output in _context.PRIMA_UseCase_Outputs on result.UCO_Id equals output.UCO_Id
                where result.RM_RuleId == ruleId
                select new { output.UCO_ResultKey, result.RR_ResultValue })
            .ToDictionary(
                x => x.UCO_ResultKey ?? string.Empty,
                x => x.RR_ResultValue ?? string.Empty);
    }

    public List<RuleOutputDto> GetAllRuleOutputs()
    {
        return (from result in _context.PRIMA_RuleResults
                join output in _context.PRIMA_UseCase_Outputs on result.UCO_Id equals output.UCO_Id
                select new RuleOutputDto
                {
                    RuleId = result.RM_RuleId ?? 0,
                    ResultKey = output.UCO_ResultKey ?? string.Empty,
                    ResultValue = result.RR_ResultValue ?? string.Empty
                }).ToList();
    }

    public List<PRIMA_UseCase_Input> GetUseCaseInputs(int useCaseId)
    {
        return _context.PRIMA_UseCase_Inputs
            .Where(x => x.UCM_UseCaseId == useCaseId)
            .ToList();
    }
}
