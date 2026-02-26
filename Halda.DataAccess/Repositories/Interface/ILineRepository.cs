using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface ILineRepository : IRepository<Line, string>
    {
        Task<List<Line>> GetLineListAsync(string searchterm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllLine(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
        Task<string> GetOrCreateLineIdAsync(string lineName, string companyId, CancellationToken token);
        Task<int?> GetSLNo(string comid, CancellationToken token);
    }
}
