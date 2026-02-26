namespace Halda.Core.DTO.DashBoard
{
    public class ChartData
    {
        public string? sets { get; set; } = "Total";
        public string? Labels { get; set; }
        public double Data { get; set; } = 0;
    }
    public class ChartDataSet
    {
        public string Label { get; set; }=string.Empty;
        public double[] Data { get; set; } = [];
    }
    public class ChartDataSets
    {
        public string[] Label { get; set; } = [];
        public List<ChartDataSet> Sets { get; set; } = new();

    }
}
