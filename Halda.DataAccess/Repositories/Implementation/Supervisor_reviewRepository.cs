using Halda.Core.Models.Learning;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class Supervisor_reviewRepository : BaseRepository<SupervisorReview, string>, ISupervisor_reviewRepository
    {
        public Supervisor_reviewRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
    }
   
}
