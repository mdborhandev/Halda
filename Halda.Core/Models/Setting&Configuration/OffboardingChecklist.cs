using Halda.Core.Models.Onboarding;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Variable
{
    public class OffboardingChecklist : BaseModel
    {
        public string? Title { get; set; }
        public string? Task { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
        public string? DesignationId { get; set; }
        public Employee? Employee { get; set; }

        [ForeignKey("DesignationId")]
        public Designation? Designation { get; set; }
    }

    public class OffboardingChecklistRequest
    {
        public string DesignationId { get; set; }
        public List<ChecklistDto> Checklists { get; set; }
        public string CompanyId { get; set; }  // Add CompanyId
        public string UserId { get; set; }
    }

    public class OffboardingChecklistDto
    {
        public string Title { get; set; }
        public List<string> Tasks { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
    }

    public class DesignationOffBoardingChecklistViewModel
    {
        public string DesignationId { get; set; } // Changed to string for conversion
        public string DesignationName { get; set; }
        public List<TitleOffBoardingChecklistViewModel> Titles { get; set; }
    }

    public class TitleOffBoardingChecklistViewModel
    {
        public string Title { get; set; }
        public List<TaskOffBoardingChecklistViewModel> Tasks { get; set; }
    }

    public class TaskOffBoardingChecklistViewModel
    {
        public string Id { get; set; }
        public string Task { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
        public string EmployeeId { get; set; }
    }

    public class UpdateEmployeeOffboardingChecklistRequest
    {
        public string DesignationId { get; set; }
        public List<UpdateOffboardingChecklistDto> Checklists { get; set; }
        public string CompanyId { get; set; }
        public string UserId { get; set; }
    }

    public class UpdateOffboardingChecklistDto
    {
        public string Id { get; set; } // Add this to specify the exact record to update
        public string Title { get; set; }
        public string Tasks { get; set; }  // Changed from List<string> to string
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
    }
}
