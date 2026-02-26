using Halda.Core.DTO.Offboarding;
using Halda.Core.DTO.Onboarding;
using Halda.Core.DTOs.Offboarding;
using Halda.Core.Models.Offboarding;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IHandOverTemplateRepository : IBaseRepository<HandoverTemplate, string>
    {
        Task<HandoverTemplate> CreateHandoverTemplateAsync(HandoverTemplateDTO templateDto, string companyid);

        Task<IEnumerable<Department>> GetAllDepartmentsAsync(string companyId);

        Task<List<Employee>> GetAllEmployeesAsync(string companyId);

        Task<List<HandoverDesignationDTO>> GetDesignationsAsync(string companyId);

        //Task<List<string>> GetDesignationsAsync(string companyId);
        Task<EmployeeDto> GetEmployeeByIdAsync(string id, string companyId, CancellationToken cancellationToken);

        Task<List<HandoverTemplateDTO>> GetAllHandoverTemplatesDesignationWiseAsync(string companyid);
        Task<List<HandoverTemplateDTO>> GetTemplatesByDesignationAsync(string designationId, string companyId);

        Task DeleteHandoverTemplateAsync(string templateId);
        Task<UserHandoverTemplate> SaveHandoverTemplateAsync(UserHandoverTemplateDTO templateData, string companyId);
        Task<bool> SaveHandoverDocumentAsync(string employeeId, string designationId, string documentType, string filePath, string fileName, string companyId);

        Task<List<UserHandoverTemplateDTO>> GetHandoverTemplateByEmployeeIdAsync(string employeeId, string companyId);
        Task<EditHandoverTemplateDto> GetHandoverTemplateByIdAsync(string id, string companyId);
        /////////////////////
        Task<List<UserHandoverTemplateDTO>> GetEmployeeHandoverTemplatesAsync(string employeeId, string designationId, string companyId);
        Task<HandoverTemplate> UpdateHandoverTemplateAsync(HandoverTemplateDTO templateData, string companyId);
        Task<List<Employee>> GetAllEmployeesWithEmailAsync(string companyId);
        Task CopyHandoverTemplateAsync(string templateId, string companyId);
        Task SaveHandoverTemplateDetailsAsync(HandoverTemplateDetailsDTO detailsDto, string companyId);
        Task<HandoverTemplateDetails> GetHandoverTemplateDetailsAsync(string id, string companyId);
        Task<HandoverTemplateDetails> GetHandoverTemplateDetailsByDesignationAsync(string designationId, string companyId);
    }
}