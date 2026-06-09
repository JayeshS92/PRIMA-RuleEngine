namespace PRIMA_RuleEngine.DTO;

public class UseCaseContext
{
    public int UseCaseId { get; set; }
    public Dictionary<string, FieldConfig> InputFields { get; set; } = new();
    public List<RuleModel> Rules { get; set; } = new();
}
