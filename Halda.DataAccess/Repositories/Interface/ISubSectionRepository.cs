using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISubSectionRepository : IRepository<SubSection, string>
    {
        Task<List<SubSection>> GetSubSectionListAsync(string searchterm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllSubSection(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
        Task<string> GetOrCreateSubSectionIdAsync(string subsectionName, string companyId, string sectionId, CancellationToken token);
        Task<List<SelectListdto>> GetAllSubSectionBySection(string searchTerm, string sectionId, string companyId, string selectedvalue, CancellationToken token);
        Task<int?> GetSLNo(string comid, CancellationToken token);
    }
}
