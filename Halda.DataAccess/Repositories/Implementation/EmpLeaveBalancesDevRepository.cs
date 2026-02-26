using Halda.Core.Models.AttendanceTemp;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmpLeaveBalancesDevRepository : BaseRepository<EmpleavebalancesDev, string>, IEmpLeaveBalancesDevRepository
    {
        public EmpLeaveBalancesDevRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }
    }
}
