using Halda.Core.Models.System;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class NeedToProcessRepository : BaseRepository<NeedToProcess, string>, INeedToProcessRepository
    {
        public NeedToProcessRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        
    }
}
