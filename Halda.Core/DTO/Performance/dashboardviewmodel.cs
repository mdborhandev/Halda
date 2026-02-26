using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.Performance
{
    // Models/Dashboard/ChartDataResponse.cs
    public class ChartDataResponse
    {
        public List<string> Label { get; set; }
        public List<DataSet> Sets { get; set; }
    }

    public class DataSet
    {
        public string Label { get; set; }
        public List<double> Data { get; set; }
    }

    public class DropdownModel
    {
        public string Id { get; set; }
        public string Text { get; set; }
        public bool IsSelected { get; set; }
    }

    public class DashboardSummaryCard
    {
        public string Title { get; set; }
        public string Value { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
    }

    public class PerformanceDashboardConfig
    {
        public string Id { get; set; }
        public string CompanyId { get; set; }
        public string ChartType { get; set; }
        public string ChartTitle { get; set; }
        public string DataSource { get; set; }
        public string FilterJson { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
    }
}
