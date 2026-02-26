using Halda.Core.DTO;
using Halda.Core.Models.Variable;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IBankRepository : IRepository<Bank, string>
    {
        Task<List<Bank>> GetBankListAsync(string searchterm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);

        Task<List<SelectListdto>> GetAllBank(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
    }
}
