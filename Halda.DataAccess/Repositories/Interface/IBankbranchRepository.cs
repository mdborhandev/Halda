using Halda.Core.DTO;
using Halda.Core.Models.Variable;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IBankbranchRepository : IRepository<Bankbranch, string>
    {
        Task<List<Bankbranch>> GetBankbranchListAsync(string searchterm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllBankBranches(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
        Task<List<SelectListdto>> GetAllBankBranchByBank(string searchTerm, string bankId, string companyId, string selectedValue, CancellationToken token);
    }
}
