using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Halda.Core.Models.Report
{

    [Table("Reports")]
    public class ReportModel : BaseModel
    {
        [Required]
        [Display(Name = "Report Name")]
        public string? ReportName { get; set; }

        [Required]
        public string? ReportLink { get; set; }

        [ForeignKey("ReportGroup")]
        public string? GroupId { get; set; }
        public virtual ReportGroupModel? ReportGroup { get; set; }

        public bool InActive { get; set; }

        public bool IsNew { get; set; }
        public bool IsManagement { get; set; }

        public ReportCategory Category { get; set; }

        public string? CustomValue { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsArchive { get; set; } = false;

        public string? ReportQuery { get; set; }

        public string? Type { get; set; }
        public int? ParentId { get; set; }


    }

    //public class SavePrintSettingsRequest
    //{
    //    public string GroupId;

    //    public string? ReportId { get; set; }
    //    public string? GroupId { get; set; }

    //    public object? Settings { get; set; }
    //}


    public enum ReportCategory
    {
        Standard, Custom, Management
    }

    [Table("ReportGroup")]
    public class ReportGroupModel : BaseModel
    {
        [Required]
        public string? ReportGroupName { get; set; }

        public string? FileName { get; set; }

        public string? Iconclass { get; set; }

    }

    [Table("ReportUserTracking")]
    public class ReportUserTrackingModel : BaseModel
    {
        [ForeignKey("Reports")]
        public string? ReportId { get; set; }
        public virtual ReportModel? Reports { get; set; }
    }

}
