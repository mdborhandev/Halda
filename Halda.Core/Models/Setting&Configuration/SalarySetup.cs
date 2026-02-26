using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Variable
{
    public class SalarySetup : BaseModel
    {
        public string SalaryType { get; set; }
        public int RangeStartDay { get; set; }
        public int RangeEndDay { get; set; }
        public bool IsEndDayLastDay { get; set; } // New property
        public bool IsLastDayProcess { get; set; }
        public int ProcessDate { get; set; }
        public int DisburseDate { get; set; }

        public string CurrencySign { get; set; }
        public string CurrencyName { get; set; }
        public int DecimalPlaces { get; set; }
        public bool? IsRoundUp { get; set; }
    }

}
