using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISalaryTemplateRepository : IRepository<SalaryTemplate, string>
    {
        //Task<List<GetTemplateDto>> GetActiveSalaryTemplatesByCompanyAsync(string companyId);
        //Task<List<GetTemplateDto>> GetTemplateComponentsByTemplateIdAsync(string templateId);
        //Task RemoveComponentFromTemplatesAsync(string componentId);
    }
}
