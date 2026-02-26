using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Variable
{
    public class PoliceStation : BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public string? LocalName { get; set; } = string.Empty;
        public string? DistrictId { get; set; }
        [ForeignKey("DistrictId")]
        public District? District { get; set; }
    }
}
