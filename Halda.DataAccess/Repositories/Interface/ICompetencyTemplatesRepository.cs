using Halda.Core.DTO.Performance;
using Halda.Core.Models.Performance;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ICompetencyTemplatesRepository : IRepository<CompetencyTemplate, string>
    {
        Task AddOrUpdateRangeAsync(List<CompetencyTemplateDto> models, string companyId, string userId, CancellationToken token);

        Task<List<DesignationCompetencyTemplateViewModel>> GetCompetencyTemplatesByDesignationAsync(string searchTerm, string companyId, CancellationToken token, int page, int size);
        Task<int> GetTotalCompetencyRecordCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<bool> DeleteByDesignationIdAsync(string designationId, string companyId);

        Task<List<CompetencyTemplateViewModel>> GetCompetencyTemplatesAsync(string designationId, CancellationToken token);
    }
}
