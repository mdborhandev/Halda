using Halda.Core.Models.Performance;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISKILLTemplateRepository : IRepository<SkillTemplate, string>
    {
        Task<List<SkillTemplate>> GetSKILLTemplateAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalSkillRecordCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<List<DesignationSKILLTemplateViewModel>> GetSkillTemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size);
        Task AddOrUpdateRangeAsync(List<SkillTemplateDto> models, string companyId, string userId, CancellationToken token);
        Task<List<SkillTemplateViewModel>> GetSkillTemplatesAsync(string designationId, CancellationToken token);
        Task<IEnumerable<SkillTemplate>> GetSkillTemplatesByDesignationIdAsync(string designationId, CancellationToken token);


    }
}
