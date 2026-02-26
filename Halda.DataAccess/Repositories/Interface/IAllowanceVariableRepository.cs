using Halda.Core.DTO;
using Halda.Core.Models;
using Halda.Core.Models.Setting_Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IAllowanceVariableRepository : IRepository<AllowanceVariable, string>
    {
        Task<List<AllowanceVariable>> GetAllowanceVariableListAsync(string searchTerm, string companyId, CancellationToken token, int page = 1, int size = 5);
        Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
        Task<List<SelectListdto>> GetAllAllowanceVariables(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
    }
}
