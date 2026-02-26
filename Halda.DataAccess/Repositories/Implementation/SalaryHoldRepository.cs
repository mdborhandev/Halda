using Halda.Core.Models.Attendance;
using Halda.Core.Models.Payroll;
using Halda.Core.Models.Setting_Configuration;
using Halda.Core.Models.Variable;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class SalaryHoldRepository : BaseRepository<SalaryHold, string>, ISalaryHoldRepository
    {
        public SalaryHoldRepository(HaldaDbContext dbContext) : base(dbContext)
        {


        }

       


    }
}
