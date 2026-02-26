using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Offboarding
{
    public class UserOffboardChecklist : BaseModel
    {
        public string EmpId { get; set; }
        public Employee? Emp { get; set; }
        public string? DesignationId { get; set; }
        public Designation? Designation { get; set; }
        public string? Title { get; set; }
        public string? Task { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
        public string? DocPath { get; set; }

    }

    public class SaveUserOffboardingChecklistRequest
    {
        public string DesignationId { get; set; }
        public List<TitleDto> Titles { get; set; }
    }

    public class TitleDto
    {
        public string Title { get; set; }
        public List<TaskDto> Tasks { get; set; }
    }

    public class TaskDto
    {
        public string Id { get; set; }
        public string Task { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; }
        public string? PocEmail { get; set; }
        public string? DocPath { get; set; }
        public bool IsSelected { get; set; }
    }
    public class UserOffboardChecklistDto
    {
        public string? Title { get; set; }
        public string? Task { get; set; }
        public string? Notes { get; set; }
        public string? PointofContact { get; set; } // Will contain employee name
        public string? PocEmail { get; set; }
        public string? DocPath { get; set; }
    }
}
