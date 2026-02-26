using Halda.Core.Models.Payroll;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class EmployeeAttendanceBonusRepository : BaseRepository<EmpAttendanceBonus, string>, IEmployeeAttendanceBonusRepository
    {
        public EmployeeAttendanceBonusRepository(HaldaDbContext dbContext) : base(dbContext)
        {
        }

        public IQueryable<EmpAttendanceBonus> GetEmployeeBonusesWithDetailsQuery(string companyId)
        {
            return _dbContext.EmpAttendanceBonuss
                .Include(eb => eb.Employee)
                    .ThenInclude(e => e.Department)
                .Include(eb => eb.Employee)
                    .ThenInclude(e => e.Designation)
                .Include(eb => eb.AttendanceBonus)
                .Where(eb => eb.CompanyId == companyId && !eb.IsDelete);
        }
    }
}