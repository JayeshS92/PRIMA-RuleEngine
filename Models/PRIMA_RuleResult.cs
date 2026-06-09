namespace PRIMA_RuleEngine.Models
{
    public partial class PRIMA_RuleResult
    {
        public int RR_RuleResultId { get; set; }
        public int? RM_RuleId { get; set; }
        public int? UCO_Id { get; set; }
        public string? RR_ResultValue { get; set; }

        public virtual PRIMA_Rule_Master? RM_Rule { get; set; }
        public virtual PRIMA_UseCase_Output? UCO_Output { get; set; }
    }
}
