using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IUnitRepository : IRepository<Unit, string>
    {
        Task<List<Unit>> GetUnitListAsync(string searchterm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<List<SelectListdto>> GetAllUnit(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
        Task<string> GetOrCreateUnitIdAsync(string unitName, string companyId, CancellationToken token);
        Task<Dictionary<string, string>> GetUnitLookupAsync(string companyId);
        Task<int?> GetSLNo(string comid, CancellationToken token);
    }
}
