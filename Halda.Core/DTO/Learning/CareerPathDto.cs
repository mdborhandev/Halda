using Halda.Core.Models.Variable;
using System.ComponentModel.DataAnnotations;

namespace Halda.Core.DTO.Learning
{
    public class CareerPathDto
    {
        public string? Id { get; set; }

        [Required]
        public string DesignationId { get; set; } = string.Empty;

        [Required]
        public string EstimatedTime { get; set; } = string.Empty;
        

        public virtual Designation? Designation { get; set; }

        public virtual ICollection<PathDto> Modules { get; set; } = new List<PathDto>();

    }
}

