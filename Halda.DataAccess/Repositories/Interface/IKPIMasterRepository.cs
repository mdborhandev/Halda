using Halda.Core.DTO;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IKPIMasterRepository:IRepository<KPIMaster, string>
    {
        Task<List<KPIMaster>> GetKPIMasterListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalKPIMasterCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllKPIMasterAsync(
           string searchTerm,
           string companyId,
           string selectedValue,
           CancellationToken token);

        Task<string> GetOrCreateKPIIdAsync(string kpiName, string companyId, CancellationToken token);
    }
}
