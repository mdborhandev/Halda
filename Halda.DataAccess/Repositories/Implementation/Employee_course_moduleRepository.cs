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
    public class Employee_course_moduleRepository : BaseRepository<EmployeeCourseModule, string>, IEmployee_course_moduleRepository
    {
        public Employee_course_moduleRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
    }
   
}
