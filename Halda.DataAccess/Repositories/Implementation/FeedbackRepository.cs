using Halda.Core.Models.Performance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Halda.DataAccess.Repositories.Interface.PerformanceInterface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class FeedbackRepository : BaseRepository<Feedback, string>, IFeedbackRepository
    {
        public FeedbackRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

    }
}
