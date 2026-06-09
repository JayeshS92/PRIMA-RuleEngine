using System;

namespace PRIMA_RuleEngine.Models
{
    public partial class PRIMA_RuleCondition
    {
        public int RC_RuleConditionId { get; set; }
        public int? UCM_UseCaseId { get; set; }
        public int? RM_RuleId { get; set; }
        public int? FM_FieldId { get; set; }
        public string? RC_Operator { get; set; }
        public string? RC_RuleConditionValue { get; set; }
        public DateTime? RC_CreatedOn { get; set; }
        public bool? RC_IsActive { get; set; }

        public virtual PRIMA_Field_Master? FM_Field { get; set; }
        public virtual PRIMA_Rule_Master? RM_Rule { get; set; }
        public virtual PRIMA_UseCase_Master? UCM_UseCase { get; set; }
    }
}
