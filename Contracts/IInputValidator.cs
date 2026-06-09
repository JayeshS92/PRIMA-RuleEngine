using PRIMA_RuleEngine.DTO;

namespace PRIMA_RuleEngine.Contracts;

public interface IInputValidator
{
    List<string> Validate(Dictionary<string, string> inputs, UseCaseContext context);
}
