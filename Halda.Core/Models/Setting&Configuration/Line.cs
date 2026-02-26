using System.ComponentModel.DataAnnotations;

namespace Halda.Core.Models.Variable
{
    public class Line : BaseModel
    {

        [StringLength(100)]
        public string LineName { get; set; } = string.Empty;
        public string? LineCode { get; set; }

        [StringLength(100)]
        public string? LocalName { get; set; }
        public int? Order { get; set; } = 0;

    }
}
