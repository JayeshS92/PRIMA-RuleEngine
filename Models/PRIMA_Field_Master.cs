using System;
using System.Collections.Generic;

namespace PRIMA_RuleEngine.Models
{
    public partial class PRIMA_Field_Master
    {
        public PRIMA_Field_Master()
        {
            PRIMA_RuleConditions = new HashSet<PRIMA_RuleCondition>();
            PRIMA_UseCase_Inputs = new HashSet<PRIMA_UseCase_Input>();
        }

        public int FM_FieldId { get; set; }
        public string? FM_FieldName { get; set; }
        public string? FM_DataType { get; set; }
        public DateTime? FM_CreatedOn { get; set; }
        public bool? FM_IsActive { get; set; }

        public virtual ICollection<PRIMA_RuleCondition> PRIMA_RuleConditions { get; set; }
        public virtual ICollection<PRIMA_UseCase_Input> PRIMA_UseCase_Inputs { get; set; }
    }
}
