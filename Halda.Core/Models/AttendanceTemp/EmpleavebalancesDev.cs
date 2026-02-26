namespace Halda.Core.Models.AttendanceTemp;

public partial class EmpleavebalancesDev : BaseModel
{
    public string Empid { get; set; } = null!;

    public string LeaveTypeId { get; set; } = null!;

    public double Available { get; set; }

    public double Used { get; set; }

    public double Balance { get; set; }

    public int Year { get; set; }

    public int Month { get; set; }

    public bool IsManualEntry { get; set; }
}
