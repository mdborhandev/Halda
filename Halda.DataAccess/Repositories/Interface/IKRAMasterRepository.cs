using Halda.Core.DTO;
using Halda.Core.Models.Performance;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IKRAMasterRepository : IRepository<KRAMaster, string>
    {
        Task<List<KRAMaster>> GetKRAMasterListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalKRAMasterCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<List<SelectListdto>> GetAllKRAMasterAsync(
            string searchTerm,
            string companyId,
            string selectedValue,
            CancellationToken token);

        Task<string> GetOrCreateKRAIdAsync(string kraName, string companyId, CancellationToken token);

    }
}
