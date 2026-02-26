using Halda.Core.DTO;
using Halda.Core.Models.Learning;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IResourceTemplatesRepository : IBaseRepository<ResourceTemplates, string>
    {
        Task AddOrUpdateRangeAsync(List<ResourceTemplateDto> models, string companyId, string userId, CancellationToken token);
        Task<ResourceTemplates> GetResourceTemplateByIdAsync(string id, CancellationToken token);
        Task<List<DesignationResourceTemplateViewModel>> GetResourceTemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size);
        Task<List<ResourceViewModel>> GetResourceTemplatesAsync(string designationId, CancellationToken token);
        Task<IEnumerable<ResourceTemplates>> GetResourceTemplatesByDesignationIdAsync(string designationId, CancellationToken token);

        Task<List<SelectListdto>> GetAllResourceTemplates(string searchTerm, string companyId, string selectedValue, CancellationToken token);
        Task<int> GetTotalResourceRecordCountAsync(string searchquery, string companyId, CancellationToken token);
    }
}
