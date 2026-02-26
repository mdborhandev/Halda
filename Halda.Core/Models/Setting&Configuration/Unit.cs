namespace Halda.Core.Models.Variable
{
    public class Unit : BaseModel
    {
        public string UnitName { get; set; } = string.Empty;
        public string? ShortName { get; set; } = string.Empty;
        public string? LocalName { get; set; } = string.Empty;
        public int SL { get; set; } // Serial Number (SI NO)
    }
}
