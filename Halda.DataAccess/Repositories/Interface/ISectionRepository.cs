using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ISectionRepository : IRepository<Section, string>
    {
        Task<List<Section>> GetSectionListAsync(string searchterm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllSection(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
        Task<string> GetOrCreateSectionIdAsync(string sectionName, string companyId, CancellationToken token);
        Task<Dictionary<string, string>> GetSectionLookupAsync(string companyId);
        Task<int?> GetSLNo(string comid, CancellationToken token);
    }
}
