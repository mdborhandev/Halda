using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Variable
{
    public class PostOffice : BaseModel
    {
        public string Name { get; set; } = string.Empty;

        public string? LocalName { get; set; } = string.Empty;

        public string? PostCode { get; set; } = string.Empty;
        public string? DistrictId { get; set; }
        [ForeignKey("DistrictId")]
        public District? District { get; set; }

        public string? PoliceStationId { get; set; }
        [ForeignKey("PoliceStationId")]
        public PoliceStation? PoliceStation { get; set; }
    }
}
