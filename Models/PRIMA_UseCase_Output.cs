using System.Collections.Generic;

namespace PRIMA_RuleEngine.Models
{
    public partial class PRIMA_UseCase_Output
    {
        public PRIMA_UseCase_Output()
        {
            PRIMA_RuleResults = new HashSet<PRIMA_RuleResult>();
        }

        public int UCO_Id { get; set; }
        public int? UCM_UseCaseId { get; set; }
        public string? UCO_ResultKey { get; set; }

        public virtual PRIMA_UseCase_Master? UCM_UseCase { get; set; }
        public virtual ICollection<PRIMA_RuleResult> PRIMA_RuleResults { get; set; }
    }
}
