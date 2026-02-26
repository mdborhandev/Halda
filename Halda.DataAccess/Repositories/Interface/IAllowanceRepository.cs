using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IAllowanceRepository : IRepository<AllowanceTemplate, string>
    {
        Task<List<AllowanceGroupedByType>> GetAllowanceTemplateAsync(string companyId, CancellationToken token);
        Task<List<SingleAllowanceTemplateGroup>> GetAllowanceByTemplateNameAsync(string companyId, string templateName, CancellationToken token);
        Task<IEnumerable<AllowanceTemplate>> GetAllowanceTemplatesByTemplateNameAsync(string templateName, CancellationToken token);
        Task<List<SelectListdto>> GetUniqueAllowanceTemplates(string searchTerm, string companyId, string selectedValue, CancellationToken token);
    }
}
