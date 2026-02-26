using Halda.Core.Enums;

namespace Halda.Core.Models
{
    public class RecruitmentVariable : BaseModel
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Type { get; set; }
        public DefaultType? DefaultType { get; set; }

    }
}
