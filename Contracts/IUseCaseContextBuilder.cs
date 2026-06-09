using PRIMA_RuleEngine.DTO;

namespace PRIMA_RuleEngine.Contracts;

public interface IUseCaseContextBuilder
{
    UseCaseContext? Build(string useCaseCode);
}
