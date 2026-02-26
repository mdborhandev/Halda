using Halda.Core.DTO;
using Halda.Core.Models.Onboarding;
using Halda.Core.Models.System;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IHelpLinkInfoRepository : IRepository<HelpLinkInfo, string>
    {    
            Task<List<HelpLinkInfo>> GetHelpLinkInfoAsync(string searchterm, string companyId, CancellationToken token, int page = 1, int size = 5);
            //Task<int> GetTotalRecordCountAsync(string searchTerm, string companyId, CancellationToken token);
            Task<List<SelectListdto>> GetAllHelpLinkInfo(string searchTerm, string companyId, string selectedvalue, CancellationToken token);
            Task<int> GetTotalRecordCountAsync(string searchquery, string companyId, CancellationToken token);
    }
}


