using Halda.Core.Models.Setting_Configuration;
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
    public class AttendanceAndLeaveSetupRepository : BaseRepository<AttendanceAndLeaveSetup, string>, IAttendanceAndLeaveSetupRepository
    {
        public AttendanceAndLeaveSetupRepository(HaldaDbContext dbContext) : base(dbContext)
        {
            //j   
        }
    }
}
