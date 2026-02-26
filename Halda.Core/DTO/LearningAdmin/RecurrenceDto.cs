using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.DTO.LearningAdmin
{
    public class RecurrenceDto
    {
        [Required]
        public RecurrencePattern Pattern { get; set; }

        [Required]
        public EndCondition EndCondition { get; set; }
    }

    public class RecurrencePattern
    {
        [Required]
        public string Type { get; set; }

        [Range(1, int.MaxValue)]
        public int Interval { get; set; }

        [Required]
        public string StartDate { get; set; }

        public List<string> RepeatOn { get; set; } = new List<string>();

        [Range(1, 31)]
        public int? DayOfMonth { get; set; }

        public string YearlyType { get; set; }

        public string WeekNumber { get; set; }

        public string DayOfWeek { get; set; }
    }

    public class EndCondition
    {

        public string Type { get; set; }

        public string Date { get; set; }

        [Range(0, int.MaxValue)]
        public int Occurrences { get; set; }
    }


}
