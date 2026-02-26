using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IStampRepository : IRepository<Stamp, string>
    {
        Task<List<Stamp>> GetStampListAsync(string searchterm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<List<SelectListdto>> GetAllStamp(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
    }
}
