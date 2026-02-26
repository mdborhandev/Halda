using System.Text.Json.Serialization;

namespace Halda.Core.Models.Setting_Configuration
{
    // Class to contain form label information
    public class FormLabel : BaseModel
    {
        // The name of the form
        public string FormName { get; set; }
        // The information about labels
        public ICollection<LabelInfo> LabelInfo { get; set; }
    }

    // Class to contain information about a label in the containing form
    public class LabelInfo:BaseModel
    {
        // Id of the form containing the label
        public string FormId { get; set; }
        // Navigation property for the form containing the label
        [JsonIgnore]
        public FormLabel FormLabels { get; set; }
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
