using System;
using System.Collections.Generic;

namespace PRIMA_RuleEngine.Models
{
    public partial class PRIMA_Rule_Master
    {
        public PRIMA_Rule_Master()
        {
            PRIMA_RuleConditions = new HashSet<PRIMA_RuleCondition>();
            PRIMA_RuleResults = new HashSet<PRIMA_RuleResult>();
        }

        public int RM_RuleId { get; set; }
        public int? UCM_UseCaseId { get; set; }
        public string? RM_RuleName { get; set; }
        public string? RM_Description { get; set; }
        public int? RM_Priority { get; set; }
        public DateTime? RM_CreatedOn { get; set; }
        public bool? RM_IsActive { get; set; }

        public virtual PRIMA_UseCase_Master? UCM_UseCase { get; set; }
        public virtual ICollection<PRIMA_RuleCondition> PRIMA_RuleConditions { get; set; }
        public virtual ICollection<PRIMA_RuleResult> PRIMA_RuleResults { get; set; }
    }
}
