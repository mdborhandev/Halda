using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class AppraisalEmployeeModuleScoreRepository : BaseRepository<AppraisalEmployeeModuleScore, string>, IAppraisalEmployeeModuleScoreRepository
    {
        public AppraisalEmployeeModuleScoreRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
