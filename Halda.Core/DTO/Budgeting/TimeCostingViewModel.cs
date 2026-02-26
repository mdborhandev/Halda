using Halda.Core.Models;
using Halda.Core.Models.Budgeting;

namespace Halda.Core.DTO.Budgeting
{
    public class TimeCostingViewModel
    {
        public Forecasting? Forecast { get; set; }

        public Requisition? Requisition { get; set; }

        public Budget? Budget { get; set; }

        public JobPost? JobPost { get; set; }

    }
}
