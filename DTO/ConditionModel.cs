namespace PRIMA_RuleEngine.DTO;

public class ConditionModel
{
    public string FieldName { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty;
    public List<string> ExpectedValues { get; set; } = new();
}
