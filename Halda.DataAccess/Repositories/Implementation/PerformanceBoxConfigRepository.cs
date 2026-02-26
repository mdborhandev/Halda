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
    public class PerformanceBoxConfigRepository : BaseRepository<PerformanceBoxConfig, string>, IPerformanceBoxConfigRepository
    {
        public PerformanceBoxConfigRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}