namespace PRIMA_RuleEngine.Models
{
    public partial class PRIMA_UseCase_Input
    {
        public int UCI_Id { get; set; }
        public int? UCM_UseCaseId { get; set; }
        public int? FM_FieldId { get; set; }

        public virtual PRIMA_Field_Master? FM_Field { get; set; }
        public virtual PRIMA_UseCase_Master? UCM_UseCase { get; set; }
    }
}
