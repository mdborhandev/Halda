using Halda.Core.Models.Attendance;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Halda.Core.Models.Setting_Configuration;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IAttendanceAndLeaveSetupRepository : IRepository<AttendanceAndLeaveSetup, string>
    {
           
        //j
    }
}
