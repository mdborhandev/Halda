namespace Halda.Core.DTOs.Offboarding
{
    public class UserHandoverTemplateDTO
    {
        public string? Id { get; set; }
        public string EmployeeId { get; set; }
        public string? Designation { get; set; }
        public string? DesignationId { get; set; }
        public string? DesignationName { get; set; }
        public string? CompanyId { get; set; }
        public List<UserHandoverDepartmentDTO> Department { get; set; } = new List<UserHandoverDepartmentDTO>();
        public List<object> Stages { get; set; } = new List<object>();
    }

    public class UserHandoverDepartmentDTO
    {
        public string Department { get; set; }
        public DateTime Deadline { get; set; }
        public string HandoverTo { get; set; }
        public DateTime HandoverDate { get; set; }
        public List<UserHandoverStageDTO> Stages { get; set; } = new List<UserHandoverStageDTO>();
    }

    public class UserHandoverStageDTO
    {
        public string Stage { get; set; }
        public List<UserHandoverCategoryDTO> Categories { get; set; } = new List<UserHandoverCategoryDTO>();
    }

    public class UserHandoverCategoryDTO
    {
        public string Category { get; set; }
        public string? CategoryPath { get; set; }
        public List<UserHandoverItemDTO> Items { get; set; } = new List<UserHandoverItemDTO>();
    }

    public class UserHandoverItemDTO
    {
        public string Name { get; set; }

        public string? HandoverTo { get; set; }
        public string FileType { get; set; }
        public string? FileName { get; set; }
        public string? DocPath { get; set; }
    }
}