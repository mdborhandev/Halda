using Halda.Core.Models;
using Halda.Core.Models.Setting_Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Administration
{
    public class FormLabelDTO
    {
        public string FormName {  get; set; }
        public ICollection<LabelInfoDTO> LabelInfo { get; set; } = new List<LabelInfoDTO>();
    }

    // Class to contain information about a label in the containing form
    public class LabelInfoDTO
    {
        // The original name of the label
        public string Name { get; set; }
        // The for attribute value of the label
        public string ForAttribute { get; set; }
        // A description about the label
        public string Description { get; set; }
        // A custom name of the label
        public string? CustomName { get; set; }
        // A bool attribute to represent whether should the label be shown
        public bool IsShown { get; set; }
        // A bool attribute to represent whether the label is required
        public bool IsRequired { get; set; }
        // A bool attribute to represent whether the label is read only
        public bool IsReadOnly { get; set; }
    }
}
