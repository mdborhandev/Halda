namespace Halda.Core.Models.Variable
{
    public class FiscalDay : BaseModel
    {
        public int StartDay { get; set; }
        public int? EndDay { get; set; }

    }

    public class FiscalMonth : BaseModel
    {
        public string? StartMonth { get; set; }
        public string? EndMonth { get; set; }
    }

}
