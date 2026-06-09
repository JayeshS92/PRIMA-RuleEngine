namespace PRIMA_RuleEngine.DTO;

public class RuleEvaluationResult
{
    public string UseCaseCode { get; set; } = string.Empty;
    public Dictionary<string, string> Input { get; set; } = new();
    public bool IsMatched { get; set; }
    public int? MatchedRuleId { get; set; }
    public Dictionary<string, string> Output { get; set; } = new();
}
