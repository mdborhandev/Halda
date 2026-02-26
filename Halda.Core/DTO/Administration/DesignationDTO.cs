namespace Halda.Core.DTO.Administration
{
    public class DesignationDTO
    {
        public string? Id { get; set; }
        public string DesigName { get; set; } = string.Empty;
        public string? DesigCode { get; set; }
        public string? LocalName { get; set; }
        public int Order { get; set; } = 0;

        public string? DepartmentId { get; set; }
        public string? GradeId { get; set; }
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
    }
}
