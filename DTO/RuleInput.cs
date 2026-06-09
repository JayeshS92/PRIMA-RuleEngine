namespace PRIMA_RuleEngine.DTO;

public class RuleInput
{
    public string UseCaseCode { get; set; } = string.Empty;
    public Dictionary<string, string> Inputs { get; set; } = new();
}
