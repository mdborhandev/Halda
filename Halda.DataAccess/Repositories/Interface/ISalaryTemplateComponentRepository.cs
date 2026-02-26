using Halda.Core.DTO.Payroll;
using Halda.Core.Models.Payroll;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISalaryTemplateComponentRepository : IBaseRepository<SalaryTemplateComponent, string>
    {
        Task<List<GetTemplateDto>> GetActiveSalaryTemplatesByCompanyAsync(string companyId);
        Task<List<GetTemplateDto>> GetTemplateComponentsByTemplateIdAsync(string templateId);
    }

}
