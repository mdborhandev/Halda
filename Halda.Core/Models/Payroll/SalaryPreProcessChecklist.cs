using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Payroll
{
    public class PreProcessChecklist : BaseModel
    {
        public string Type { get; set; } = string.Empty;
        public string Menu { get; set; } = string.Empty;
        public string Checklist { get; set; } = string.Empty;
        public bool Skip { get; set; } = false;

    }

}
