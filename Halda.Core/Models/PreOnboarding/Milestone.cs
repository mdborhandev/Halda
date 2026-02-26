using Halda.Core.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models
{
    public class Milestone : BaseModel
    {
        public string Name { get; set; }

        [ForeignKey("JobDescriptionTemplate")]
        public string? JobDescriptionId { get; set; }
        //public string? Type { get; set; }
        public virtual JobDescriptionTemplate JobDescriptionTemplate { get; set; }
        public DefaultType? DefaultType { get; set; }
        public bool? IsAssignment { get; set; }
    }
}
