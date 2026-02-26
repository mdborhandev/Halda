using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IFloorRepository : IRepository<Floor, string>
    {
        Task<List<Floor>> GetFloorListAsync(string searchterm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<int?> GetSLNo(string comid,CancellationToken token);
        Task<List<SelectListdto>> GetAllFloor(string searchTerm, string companyId, CancellationToken token);
        Task<string> GetOrCreateFloorIdAsync(string floorName, string companyId, CancellationToken token);
        Task<Dictionary<string, string>> GetFloorLookupAsync(string companyId);
    }
}
