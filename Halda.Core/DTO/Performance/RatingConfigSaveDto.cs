using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    public class RatingConfigSaveDto
    {
        public int Value { get; set; }
        public string Label { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty; // e.g., "hgi-thumbs-down"
    }
}
