using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Halda.Core.Models;

namespace Halda.Core.Models.Process
{
    public class CasualSalarySetting : BaseModel
    {
        public string IncludedNames { get; set; } // Comma-separated list of included component names
        public string IncludedColumns { get; set; } // Comma-separated list of included column names
        public string SalaryType { get; set; }
    }
}