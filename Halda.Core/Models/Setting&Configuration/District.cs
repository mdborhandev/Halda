namespace Halda.Core.Models.Variable
{
    public class District : BaseModel
    {
        public string Name { get; set; } = string.Empty;

        public string? LocalName { get; set; } = string.Empty;

        public string? ShortName { get; set; } = string.Empty;

        public int? Order { get; set; } // Serial Number
    }
}
