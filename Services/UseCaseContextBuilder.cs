using PRIMA_RuleEngine.Contracts;
using PRIMA_RuleEngine.DTO;
using PRIMA_RuleEngine.Models;

namespace PRIMA_RuleEngine.Services;

public class UseCaseContextBuilder : IUseCaseContextBuilder
{
    private readonly IRuleRepository _repository;
    private readonly IRuleBuilder _ruleBuilder;

    public UseCaseContextBuilder(IRuleRepository repository, IRuleBuilder ruleBuilder)
    {
        _repository = repository;
        _ruleBuilder = ruleBuilder;
    }

    public UseCaseContext? Build(string useCaseCode)
    {
        var useCase = _repository.GetUseCaseByCode(useCaseCode);
        if (useCase == null)
            return null;

        var fields = _repository.GetFieldsById();
        var inputMappings = _repository.GetUseCaseInputs(useCase.UCM_UseCaseId);

        var inputFields = inputMappings.ToDictionary(
            x => fields[x.FM_FieldId ?? 0].FM_FieldName ?? string.Empty,
            x => new FieldConfig
            {
                FieldName = fields[x.FM_FieldId ?? 0].FM_FieldName ?? string.Empty,
                DataType = fields[x.FM_FieldId ?? 0].FM_DataType ?? string.Empty
            },
            StringComparer.OrdinalIgnoreCase);

        var rules = _ruleBuilder.BuildRulesForUseCase(useCase.UCM_UseCaseId, includeOutput: true);

        return new UseCaseContext
        {
            UseCaseId = useCase.UCM_UseCaseId,
            InputFields = inputFields,
            Rules = rules
        };
    }
}
