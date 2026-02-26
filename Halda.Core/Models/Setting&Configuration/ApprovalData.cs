using Halda.Core.Enums;

namespace Halda.Core.Models.Variable
{
    public class ApprovalData : BaseModel
    {
        public string? ApprovalType { get; set; }
        public string? ApprovaerID { get; set; }
        public Status Status { get; set; }
        public string? tblvalueid { get; set; }
        public int LevelOrder { get; set; }
    }
}
