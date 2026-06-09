namespace PRIMA_RuleEngine.DTO;

public class RuleModel
{
    public int RuleId { get; set; }
    public int Priority { get; set; }
    public Dictionary<string, string> Output { get; set; } = new();
    public List<ConditionModel> Conditions { get; set; } = new();
}
