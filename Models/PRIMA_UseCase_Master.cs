using System;
using System.Collections.Generic;

namespace PRIMA_RuleEngine.Models
{
    public partial class PRIMA_UseCase_Master
    {
        public PRIMA_UseCase_Master()
        {
            PRIMA_Rule_Masters = new HashSet<PRIMA_Rule_Master>();
            PRIMA_UseCase_Inputs = new HashSet<PRIMA_UseCase_Input>();
            PRIMA_UseCase_Outputs = new HashSet<PRIMA_UseCase_Output>();
        }

        public int UCM_UseCaseId { get; set; }
        public string? UCM_UseCaseCode { get; set; }
        public string? UCM_Description { get; set; }
        public DateTime? UCM_CreatedOn { get; set; }
        public bool? UCM_IsActive { get; set; }

        public virtual ICollection<PRIMA_Rule_Master> PRIMA_Rule_Masters { get; set; }
        public virtual ICollection<PRIMA_UseCase_Input> PRIMA_UseCase_Inputs { get; set; }
        public virtual ICollection<PRIMA_UseCase_Output> PRIMA_UseCase_Outputs { get; set; }
    }
}
