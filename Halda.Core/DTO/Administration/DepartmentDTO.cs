namespace Halda.Core.DTO.Administration
{
    public class DepartmentDTO
    {
        public string? Id { get; set; }
        public string DeptName { get; set; } = string.Empty;
        public string? DeptCode { get; set; }
        public string? LocalName { get; set; }
        public int Order { get; set; } = 0;
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? DeptHodId { get; set; }
        public string? CompanyId { get; set; }
        public string? UserId { get; set; }
    }
}
