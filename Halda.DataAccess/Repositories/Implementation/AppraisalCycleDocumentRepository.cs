using Halda.Core.Models.Performance;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class AppraisalCycleDocumentRepository : BaseRepository<AppraisalCycleDocument, string>, IAppraisalCycleDocumentRepository
    {
        public AppraisalCycleDocumentRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
    }
}
