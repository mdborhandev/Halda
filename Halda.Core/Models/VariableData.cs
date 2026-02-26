namespace Halda.Core.Models
{
    public class VariableData : SelfModel
    {
        public string Type { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Value1 { get; set; } = string.Empty;
        public string Value2 { get; set; } = string.Empty;
        public string Value3 { get; set; } = string.Empty;
        public string Value4 { get; set; } = string.Empty;
        public string Value5 { get; set; } = string.Empty;
        public string Value6 { get; set; } = string.Empty;
        public string Value7 { get; set; } = string.Empty;
        public string Value8 { get; set; } = string.Empty;


        public string? LocalName { get; set; } = string.Empty;
        public int Order { get; set; } = 0;

        public string? CountryId { get; set; } = string.Empty;
        public string? CompanyId { get; set; } = string.Empty;
    }


    public class CommonDataTypeDto
    {
        public string Id { get; set; }
        public string Text { get; set; }
    }


}
