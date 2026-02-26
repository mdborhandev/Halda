namespace Halda.Core.DTO.MobileDTO
{
    public class EmpDocumentDTO
    {
        public string? Id { get; set; }
        public string? Type { get; set; }
        public string? Declaration { get; set; }
        public string? EmployeeId { get; set; }
        public string? CompanyId { get; set; }
        public string? DocPath { get; set; }
        public string? SharedById { get; set; }
        public List<string>? SharedWith { get; set; }
        public string? OriginalDocumentId { get; set; }
    }

}