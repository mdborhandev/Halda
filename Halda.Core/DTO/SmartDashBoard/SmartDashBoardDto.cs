using Halda.Core.Models;

namespace Halda.Core.DTO.SmartDashBoard
{
    public class DasboardViewDto
    {

        public List<ChartDataResult> Charts { get; set; } = new List<ChartDataResult>();
        public List<CustomView> CustomViews { get; set; } = new List<CustomView>();
        public List<CustomView> StatementViews { get; set; } = new List<CustomView>();
        public IList<DashBoardLayoutOrder> LayoutOrders { get; set; } = new List<DashBoardLayoutOrder>();
    }


    public class ChartDataRequest
    {
        public string? Type { get; set; }
        public string? SelectColums { get; set; }
        public string? Groupby { get; set; }
        public string? Groupfilterid { get; set; }
        public string? Additionalfilter { get; set; }
        public string? Additionalfilterdata { get; set; }
        public string? Timepreriod { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
    }
    public class ChartDataResult
    {
        public string? Id { get; set; }
        public string? Type { get; set; }
        public string? SelectColums { get; set; }
        public string? Groupby { get; set; }
        public string? Groupfilterid { get; set; }
        public string? Additionalfilter { get; set; }
        public string? Additionalfilterdata { get; set; }
        public string? Timepreriod { get; set; }
        public bool IsSystem = false;
        public string? ChartType { get; set; }        
        public string? ChartTitle { get; set; }
        
        public string? Grouptitle { get; set; }
    }
    public class ChartConfiguration
    {
        public string Id { get; set; }
        public string? Type { get; set; }
        public object Data { get; set; }
        public object Options { get; set; }
        public bool isSystem = false;
    }
    public class Chartdata
    {
        public string? Labels { get; set; }
        public string? Data { get; set; }

    }

    public class AccledgerHead
    {
        public string? id { get; set; }
        public string? accname { get; set; }

    }
    public class CustomView
    {
        public string? Title { get; set; }
        public int Id { get; set; }
        public string? Data { get; set; }
        public string? Type { get; set; }
        public string? Timepreriod { get; set; }
        public string? SelectColums { get; set; }
        public string? Groupby { get; set; }
        public string? StockCaption { get; set; }
        public int? CaptionValue { get; set; }
        public int? LuserId { get; set; }
        public bool? IsPublic { get; set; }
    }

}
