namespace Halda.Core.DTO.Offboarding
{

    public class DepartmentDTO
    {
        public string DepartmentId { get; set; }
        public string Department { get; set; }
        public DateTime Deadline { get; set; }
        public string? HandoverTo { get; set; }
        public DateTime HandoverDate { get; set; }
        public List<HandoverStageDto> Stages { get; set; }
    }

    public class HandoverTemplateDTO
    {
        public string Id { get; set; }
        public string EmployeeId { get; set; }
        public string Designation { get; set; }
        public string DesignationId { get; set; }
        public string DesignationName { get; set; }
        public string? CompanyId { get; set; }
        public bool IsCopy { get; set; }
        public DateTime? DateAdded { get; set; }
        public List<DepartmentDTO> Department { get; set; }
        public List<HandoverStageDto> Stages { get; set; }
    }

    public class HandoverStageDto
    {
        public string StageType { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentId { get; set; }
        public DateTime Deadline { get; set; }
        public string HandoverToName { get; set; }
        public string HandoverToCode { get; set; }
        public DateTime HandoverDate { get; set; }
        public string StageName { get; set; }

        public List<HandoverItemDto>? Items { get; set; }

        public List<HandoverCategoryDto>? Categories { get; set; }
    }

    public class HandoverCategoryDto
    {
        public string CategoryType { get; set; }
        public string CategoryName { get; set; }
        public List<HandoverItemDto>? Items { get; set; }
    }

    public class HandoverItemDto
    {
        public string Name { get; set; } // Changed from DocType
        public string File { get; set; } // Changed from DocPath
    }



    public class HandoverTemplateCreateDto
    {
        public string Designation { get; set; }
        public List<HandoverDepartmentDto> Department { get; set; }
    }

    public class HandoverDepartmentDto
    {
        public string Department { get; set; } // This will now be the department ID
        public DateTime Deadline { get; set; }
        public string HandoverTo { get; set; }
        public DateTime HandoverDate { get; set; }
        public List<HandoverStageDto> Stages { get; set; }
    }

    public class HandoverDesignationDTO
    {
        public string Id { get; set; }
        public string DesigName { get; set; }
    }

    public class EditHandoverTemplateDto
    {
        public string Id { get; set; }
        public string DesigId { get; set; }
        public string DesigName { get; set; }
        public string EmpId { get; set; }
        public string EmpName { get; set; }
        public DateTime? DateAdded { get; set; }
        public List<EditHandoverDepartmentDto> HandoverDepartments { get; set; }
    }

    public class EditHandoverDepartmentDto
    {
        public string DeptId { get; set; }
        public string DeptName { get; set; }
        public string HandoverToId { get; set; }
        public string HandoverToName { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime HandoverDate { get; set; }
        public List<EditHandoverStageDto> HandoverStages { get; set; }
    }

    public class EditHandoverStageDto
    {
        public string Id { get; set; }
        public string StageType { get; set; }
        public List<EditHandoverItemDto> Items { get; set; }
        public List<EditHandoverCategoryDto> Categories { get; set; }
    }

    public class EditHandoverCategoryDto
    {
        public string Id { get; set; }
        public string CategoryType { get; set; }
        public List<EditHandoverItemDto> Items { get; set; }
    }

    public class EditHandoverItemDto
    {
        public string Id { get; set; }
        public string DocType { get; set; }
        public string DocPath { get; set; }
    }

    public class HandoverTemplateDetailsDTO
    {
        public string Id { get; set; }
        public string DesignationId { get; set; }
        public string? Purpose { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public bool IsActive { get; set; }
        public string? Remarks { get; set; }
        public string? Attachment { get; set; }
    }
}